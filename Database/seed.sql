USE SoporteTecnicoDB;
GO

INSERT INTO Clientes (NombreCompleto, Telefono, Correo, NivelMembresia) VALUES
('Carlos Mendoza', '4491234567', 'carlos.mendoza@correo.com', 'Estandar'),
('Laura Ramírez', '4499876543', 'laura.ramirez@empresa.mx', 'Empresarial'),
('Sofía Torres', '4495551122', 'sofia.t@correo.com', 'Frecuente');

INSERT INTO Equipos (IdCliente, TipoEquipo, Marca, Modelo, NumeroSerie, Especificaciones) VALUES
(1, 'Laptop', 'Lenovo', 'ThinkPad T480', 'SN-LNV-88412', 'Core i5, 16GB RAM, SSD 512GB'),
(2, 'Servidor', 'Dell', 'PowerEdge T150', 'SN-DEL-99301', 'Xeon E-2314, 32GB ECC, RAID 1'),
(3, 'PC Escritorio', 'HP', 'Pavilion Gaming', 'SN-HP-44109', 'Ryzen 5, 16GB RAM, GTX 1650');

INSERT INTO Tecnicos (NombreCompleto, Especialidad) VALUES
('Ing. Roberto Silva', 'Hardware y Microsoldadura'),
('Ing. Diana Morales', 'Redes, Servidores y Sistemas Operativos');

INSERT INTO CatalogoItems (Codigo, Nombre, Categoria, PrecioUnitario, Stock) VALUES
('SRV-001', 'Mantenimiento Preventivo Completo', 'Servicio', 450.00, 999),
('SRV-002', 'Formateo e Instalación de SO + Respaldo', 'Servicio', 600.00, 999),
('SRV-003', 'Diagnóstico Avanzado en Placa Base', 'Servicio', 350.00, 999),
('REF-101', 'SSD NVMe 500GB Kingston', 'Refaccion', 850.00, 12),
('REF-102', 'Memoria RAM DDR4 16GB 3200MHz', 'Refaccion', 720.00, 8),
('REF-103', 'Pasta Térmica Arctic MX-4', 'Refaccion', 180.00, 25);

INSERT INTO OrdenesServicio (Folio, IdCliente, IdEquipo, IdTecnico, TipoServicio, Prioridad, Estatus, FechaInicio, FechaFin, Diagnostico, Subtotal, Descuento, Impuestos, Total) VALUES
('OS-2026-0001', 1, 1, 1, 'Estandar', 'Normal', 'En Proceso', '2026-12-07 10:00:00', '2026-12-07 12:00:00', 'Sobrecalentamiento y lentitud al iniciar sistema.', 630.00, 0.00, 100.80, 730.80),
('OS-2026-0002', 2, 2, 2, 'Express', 'Critica', 'Pendiente', '2026-12-07 11:00:00', '2026-12-07 14:00:00', 'Fallo en arreglo RAID y actualización de firmware.', 1200.00, 120.00, 172.80, 1252.80);
GO