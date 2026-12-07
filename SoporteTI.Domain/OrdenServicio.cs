using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTI.Domain
{
    /// <summary>
    /// Representa una orden de servicio técnico agendada y trazable en el taller.
    /// </summary>
    public class OrdenServicio
    {
        /// <summary>Identificador único de la orden.</summary>
        public int IdOrden { get; set; }

        /// <summary>Folio administrativo único de la orden (ej. OS-2026-0001).</summary>
        public string Folio { get; set; } = string.Empty;

        /// <summary>Identificador del cliente solicitante.</summary>
        public int IdCliente { get; set; }

        /// <summary>Nombre del cliente para visualización en tableros.</summary>
        public string NombreCliente { get; set; } = string.Empty;

        /// <summary>Identificador del equipo atendido.</summary>
        public int IdEquipo { get; set; }

        /// <summary>Descripción del equipo atendido para visualización en tableros.</summary>
        public string DescripcionEquipo { get; set; } = string.Empty;

        /// <summary>Identificador del técnico asignado.</summary>
        public int IdTecnico { get; set; }

        /// <summary>Nombre del técnico asignado para visualización en tableros.</summary>
        public string NombreTecnico { get; set; } = string.Empty;

        /// <summary>Modalidad del servicio ('Estandar', 'Express', 'Garantia').</summary>
        public string TipoServicio { get; set; } = "Estandar";

        /// <summary>Nivel de urgencia ('Baja', 'Normal', 'Alta', 'Critica').</summary>
        public string Prioridad { get; set; } = "Normal";

        /// <summary>Estado operativo ('Pendiente', 'En Proceso', 'Finalizada', 'Cancelada').</summary>
        public string Estatus { get; set; } = "Pendiente";

        /// <summary>Fecha y hora programada de inicio de atención.</summary>
        public DateTime FechaInicio { get; set; }

        /// <summary>Fecha y hora programada de finalización de atención.</summary>
        public DateTime FechaFin { get; set; }

        /// <summary>Diagnóstico técnico o descripción de la falla reportada.</summary>
        public string Diagnostico { get; set; } = string.Empty;

        /// <summary>Suma base de servicios, refacciones y recargos antes de descuentos.</summary>
        public decimal Subtotal { get; set; }

        /// <summary>Monto total descontado por membresía, volumen o garantía.</summary>
        public decimal Descuento { get; set; }

        /// <summary>Monto de impuestos calculado según la configuración vigente.</summary>
        public decimal Impuestos { get; set; }

        /// <summary>Monto neto final a pagar por el cliente.</summary>
        public decimal Total { get; set; }

        /// <summary>Fecha y hora de creación del registro.</summary>
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        /// <summary>Colección de servicios y refacciones asociados a esta orden.</summary>
        public List<DetalleOrden> Detalles { get; set; } = new();
    }
}