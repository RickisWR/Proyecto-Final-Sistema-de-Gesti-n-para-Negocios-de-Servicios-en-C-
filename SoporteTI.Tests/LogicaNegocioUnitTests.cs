using Microsoft.VisualStudio.TestTools.UnitTesting;
using SoporteTI.Data;
using SoporteTI.Domain;
using SoporteTI.Services;

namespace SoporteTI.Tests
{
    /// <summary>
    /// Pruebas unitarias para validar los algoritmos de negocio, cálculo polimórfico, JSON y CSV.
    /// </summary>
    [TestClass]
    public class LogicaNegocioUnitTests
    {
        private static readonly ConfiguracionNegocio CONFIG_BASE = new(
            NombreComercial: "TechFix Test",
            TasaImpuesto: 0.16m,
            HoraApertura: "09:00",
            HoraCierre: "19:00",
            Moneda: "MXN",
            IdiomaDefecto: "es",
            RecargoExpressPorcentaje: 0.25m,
            DescuentoFrecuentePorcentaje: 0.05m,
            DescuentoEmpresarialPorcentaje: 0.10m
        );

        /// <summary>
        /// Verifica que ServicioEstandar aplique descuento por membresía empresarial y volumen de refacciones.
        /// </summary>
        [TestMethod]
        public void CalcularCosto_ServicioEstandarConVolumenYEmpresarial_AplicaDescuentoEscalonado()
        {
            var servicio = new ServicioEstandar();
            var detalles = new List<DetalleOrden>
            {
                new() { IdItem = 1, NombreItem = "Mantenimiento", CategoriaItem = "Servicio", Cantidad = 1, PrecioAplicado = 500m },
                new() { IdItem = 2, NombreItem = "Memoria RAM", CategoriaItem = "Refaccion", Cantidad = 5, PrecioAplicado = 300m }
            };
            // Subtotal = 500 + 1500 = 2000. Descuento = 10% (Empresarial) + 8% (5+ refacciones) = 18% -> 360.
            // Base gravable = 1640. IVA (16%) = 262.40. Total = 1902.40.
            var fechaHorarioNormal = new DateTime(2026, 12, 10, 11, 0, 0);

            ResultadoCalculoOrden resultado = servicio.CalcularCosto(detalles, "Empresarial", fechaHorarioNormal, CONFIG_BASE);

            Assert.AreEqual(2000.00m, resultado.Subtotal);
            Assert.AreEqual(360.00m, resultado.Descuento);
            Assert.AreEqual(262.40m, resultado.Impuestos);
            Assert.AreEqual(1902.40m, resultado.Total);
        }

        /// <summary>
        /// Verifica que ServicioExpress aplique recargo base más recargo extra fuera de horario laboral.
        /// </summary>
        [TestMethod]
        public void CalcularCosto_ServicioExpressFueraDeHorario_AplicaDobleRecargo()
        {
            var servicio = new ServicioExpress();
            var detalles = new List<DetalleOrden>
            {
                new() { IdItem = 1, NombreItem = "Soporte Crítico", CategoriaItem = "Servicio", Cantidad = 1, PrecioAplicado = 1000m }
            };
            // Horario nocturno (21:00): 25% Express + 15% Nocturno = 40% -> Subtotal = 1400.
            var fechaNocturna = new DateTime(2026, 12, 10, 21, 0, 0);

            ResultadoCalculoOrden resultado = servicio.CalcularCosto(detalles, "Estandar", fechaNocturna, CONFIG_BASE);

            Assert.AreEqual(1400.00m, resultado.Subtotal);
            Assert.AreEqual(0.00m, resultado.Descuento);
            Assert.AreEqual(224.00m, resultado.Impuestos);
            Assert.AreEqual(1624.00m, resultado.Total);
        }

        /// <summary>
        /// Verifica que ServicioGarantia bonifique al 100% la mano de obra y cobre únicamente refacciones.
        /// </summary>
        [TestMethod]
        public void CalcularCosto_ServicioGarantia_BonificaManoDeObra()
        {
            var servicio = new ServicioGarantia();
            var detalles = new List<DetalleOrden>
            {
                new() { IdItem = 1, NombreItem = "Diagnóstico", CategoriaItem = "Servicio", Cantidad = 1, PrecioAplicado = 400m },
                new() { IdItem = 2, NombreItem = "SSD 500GB", CategoriaItem = "Refaccion", Cantidad = 1, PrecioAplicado = 800m }
            };

            ResultadoCalculoOrden resultado = servicio.CalcularCosto(detalles, "Estandar", DateTime.Now, CONFIG_BASE);

            Assert.AreEqual(1200.00m, resultado.Subtotal);
            Assert.AreEqual(400.00m, resultado.Descuento);
            Assert.AreEqual(128.00m, resultado.Impuestos);
            Assert.AreEqual(928.00m, resultado.Total);
        }

        /// <summary>
        /// Comprueba que el algoritmo de agenda detecte traslapes de horario y permita intervalos contiguos sin choque.
        /// </summary>
        [TestMethod]
        public void EvaluarTraslapeEnMemoria_HorariosCruzadosYContiguos_ValidaCorrectamente()
        {
            var agendaService = new AgendaService(null!);
            var citasExistentes = new List<OrdenServicio>
            {
                new()
                {
                    IdOrden = 10,
                    Folio = "OS-0010",
                    Estatus = "En Proceso",
                    FechaInicio = new DateTime(2026, 12, 10, 10, 0, 0),
                    FechaFin = new DateTime(2026, 12, 10, 12, 0, 0)
                }
            };

            // Caso 1: Choque parcial (11:30 a 13:00) -> Debe rechazar
            var choque = agendaService.EvaluarTraslapeEnMemoria(
                citasExistentes,
                new DateTime(2026, 12, 10, 11, 30, 0),
                new DateTime(2026, 12, 10, 13, 0, 0));

            // Caso 2: Justo al terminar la cita anterior (12:00 a 13:30) -> Debe permitir
            var libre = agendaService.EvaluarTraslapeEnMemoria(
                citasExistentes,
                new DateTime(2026, 12, 10, 12, 0, 0),
                new DateTime(2026, 12, 10, 13, 30, 0));

            Assert.IsFalse(choque.EsDisponible);
            Assert.IsTrue(libre.EsDisponible);
        }

        /// <summary>
        /// Verifica que la auditoría CSV no se detenga ante filas corruptas y consolide códigos duplicados.
        /// </summary>
        [TestMethod]
        public void AuditarYSanitizarCsv_ArchivoConErroresYDuplicados_DepuraSinColapsar()
        {
            string rutaTemp = Path.Combine(Path.GetTempPath(), $"catalogo_test_{Guid.NewGuid():N}.csv");
            File.WriteAllLines(rutaTemp, new[]
            {
                "Codigo,Nombre,Categoria,PrecioUnitario,Stock",
                "REF-900,Teclado Mecánico,Refaccion,650.00,10",
                "FILA_INCOMPLETA,SoloDosColumnas",
                "REF-901,Mouse Óptico,CategoriaInvalida,200.00,5",
                "REF-902,Cable HDMI,Refaccion,PRECIO_MAL,15",
                "REF-900,Teclado Mecánico RGB,Refaccion,720.00,12"
            });

            try
            {
                var csvService = new CatalogoCsvService(null!);
                ResultadoAuditoriaCsv resultado = csvService.AuditarYSanitizarCsv(rutaTemp);

                Assert.AreEqual(1, resultado.ItemsDepurados.Count);
                Assert.AreEqual(720.00m, resultado.ItemsDepurados[0].PrecioUnitario);
                Assert.AreEqual(4, resultado.BitacoraErrores.Count);
            }
            finally
            {
                if (File.Exists(rutaTemp)) File.Delete(rutaTemp);
            }
        }

        /// <summary>
        /// Comprueba la escritura y lectura de parámetros operativos en formato JSON y el cambio dinámico de idioma.
        /// </summary>
        [TestMethod]
        public void ConfiguracionYIdioma_GuardarYCargarJson_MantieneIntegridad()
        {
            string rutaJson = Path.Combine(Path.GetTempPath(), $"appsettings_test_{Guid.NewGuid():N}.json");

            try
            {
                var configService = new ConfiguracionService(rutaJson);
                var configModificada = CONFIG_BASE with { NombreComercial = "Soporte UAA Pro", IdiomaDefecto = "en" };

                configService.GuardarConfiguracion(configModificada);
                ConfiguracionNegocio cargada = configService.CargarConfiguracion();

                var idiomaService = new IdiomaService(cargada.IdiomaDefecto);

                Assert.AreEqual("Soporte UAA Pro", cargada.NombreComercial);
                Assert.AreEqual("Save", idiomaService.ObtenerTexto("btn_guardar"));
            }
            finally
            {
                if (File.Exists(rutaJson)) File.Delete(rutaJson);
            }
        }
    }
}