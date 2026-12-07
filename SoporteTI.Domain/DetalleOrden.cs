using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTI.Domain
{
    /// <summary>
    /// Representa una línea individual de servicio o refacción aplicada dentro de una orden.
    /// </summary>
    public class DetalleOrden
    {
        /// <summary>Identificador único del detalle.</summary>
        public int IdDetalle { get; set; }

        /// <summary>Identificador de la orden de servicio padre.</summary>
        public int IdOrden { get; set; }

        /// <summary>Identificador del ítem del catálogo aplicado.</summary>
        public int IdItem { get; set; }

        /// <summary>Nombre del servicio o refacción para visualización en pantalla.</summary>
        public string NombreItem { get; set; } = string.Empty;

        /// <summary>Categoría del ítem ('Servicio' o 'Refaccion') para reglas de garantía.</summary>
        public string CategoriaItem { get; set; } = "Servicio";

        /// <summary>Cantidad de unidades o servicios aplicados.</summary>
        public int Cantidad { get; set; }

        /// <summary>Precio unitario congelado al momento de generar la orden.</summary>
        public decimal PrecioAplicado { get; set; }

        /// <summary>Importe total de la línea (Cantidad * PrecioAplicado).</summary>
        public decimal SubtotalLinea => Math.Round(Cantidad * PrecioAplicado, 2);
    }
}