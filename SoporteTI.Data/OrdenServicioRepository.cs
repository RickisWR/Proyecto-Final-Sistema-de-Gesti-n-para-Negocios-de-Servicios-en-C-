using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using SoporteTI.Domain;

namespace SoporteTI.Data
{
    /// <summary>
    /// Repositorio transaccional para la gestión de órdenes de servicio, detalles y consultas de agenda.
    /// </summary>
    public class OrdenServicioRepository
    {
        private readonly ConexionSqlFactory _conexionFactory;

        /// <summary>
        /// Inicializa el repositorio de órdenes de servicio.
        /// </summary>
        /// <param name="conexionFactory">Fábrica de conexiones SQL Server.</param>
        public OrdenServicioRepository(ConexionSqlFactory conexionFactory)
        {
            _conexionFactory = conexionFactory;
        }

        /// <summary>
        /// Obtiene las órdenes de servicio con sus datos relacionados de cliente, equipo y técnico.
        /// </summary>
        /// <returns>Lista de órdenes ordenadas por fecha de inicio descendente.</returns>
        public List<OrdenServicio> ObtenerTodas()
        {
            var ordenes = new List<OrdenServicio>();
            const string sql = @"
                SELECT o.IdOrden, o.Folio, o.IdCliente, c.NombreCompleto,
                       o.IdEquipo, CONCAT(e.TipoEquipo, ' ', e.Marca, ' ', e.Modelo),
                       o.IdTecnico, t.NombreCompleto, o.TipoServicio, o.Prioridad,
                       o.Estatus, o.FechaInicio, o.FechaFin, o.Diagnostico,
                       o.Subtotal, o.Descuento, o.Impuestos, o.Total, o.FechaCreacion
                FROM OrdenesServicio o
                INNER JOIN Clientes c ON o.IdCliente = c.IdCliente
                INNER JOIN Equipos e ON o.IdEquipo = e.IdEquipo
                INNER JOIN Tecnicos t ON o.IdTecnico = t.IdTecnico
                ORDER BY o.FechaInicio DESC;";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            using SqlCommand comando = new SqlCommand(sql, conexion);

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
            {
                ordenes.Add(MapearOrden(lector));
            }

            return ordenes;
        }

        /// <summary>
        /// Obtiene el detalle de servicios y refacciones asociados a una orden específica.
        /// </summary>
        /// <param name="idOrden">Identificador de la orden.</param>
        /// <returns>Lista de líneas de detalle.</returns>
        public List<DetalleOrden> ObtenerDetallesPorOrden(int idOrden)
        {
            var detalles = new List<DetalleOrden>();
            const string sql = @"
                SELECT d.IdDetalle, d.IdOrden, d.IdItem, ci.Nombre, ci.Categoria,
                       d.Cantidad, d.PrecioAplicado
                FROM DetalleOrden d
                INNER JOIN CatalogoItems ci ON d.IdItem = ci.IdItem
                WHERE d.IdOrden = @IdOrden;";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@IdOrden", idOrden);

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
            {
                detalles.Add(new DetalleOrden
                {
                    IdDetalle = lector.GetInt32(0),
                    IdOrden = lector.GetInt32(1),
                    IdItem = lector.GetInt32(2),
                    NombreItem = lector.GetString(3),
                    CategoriaItem = lector.GetString(4),
                    Cantidad = lector.GetInt32(5),
                    PrecioAplicado = lector.GetDecimal(6)
                });
            }

            return detalles;
        }

        /// <summary>
        /// Consulta las citas no canceladas asignadas a un técnico en una fecha específica para validar traslapes.
        /// </summary>
        /// <param name="idTecnico">Identificador del técnico.</param>
        /// <param name="fecha">Día calendario a evaluar.</param>
        /// <param name="idOrdenExcluir">Identificador opcional de orden a excluir cuando se reprograma una cita.</param>
        /// <returns>Lista de órdenes activas en esa fecha para el técnico.</returns>
        public List<OrdenServicio> ObtenerCitasPorTecnicoYFecha(int idTecnico, DateTime fecha, int? idOrdenExcluir = null)
        {
            var citas = new List<OrdenServicio>();
            DateTime inicioDia = fecha.Date;
            DateTime finDia = inicioDia.AddDays(1);

            const string sql = @"
                SELECT IdOrden, Folio, FechaInicio, FechaFin, Estatus
                FROM OrdenesServicio
                WHERE IdTecnico = @IdTecnico
                  AND Estatus <> 'Cancelada'
                  AND FechaInicio >= @InicioDia
                  AND FechaInicio < @FinDia
                  AND (@IdExcluir IS NULL OR IdOrden <> @IdExcluir);";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@IdTecnico", idTecnico);
            comando.Parameters.AddWithValue("@InicioDia", inicioDia);
            comando.Parameters.AddWithValue("@FinDia", finDia);
            comando.Parameters.AddWithValue("@IdExcluir", (object?)idOrdenExcluir ?? DBNull.Value);

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
            {
                citas.Add(new OrdenServicio
                {
                    IdOrden = lector.GetInt32(0),
                    Folio = lector.GetString(1),
                    FechaInicio = lector.GetDateTime(2),
                    FechaFin = lector.GetDateTime(3),
                    Estatus = lector.GetString(4)
                });
            }

            return citas;
        }

        /// <summary>
        /// Guarda una orden de servicio completa, sus líneas de detalle y descuenta stock en una sola transacción.
        /// </summary>
        /// <param name="orden">Orden de servicio con su colección <see cref="OrdenServicio.Detalles"/> poblada.</param>
        /// <returns>Identificador generado de la orden.</returns>
        public int GuardarOrdenTransaccional(OrdenServicio orden)
        {
            const string sqlOrden = @"
                INSERT INTO OrdenesServicio
                    (Folio, IdCliente, IdEquipo, IdTecnico, TipoServicio, Prioridad, Estatus,
                     FechaInicio, FechaFin, Diagnostico, Subtotal, Descuento, Impuestos, Total)
                OUTPUT INSERTED.IdOrden
                VALUES
                    (@Folio, @IdCliente, @IdEquipo, @IdTecnico, @TipoServicio, @Prioridad, @Estatus,
                     @FechaInicio, @FechaFin, @Diagnostico, @Subtotal, @Descuento, @Impuestos, @Total);";

            const string sqlDetalle = @"
                INSERT INTO DetalleOrden (IdOrden, IdItem, Cantidad, PrecioAplicado, SubtotalLinea)
                VALUES (@IdOrden, @IdItem, @Cantidad, @PrecioAplicado, @SubtotalLinea);";

            const string sqlDescontarStock = @"
                UPDATE CatalogoItems
                SET Stock = Stock - @Cantidad
                WHERE IdItem = @IdItem AND Categoria = 'Refaccion' AND Stock >= @Cantidad;";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            conexion.Open();
            using SqlTransaction transaccion = conexion.BeginTransaction();

            try
            {
                int idOrdenGenerado;
                using (var cmdOrden = new SqlCommand(sqlOrden, conexion, transaccion))
                {
                    cmdOrden.Parameters.AddWithValue("@Folio", orden.Folio);
                    cmdOrden.Parameters.AddWithValue("@IdCliente", orden.IdCliente);
                    cmdOrden.Parameters.AddWithValue("@IdEquipo", orden.IdEquipo);
                    cmdOrden.Parameters.AddWithValue("@IdTecnico", orden.IdTecnico);
                    cmdOrden.Parameters.AddWithValue("@TipoServicio", orden.TipoServicio);
                    cmdOrden.Parameters.AddWithValue("@Prioridad", orden.Prioridad);
                    cmdOrden.Parameters.AddWithValue("@Estatus", orden.Estatus);
                    cmdOrden.Parameters.AddWithValue("@FechaInicio", orden.FechaInicio);
                    cmdOrden.Parameters.AddWithValue("@FechaFin", orden.FechaFin);
                    cmdOrden.Parameters.AddWithValue("@Diagnostico", orden.Diagnostico);
                    cmdOrden.Parameters.AddWithValue("@Subtotal", orden.Subtotal);
                    cmdOrden.Parameters.AddWithValue("@Descuento", orden.Descuento);
                    cmdOrden.Parameters.AddWithValue("@Impuestos", orden.Impuestos);
                    cmdOrden.Parameters.AddWithValue("@Total", orden.Total);

                    idOrdenGenerado = Convert.ToInt32(cmdOrden.ExecuteScalar());
                }

                foreach (var detalle in orden.Detalles)
                {
                    using (var cmdDetalle = new SqlCommand(sqlDetalle, conexion, transaccion))
                    {
                        cmdDetalle.Parameters.AddWithValue("@IdOrden", idOrdenGenerado);
                        cmdDetalle.Parameters.AddWithValue("@IdItem", detalle.IdItem);
                        cmdDetalle.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                        cmdDetalle.Parameters.AddWithValue("@PrecioAplicado", detalle.PrecioAplicado);
                        cmdDetalle.Parameters.AddWithValue("@SubtotalLinea", detalle.SubtotalLinea);
                        cmdDetalle.ExecuteNonQuery();
                    }

                    if (detalle.CategoriaItem == "Refaccion")
                    {
                        using var cmdStock = new SqlCommand(sqlDescontarStock, conexion, transaccion);
                        cmdStock.Parameters.AddWithValue("@IdItem", detalle.IdItem);
                        cmdStock.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                        int filas = cmdStock.ExecuteNonQuery();
                        if (filas == 0)
                        {
                            throw new InvalidOperationException($"Stock insuficiente para la refacción '{detalle.NombreItem}'.");
                        }
                    }
                }

                transaccion.Commit();
                return idOrdenGenerado;
            }
            catch
            {
                transaccion.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Actualiza el estatus operativo de una orden de servicio existente.
        /// </summary>
        /// <param name="idOrden">Identificador de la orden.</param>
        /// <param name="nuevoEstatus">Nuevo estatus ('Pendiente', 'En Proceso', 'Finalizada', 'Cancelada').</param>
        /// <returns>Verdadero si se actualizó correctamente.</returns>
        public bool ActualizarEstatus(int idOrden, string nuevoEstatus)
        {
            const string sql = "UPDATE OrdenesServicio SET Estatus = @Estatus WHERE IdOrden = @IdOrden;";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@IdOrden", idOrden);
            comando.Parameters.AddWithValue("@Estatus", nuevoEstatus);

            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Mapea una fila del lector de datos hacia una instancia de <see cref="OrdenServicio"/>.
        /// </summary>
        /// <param name="lector">Lector activo posicionado en una fila válida.</param>
        /// <returns>Entidad <see cref="OrdenServicio"/> poblada.</returns>
        private static OrdenServicio MapearOrden(SqlDataReader lector)
        {
            return new OrdenServicio
            {
                IdOrden = lector.GetInt32(0),
                Folio = lector.GetString(1),
                IdCliente = lector.GetInt32(2),
                NombreCliente = lector.GetString(3),
                IdEquipo = lector.GetInt32(4),
                DescripcionEquipo = lector.GetString(5),
                IdTecnico = lector.GetInt32(6),
                NombreTecnico = lector.GetString(7),
                TipoServicio = lector.GetString(8),
                Prioridad = lector.GetString(9),
                Estatus = lector.GetString(10),
                FechaInicio = lector.GetDateTime(11),
                FechaFin = lector.GetDateTime(12),
                Diagnostico = lector.GetString(13),
                Subtotal = lector.GetDecimal(14),
                Descuento = lector.GetDecimal(15),
                Impuestos = lector.GetDecimal(16),
                Total = lector.GetDecimal(17),
                FechaCreacion = lector.GetDateTime(18)
            };
        }
    }
}