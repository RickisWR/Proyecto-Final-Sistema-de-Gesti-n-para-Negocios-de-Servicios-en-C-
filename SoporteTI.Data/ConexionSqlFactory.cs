using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Data.SqlClient;
using System.Data;

namespace SoporteTI.Data
{
    /// <summary>
    /// Proporciona instancias configuradas de conexión hacia Microsoft SQL Server.
    /// </summary>
    public class ConexionSqlFactory
    {
        private readonly string _cadenaConexion;

        /// <summary>
        /// Inicializa una nueva instancia de la fábrica con la cadena de conexión especificada.
        /// </summary>
        /// <param name="cadenaConexion">Cadena de conexión válida para SQL Server.</param>
        public ConexionSqlFactory(string cadenaConexion)
        {
            if (string.IsNullOrWhiteSpace(cadenaConexion))
            {
                throw new ArgumentException("La cadena de conexión no puede estar vacía.", nameof(cadenaConexion));
            }

            _cadenaConexion = cadenaConexion;
        }

        /// <summary>
        /// Crea y devuelve una nueva conexión SQL Server lista para abrirse dentro de un bloque using.
        /// </summary>
        /// <returns>Objeto <see cref="SqlConnection"/> sin abrir.</returns>
        public SqlConnection CrearConexion()
        {
            return new SqlConnection(_cadenaConexion);
        }

        /// <summary>
        /// Verifica si el servidor de base de datos responde correctamente.
        /// </summary>
        /// <returns>Verdadero si la conexión fue exitosa; falso en caso contrario.</returns>
        public bool ProbarConexion()
        {
            using SqlConnection conexion = CrearConexion();
            conexion.Open();
            return conexion.State == ConnectionState.Open;
        }
    }
}