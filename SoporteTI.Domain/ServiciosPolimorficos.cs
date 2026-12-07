using System;
using System.Collections.Generic;
using System.Text;

namespace SoporteTI.Domain
{
    /// <summary>
    /// Clase base abstracta que define el contrato polimórfico para el cálculo de costos de servicio.
    /// </summary>
    public abstract class ServicioBase
    {
        /// <summary>
        /// Calcula el subtotal, descuentos, impuestos y total de una orden según la modalidad del servicio.
        /// </summary>
        /// <param name="detalles">Lista de servicios y refacciones aplicados.</param>
        /// <param name="nivelMembresia">Nivel de membresía del cliente (Estandar, Frecuente, Empresarial).</param>
        /// <param name="fechaInicio">Fecha y hora programada para evaluar recargos de horario.</param>
        /// <param name="config">Configuración operativa vigente leída desde JSON.</param>
        /// <returns>Un registro <see cref="ResultadoCalculoOrden"/> con los montos redondeados a 2 decimales.</returns>
        public abstract ResultadoCalculoOrden CalcularCosto(
            IEnumerable<DetalleOrden> detalles,
            string nivelMembresia,
            DateTime fechaInicio,
            ConfiguracionNegocio config);

        /// <summary>
        /// Obtiene el porcentaje de descuento correspondiente al nivel de membresía del cliente.
        /// </summary>
        /// <param name="nivelMembresia">Nivel de membresía registrado.</param>
        /// <param name="config">Parámetros de configuración del negocio.</param>
        /// <returns>Porcentaje de descuento en formato decimal.</returns>
        protected decimal ObtenerPorcentajeMembresia(string nivelMembresia, ConfiguracionNegocio config)
        {
            return nivelMembresia switch
            {
                "Empresarial" => config.DescuentoEmpresarialPorcentaje,
                "Frecuente" => config.DescuentoFrecuentePorcentaje,
                _ => 0m
            };
        }
    }

    /// <summary>
    /// Modalidad de servicio estándar: aplica descuentos por membresía y descuento escalonado por volumen de insumos.
    /// </summary>
    public class ServicioEstandar : ServicioBase
    {
        /// <inheritdoc />
        public override ResultadoCalculoOrden CalcularCosto(
            IEnumerable<DetalleOrden> detalles,
            string nivelMembresia,
            DateTime fechaInicio,
            ConfiguracionNegocio config)
        {
            var listaDetalles = detalles.ToList();
            decimal subtotal = listaDetalles.Sum(d => d.SubtotalLinea);
            int totalInsumos = listaDetalles.Where(d => d.CategoriaItem == "Refaccion").Sum(d => d.Cantidad);

            decimal porcentajeDescuento = ObtenerPorcentajeMembresia(nivelMembresia, config);

            // Descuento escalonado adicional por volumen de refacciones adquiridas
            if (totalInsumos >= 5)
            {
                porcentajeDescuento += 0.08m; // +8% adicional por 5 o más refacciones
            }
            else if (totalInsumos >= 3)
            {
                porcentajeDescuento += 0.04m; // +4% adicional por 3 a 4 refacciones
            }

            decimal descuento = Math.Round(subtotal * porcentajeDescuento, 2);
            decimal baseGravable = subtotal - descuento;
            decimal impuestos = Math.Round(baseGravable * config.TasaImpuesto, 2);
            decimal total = Math.Round(baseGravable + impuestos, 2);

            return new ResultadoCalculoOrden(subtotal, descuento, impuestos, total);
        }
    }

    /// <summary>
    /// Modalidad de servicio urgente/express: aplica recargo prioritario y recargo extra si se agenda fuera de horario laboral.
    /// </summary>
    public class ServicioExpress : ServicioBase
    {
        /// <inheritdoc />
        public override ResultadoCalculoOrden CalcularCosto(
            IEnumerable<DetalleOrden> detalles,
            string nivelMembresia,
            DateTime fechaInicio,
            ConfiguracionNegocio config)
        {
            decimal baseItems = detalles.Sum(d => d.SubtotalLinea);
            decimal porcentajeRecargo = config.RecargoExpressPorcentaje;

            // Evalúa si la cita cae fuera del horario comercial configurado en JSON
            if (TimeSpan.TryParse(config.HoraApertura, out TimeSpan apertura) &&
                TimeSpan.TryParse(config.HoraCierre, out TimeSpan cierre))
            {
                TimeSpan horaCita = fechaInicio.TimeOfDay;
                if (horaCita < apertura || horaCita >= cierre)
                {
                    porcentajeRecargo += 0.15m; // +15% extra por atención nocturna o fuera de turno
                }
            }

            decimal subtotalConRecargo = Math.Round(baseItems * (1 + porcentajeRecargo), 2);

            // En servicio Express solo clientes Empresariales conservan su descuento preferencial
            decimal descuento = nivelMembresia == "Empresarial"
                ? Math.Round(subtotalConRecargo * config.DescuentoEmpresarialPorcentaje, 2)
                : 0m;

            decimal baseGravable = subtotalConRecargo - descuento;
            decimal impuestos = Math.Round(baseGravable * config.TasaImpuesto, 2);
            decimal total = Math.Round(baseGravable + impuestos, 2);

            return new ResultadoCalculoOrden(subtotalConRecargo, descuento, impuestos, total);
        }
    }

    /// <summary>
    /// Modalidad de servicio por garantía: bonifica al 100% la mano de obra (servicios) y cobra únicamente refacciones no cubiertas.
    /// </summary>
    public class ServicioGarantia : ServicioBase
    {
        /// <inheritdoc />
        public override ResultadoCalculoOrden CalcularCosto(
            IEnumerable<DetalleOrden> detalles,
            string nivelMembresia,
            DateTime fechaInicio,
            ConfiguracionNegocio config)
        {
            var listaDetalles = detalles.ToList();
            decimal subtotalBruto = listaDetalles.Sum(d => d.SubtotalLinea);

            // La garantía cubre el 100% de los ítems cuya categoría sea 'Servicio'
            decimal descuentoManoObra = Math.Round(
                listaDetalles.Where(d => d.CategoriaItem == "Servicio").Sum(d => d.SubtotalLinea), 2);

            decimal baseGravable = subtotalBruto - descuentoManoObra;
            decimal impuestos = Math.Round(baseGravable * config.TasaImpuesto, 2);
            decimal total = Math.Round(baseGravable + impuestos, 2);

            return new ResultadoCalculoOrden(subtotalBruto, descuentoManoObra, impuestos, total);
        }
    }
}