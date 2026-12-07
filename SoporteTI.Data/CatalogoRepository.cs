using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Data.SqlClient;
using SoporteTI.Domain;

namespace SoporteTI.Data
{
    /// <summary>
    /// Repositorio encargado del catálogo de servicios y refacciones, incluyendo reconciliación transaccional.
    /// </summary>
    public class CatalogoRepository
    {
        private readonly ConexionSqlFactory _conexionFactory;

        /// <summary>
        /// Inicializa el repositorio de catálogo.
        /// </summary>
        /// <param name="conexionFactory">Fábrica de conexiones SQL Server.</param>
        public CatalogoRepository(ConexionSqlFactory conexionFactory)
        {
            _conexionFactory = conexionFactory;
        }

        /// <summary>
        /// Obtiene todos los servicios y refacciones activos del catálogo.
        /// </summary>
        /// <returns>Lista ordenada por categoría y nombre.</returns>
        public List<CatalogoItem> ObtenerTodosActivos()
        {
            var items = new List<CatalogoItem>();
            const string sql = @"
                SELECT IdItem, Codigo, Nombre, Categoria, PrecioUnitario, Stock, Activo
                FROM CatalogoItems
                WHERE Activo = 1
                ORDER BY Categoria, Nombre;";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            using SqlCommand comando = new SqlCommand(sql, conexion);

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
            {
                items.Add(new CatalogoItem
                {
                    IdItem = lector.GetInt32(0),
                    Codigo = lector.GetString(1),
                    Nombre = lector.GetString(2),
                    Categoria = lector.GetString(3),
                    PrecioUnitario = lector.GetDecimal(4),
                    Stock = lector.GetInt32(5),
                    Activo = lector.GetBoolean(6)
                });
            }

            return items;
        }

        /// <summary>
        /// Reconcilia una colección depurada de ítems provenientes de CSV contra SQL Server usando una transacción.
        /// Inserta nuevos códigos y actualiza el precio y stock de los códigos ya existentes.
        /// </summary>
        /// <param name="items">Colección de ítems únicos validados.</param>
        /// <returns>Tupla con el conteo de registros insertados y actualizados.</returns>
        public (int Insertados, int Actualizados) ReconciliarCatalogoTransaccional(IEnumerable<CatalogoItem> items)
        {
            int insertados = 0;
            int actualizados = 0;

            const string sqlExiste = "SELECT COUNT(1) FROM CatalogoItems WHERE Codigo = @Codigo;";
            const string sqlUpdate = @"
                UPDATE CatalogoItems
                SET Nombre = @Nombre,
                    Categoria = @Categoria,
                    PrecioUnitario = @PrecioUnitario,
                    Stock = @Stock,
                    Activo = 1
                WHERE Codigo = @Codigo;";
            const string sqlInsert = @"
                INSERT INTO CatalogoItems (Codigo, Nombre, Categoria, PrecioUnitario, Stock, Activo)
                VALUES (@Codigo, @Nombre, @Categoria, @PrecioUnitario, @Stock, 1);";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            conexion.Open();
            using SqlTransaction transaccion = conexion.BeginTransaction();

            try
            {
                foreach (var item in items)
                {
                    int existe;
                    using (var cmdExiste = new SqlCommand(sqlExiste, conexion, transaccion))
                    {
                        cmdExiste.Parameters.AddWithValue("@Codigo", item.Codigo);
                        existe = Convert.ToInt32(cmdExiste.ExecuteScalar());
                    }

                    if (existe > 0)
                    {
                        using var cmdUpdate = new SqlCommand(sqlUpdate, conexion, transaccion);
                        cmdUpdate.Parameters.AddWithValue("@Codigo", item.Codigo);
                        cmdUpdate.Parameters.AddWithValue("@Nombre", item.Nombre);
                        cmdUpdate.Parameters.AddWithValue("@Categoria", item.Categoria);
                        cmdUpdate.Parameters.AddWithValue("@PrecioUnitario", item.PrecioUnitario);
                        cmdUpdate.Parameters.AddWithValue("@Stock", item.Stock);
                        cmdUpdate.ExecuteNonQuery();
                        actualizados++;
                    }
                    else
                    {
                        using var cmdInsert = new SqlCommand(sqlInsert, conexion, transaccion);
                        cmdInsert.Parameters.AddWithValue("@Codigo", item.Codigo);
                        cmdInsert.Parameters.AddWithValue("@Nombre", item.Nombre);
                        cmdInsert.Parameters.AddWithValue("@Categoria", item.Categoria);
                        cmdInsert.Parameters.AddWithValue("@PrecioUnitario", item.PrecioUnitario);
                        cmdInsert.Parameters.AddWithValue("@Stock", item.Stock);
                        cmdInsert.ExecuteNonQuery();
                        insertados++;
                    }
                }

                transaccion.Commit();
                return (insertados, actualizados);
            }
            catch
            {
                transaccion.Rollback();
                throw;
            }
        }
    }
}