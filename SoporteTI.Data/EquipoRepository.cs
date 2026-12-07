using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Data.SqlClient;
using SoporteTI.Domain;

namespace SoporteTI.Data
{
    /// <summary>
    /// Repositorio encargado de gestionar los equipos asociados a los clientes en SQL Server.
    /// </summary>
    public class EquipoRepository
    {
        private readonly ConexionSqlFactory _conexionFactory;

        /// <summary>
        /// Inicializa el repositorio de equipos.
        /// </summary>
        /// <param name="conexionFactory">Fábrica de conexiones SQL Server.</param>
        public EquipoRepository(ConexionSqlFactory conexionFactory)
        {
            _conexionFactory = conexionFactory;
        }

        /// <summary>
        /// Obtiene los equipos activos pertenecientes a un cliente específico.
        /// </summary>
        /// <param name="idCliente">Identificador del cliente propietario.</param>
        /// <returns>Lista de equipos registrados para dicho cliente.</returns>
        public List<Equipo> ObtenerPorCliente(int idCliente)
        {
            var equipos = new List<Equipo>();
            const string sql = @"
                SELECT IdEquipo, IdCliente, TipoEquipo, Marca, Modelo, NumeroSerie, Especificaciones, Activo
                FROM Equipos
                WHERE IdCliente = @IdCliente AND Activo = 1
                ORDER BY Marca, Modelo;";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@IdCliente", idCliente);

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
            {
                equipos.Add(new Equipo
                {
                    IdEquipo = lector.GetInt32(0),
                    IdCliente = lector.GetInt32(1),
                    TipoEquipo = lector.GetString(2),
                    Marca = lector.GetString(3),
                    Modelo = lector.GetString(4),
                    NumeroSerie = lector.GetString(5),
                    Especificaciones = lector.IsDBNull(6) ? null : lector.GetString(6),
                    Activo = lector.GetBoolean(7)
                });
            }

            return equipos;
        }

        /// <summary>
        /// Registra un nuevo equipo asociado a un cliente.
        /// </summary>
        /// <param name="equipo">Datos del equipo a registrar.</param>
        /// <returns>Identificador generado del equipo.</returns>
        public int Insertar(Equipo equipo)
        {
            const string sql = @"
                INSERT INTO Equipos (IdCliente, TipoEquipo, Marca, Modelo, NumeroSerie, Especificaciones, Activo)
                OUTPUT INSERTED.IdEquipo
                VALUES (@IdCliente, @TipoEquipo, @Marca, @Modelo, @NumeroSerie, @Especificaciones, 1);";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@IdCliente", equipo.IdCliente);
            comando.Parameters.AddWithValue("@TipoEquipo", equipo.TipoEquipo.Trim());
            comando.Parameters.AddWithValue("@Marca", equipo.Marca.Trim());
            comando.Parameters.AddWithValue("@Modelo", equipo.Modelo.Trim());
            comando.Parameters.AddWithValue("@NumeroSerie", equipo.NumeroSerie.Trim().ToUpperInvariant());
            comando.Parameters.AddWithValue("@Especificaciones", (object?)equipo.Especificaciones?.Trim() ?? DBNull.Value);

            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar());
        }

        /// <summary>
        /// Actualiza la información técnica de un equipo existente.
        /// </summary>
        /// <param name="equipo">Entidad con los cambios a guardar.</param>
        /// <returns>Verdadero si el registro fue actualizado.</returns>
        public bool Actualizar(Equipo equipo)
        {
            const string sql = @"
                UPDATE Equipos
                SET TipoEquipo = @TipoEquipo,
                    Marca = @Marca,
                    Modelo = @Modelo,
                    NumeroSerie = @NumeroSerie,
                    Especificaciones = @Especificaciones
                WHERE IdEquipo = @IdEquipo;";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@IdEquipo", equipo.IdEquipo);
            comando.Parameters.AddWithValue("@TipoEquipo", equipo.TipoEquipo.Trim());
            comando.Parameters.AddWithValue("@Marca", equipo.Marca.Trim());
            comando.Parameters.AddWithValue("@Modelo", equipo.Modelo.Trim());
            comando.Parameters.AddWithValue("@NumeroSerie", equipo.NumeroSerie.Trim().ToUpperInvariant());
            comando.Parameters.AddWithValue("@Especificaciones", (object?)equipo.Especificaciones?.Trim() ?? DBNull.Value);

            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Realiza la baja lógica de un equipo.
        /// </summary>
        /// <param name="idEquipo">Identificador del equipo.</param>
        /// <returns>Verdadero si se realizó la baja.</returns>
        public bool EliminarLogico(int idEquipo)
        {
            const string sql = "UPDATE Equipos SET Activo = 0 WHERE IdEquipo = @IdEquipo;";

            using SqlConnection conexion = _conexionFactory.CrearConexion();
            using SqlCommand comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@IdEquipo", idEquipo);

            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }
    }
}