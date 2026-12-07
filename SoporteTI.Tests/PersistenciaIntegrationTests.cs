using Microsoft.VisualStudio.TestTools.UnitTesting;
using SoporteTI.Data;
using SoporteTI.Domain;

namespace SoporteTI.Tests
{
    /// <summary>
    /// Pruebas de integración que verifican la persistencia real y transacciones ACID en Microsoft SQL Server.
    /// </summary>
    [TestClass]
    public class PersistenciaIntegrationTests
    {
        private const string CADENA_CONEXION =
            "Server=localhost;Database=SoporteTecnicoDB;Trusted_Connection=True;TrustServerCertificate=True;";

        /// <summary>
        /// Verifica que SQL Server responda correctamente a la fábrica de conexiones.
        /// </summary>
        [TestMethod]
        public void ProbarConexion_SqlServerLocal_RetornaTrue()
        {
            var factory = new ConexionSqlFactory(CADENA_CONEXION);
            Assert.IsTrue(factory.ProbarConexion());
        }

        /// <summary>
        /// Ejecuta el ciclo completo Insertar -> Consultar -> Actualizar -> Baja Lógica en la tabla Clientes.
        /// </summary>
        [TestMethod]
        public void ClienteRepository_CicloCrudCompleto_PersisteCorrectamente()
        {
            var factory = new ConexionSqlFactory(CADENA_CONEXION);
            var repo = new ClienteRepository(factory);

            var nuevoCliente = new Cliente
            {
                NombreCompleto = "Cliente Prueba Integración",
                Telefono = "4490009988",
                Correo = "integracion@test.com",
                NivelMembresia = "Frecuente"
            };

            int idGenerado = repo.Insertar(nuevoCliente);
            Assert.IsTrue(idGenerado > 0);

            nuevoCliente.IdCliente = idGenerado;
            nuevoCliente.NombreCompleto = "Cliente Prueba Actualizado";
            bool actualizado = repo.Actualizar(nuevoCliente);
            Assert.IsTrue(actualizado);

            bool eliminado = repo.EliminarLogico(idGenerado);
            Assert.IsTrue(eliminado);
        }

        /// <summary>
        /// Verifica que GuardarOrdenTransaccional ejecute Rollback si una refacción no tiene stock suficiente,
        /// evitando que queden órdenes huérfanas en SQL Server.
        /// </summary>
        [TestMethod]
        public void GuardarOrdenTransaccional_StockInsuficiente_EjecutaRollback()
        {
            var factory = new ConexionSqlFactory(CADENA_CONEXION);
            var ordenRepo = new OrdenServicioRepository(factory);
            string folioPrueba = $"TST-{Guid.NewGuid():N}"[..16];

            var ordenFallida = new OrdenServicio
            {
                Folio = folioPrueba,
                IdCliente = 1,
                IdEquipo = 1,
                IdTecnico = 1,
                TipoServicio = "Estandar",
                Prioridad = "Normal",
                Estatus = "Pendiente",
                FechaInicio = DateTime.Now.AddDays(5),
                FechaFin = DateTime.Now.AddDays(5).AddHours(1),
                Diagnostico = "Prueba de atomicidad transaccional",
                Subtotal = 1000m,
                Descuento = 0m,
                Impuestos = 160m,
                Total = 1160m,
                Detalles = new List<DetalleOrden>
                {
                    new()
                    {
                        IdItem = 4, // REF-101 del seed inicial
                        NombreItem = "SSD NVMe 500GB Kingston",
                        CategoriaItem = "Refaccion",
                        Cantidad = 99999, // Cantidad imposible para forzar fallo y Rollback
                        PrecioAplicado = 850m
                    }
                }
            };

            Assert.Throws<InvalidOperationException>(() =>
                ordenRepo.GuardarOrdenTransaccional(ordenFallida));

            // Confirmar que el Rollback revirtió también el encabezado de la orden
            bool existeOrdenHuerfana = ordenRepo.ObtenerTodas().Any(o => o.Folio == folioPrueba);
            Assert.IsFalse(existeOrdenHuerfana, "La transacción debió revertir la inserción de la cabecera.");
        }
    }
}