using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTI.Domain
{
    /// <summary>
    /// Registro inmutable que almacena los parámetros operativos cargados desde appsettings.json.
    /// </summary>
    /// <param name="NombreComercial">Nombre visible del centro de soporte técnico.</param>
    /// <param name="TasaImpuesto">Tasa porcentual de IVA en formato decimal (ej. 0.16 para 16%).</param>
    /// <param name="HoraApertura">Hora de apertura del taller en formato 24h (ej. "09:00").</param>
    /// <param name="HoraCierre">Hora de cierre del taller en formato 24h (ej. "19:00").</param>
    /// <param name="Moneda">Código de divisa vigente (ej. "MXN", "USD").</param>
    /// <param name="IdiomaDefecto">Código de idioma inicial ("es" o "en").</param>
    /// <param name="RecargoExpressPorcentaje">Porcentaje de recargo para servicios urgentes (ej. 0.25).</param>
    /// <param name="DescuentoFrecuentePorcentaje">Descuento para clientes frecuentes (ej. 0.05).</param>
    /// <param name="DescuentoEmpresarialPorcentaje">Descuento para clientes empresariales (ej. 0.10).</param>
    public record ConfiguracionNegocio(
         string NombreComercial,
         decimal TasaImpuesto,
         string HoraApertura,
         string HoraCierre,
         string Moneda,
         string IdiomaDefecto,
         decimal RecargoExpressPorcentaje,
         decimal DescuentoFrecuentePorcentaje,
         decimal DescuentoEmpresarialPorcentaje,
         string CadenaConexion = "Server=localhost;Database=SoporteTecnicoDB;Trusted_Connection=True;TrustServerCertificate=True;"
     );

    /// <summary>
    /// Registro inmutable con el desglose financiero resultante del motor de cálculo polimórfico.
    /// </summary>
    /// <param name="Subtotal">Subtotal calculado incluyendo recargos aplicables.</param>
    /// <param name="Descuento">Monto total de descuentos aplicados.</param>
    /// <param name="Impuestos">Impuestos calculados sobre la base gravable.</param>
    /// <param name="Total">Importe total final de la orden.</param>
    public record ResultadoCalculoOrden(
        decimal Subtotal,
        decimal Descuento,
        decimal Impuestos,
        decimal Total
    );
}