using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTI.Domain
{
    /// <summary>
    /// Representa un equipo de cómputo o dispositivo asociado a un cliente.
    /// </summary>
    public class Equipo
    {
        /// <summary>Identificador único del equipo.</summary>
        public int IdEquipo { get; set; }

        /// <summary>Identificador del cliente propietario del equipo.</summary>
        public int IdCliente { get; set; }

        /// <summary>Tipo de dispositivo (Laptop, PC Escritorio, Servidor, Consola, Impresora).</summary>
        public string TipoEquipo { get; set; } = string.Empty;

        /// <summary>Marca fabricante del equipo.</summary>
        public string Marca { get; set; } = string.Empty;

        /// <summary>Modelo específico del dispositivo.</summary>
        public string Modelo { get; set; } = string.Empty;

        /// <summary>Número de serie único de fábrica.</summary>
        public string NumeroSerie { get; set; } = string.Empty;

        /// <summary>Características técnicas relevantes (RAM, procesador, almacenamiento).</summary>
        public string? Especificaciones { get; set; }

        /// <summary>Indica si el equipo está activo en el sistema.</summary>
        public bool Activo { get; set; } = true;

        /// <summary>Descripción resumida para mostrar en listas desplegables de la interfaz.</summary>
        public string DescripcionCorta => $"{TipoEquipo} {Marca} {Modelo} ({NumeroSerie})";
    }
}