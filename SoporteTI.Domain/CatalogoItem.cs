using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTI.Domain
{
    /// <summary>
    /// Representa un servicio técnico o refacción disponible en el catálogo.
    /// </summary>
    public class CatalogoItem
    {
        /// <summary>Identificador único del artículo en base de datos.</summary>
        public int IdItem { get; set; }

        /// <summary>Código SKU único utilizado para sincronización mediante CSV.</summary>
        public string Codigo { get; set; } = string.Empty;

        /// <summary>Nombre descriptivo del servicio o refacción.</summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>Categoría del ítem ('Servicio' o 'Refaccion').</summary>
        public string Categoria { get; set; } = "Servicio";

        /// <summary>Precio unitario antes de impuestos.</summary>
        public decimal PrecioUnitario { get; set; }

        /// <summary>Existencias físicas disponibles en inventario.</summary>
        public int Stock { get; set; }

        /// <summary>Indica si el ítem se encuentra vigente en el catálogo.</summary>
        public bool Activo { get; set; } = true;
    }
}