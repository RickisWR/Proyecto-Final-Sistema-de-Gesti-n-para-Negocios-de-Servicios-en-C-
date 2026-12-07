using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTI.Domain
{
    /// <summary>
    /// Representa a un cliente registrado en el centro de soporte técnico.
    /// </summary>
    public class Cliente
    {
        /// <summary>Identificador único del cliente en la base de datos.</summary>
        public int IdCliente { get; set; }

        /// <summary>Nombre completo o razón social del cliente.</summary>
        public string NombreCompleto { get; set; } = string.Empty;

        /// <summary>Número telefónico de contacto.</summary>
        public string Telefono { get; set; } = string.Empty;

        /// <summary>Correo electrónico opcional para notificaciones y reportes.</summary>
        public string? Correo { get; set; }

        /// <summary>Nivel de membresía del cliente (Estandar, Frecuente, Empresarial).</summary>
        public string NivelMembresia { get; set; } = "Estandar";

        /// <summary>Indica si el cliente se encuentra activo (baja lógica).</summary>
        public bool Activo { get; set; } = true;

        /// <summary>Fecha y hora en que se registró el cliente.</summary>
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}