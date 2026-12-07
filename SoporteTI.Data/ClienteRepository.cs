using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Data.SqlClient;
using SoporteTI.Domain;

namespace SoporteTI.Data
{
    /// <summary>
    /// Repositorio encargado de las operaciones CRUD de clientes y consulta de técnicos en SQL Server.
    /// </summary>
    public class ClienteRepository
    {
        private readonly ConexionSqlFactory _conexionFactory;

        /// <summary>
        /// Inicializa el repositorio de clientes con una fábrica de conexiones.
        /// </summary>
        /// <param name="conexionFactory">Fábrica de conexiones SQL Server.</param>
        public ClienteRepository(ConexionSqlFactory conexionFactory)
        {
            _conexionFactory = conexionFactory;
        }

        /// <summary>
        /// Obtiene todos los clientes activos, permitiendo filtrar en tiempo real por nombre o teléfono.
        /// </summary>
        /// <param name="filtro">Texto opcional de búsqueda.</param>
        /// <returns>Lista de clientes que coinciden con el criterio.</returns>
        public List<Cliente> ObtenerActivos(string filtro = "")
        {
            var lista = new List<Cliente>();
            const string sql = @"
                SELECT IdCliente, NombreCompleto, Telefono, Correo, NivelMembresia, Activo, FechaRegistro
                FROM Clientes
                WHERE Activo = 1
                  AND (@Filtro = '' OR NombreCompleto LIKE @FiltroLike OR Telefono LIKE @FiltroLike)
                ORDER BY NombreCompleto ASC;";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Filtro", filtro.Trim());
            comando.Parameters.AddWithValue("@FiltroLike", $"%{filtro.Trim()}%");

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new Cliente
                {
                    IdCliente = lector.GetInt32(0),
                    NombreCompleto = lector.GetString(1),
                    Telefono = lector.GetString(2),
                    Correo = lector.IsDBNull(3) ? null : lector.GetString(3),
                    NivelMembresia = lector.GetString(4),
                    Activo = lector.GetBoolean(5),
                    FechaRegistro = lector.GetDateTime(6)
                });
            }

            return lista;
        }

        /// <summary>
        /// Inserta un nuevo cliente en la base de datos y devuelve su identificador generado.
        /// </summary>
        /// <param name="cliente">Entidad con los datos del cliente.</param>
        /// <returns>Identificador <c>IdCliente</c> asignado por SQL Server.</returns>
        public int Insertar(Cliente cliente)
        {
            const string sql = @"
                INSERT INTO Clientes (NombreCompleto, Telefono, Correo, NivelMembresia, Activo)
                OUTPUT INSERTED.IdCliente
                VALUES (@NombreCompleto, @Telefono, @Correo, @NivelMembresia, 1);";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@NombreCompleto", cliente.NombreCompleto.Trim());
            comando.Parameters.AddWithValue("@Telefono", cliente.Telefono.Trim());
            comando.Parameters.AddWithValue("@Correo", (object?)cliente.Correo?.Trim() ?? DBNull.Value);
            comando.Parameters.AddWithValue("@NivelMembresia", cliente.NivelMembresia);

            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar());
        }

        /// <summary>
        /// Actualiza los datos de un cliente existente.
        /// </summary>
        /// <param name="cliente">Entidad con los datos actualizados.</param>
        /// <returns>Verdadero si se modificó el registro; falso en caso contrario.</returns>
        public bool Actualizar(Cliente cliente)
        {
            const string sql = @"
                UPDATE Clientes
                SET NombreCompleto = @NombreCompleto,
                    Telefono = @Telefono,
                    Correo = @Correo,
                    NivelMembresia = @NivelMembresia
                WHERE IdCliente = @IdCliente;";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@IdCliente", cliente.IdCliente);
            comando.Parameters.AddWithValue("@NombreCompleto", cliente.NombreCompleto.Trim());
            comando.Parameters.AddWithValue("@Telefono", cliente.Telefono.Trim());
            comando.Parameters.AddWithValue("@Correo", (object?)cliente.Correo?.Trim() ?? DBNull.Value);
            comando.Parameters.AddWithValue("@NivelMembresia", cliente.NivelMembresia);

            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Realiza una baja lógica del cliente estableciendo su estado Activo en 0.
        /// </summary>
        /// <param name="idCliente">Identificador del cliente a desactivar.</param>
        /// <returns>Verdadero si el cliente fue desactivado.</returns>
        public bool EliminarLogico(int idCliente)
        {
            const string sql = "UPDATE Clientes SET Activo = 0 WHERE IdCliente = @IdCliente;";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@IdCliente", idCliente);

            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Obtiene el listado de técnicos disponibles para asignación de órdenes.
        /// </summary>
        /// <returns>Lista de técnicos activos.</returns>
        public List<Tecnico> ObtenerTecnicosActivos()
        {
            var tecnicos = new List<Tecnico>();
            const string sql = "SELECT IdTecnico, NombreCompleto, Especialidad, Activo FROM Tecnicos WHERE Activo = 1 ORDER BY NombreCompleto;";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            using SqlCommand comando = new SqlCommand(sql, conexion);

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
            {
                tecnicos.Add(new Tecnico
                {
                    IdTecnico = lector.GetInt32(0),
                    NombreCompleto = lector.GetString(1),
                    Especialidad = lector.GetString(2),
                    Activo = lector.GetBoolean(3)
                });
            }

            return tecnicos;
        }
    }
}