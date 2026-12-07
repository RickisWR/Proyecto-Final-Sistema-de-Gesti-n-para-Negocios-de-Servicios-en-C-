USE master;
GO

IF DB_ID('SoporteTecnicoDB') IS NOT NULL
BEGIN
    ALTER DATABASE SoporteTecnicoDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SoporteTecnicoDB;
END
GO

CREATE DATABASE SoporteTecnicoDB;
GO

USE SoporteTecnicoDB;
GO

-- 1. Clientes
CREATE TABLE Clientes (
    IdCliente INT IDENTITY(1,1) PRIMARY KEY,
    NombreCompleto NVARCHAR(100) NOT NULL,
    Telefono VARCHAR(20) NOT NULL,
    Correo NVARCHAR(100) NULL,
    NivelMembresia VARCHAR(20) NOT NULL DEFAULT 'Estandar'
        CONSTRAINT CK_Clientes_Membresia CHECK (NivelMembresia IN ('Estandar', 'Frecuente', 'Empresarial')),
    Activo BIT NOT NULL DEFAULT 1,
    FechaRegistro DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);

-- 2. Equipos asociados al cliente
CREATE TABLE Equipos (
    IdEquipo INT IDENTITY(1,1) PRIMARY KEY,
    IdCliente INT NOT NULL,
    TipoEquipo VARCHAR(40) NOT NULL,
    Marca VARCHAR(50) NOT NULL,
    Modelo VARCHAR(80) NOT NULL,
    NumeroSerie VARCHAR(80) NOT NULL UNIQUE,
    Especificaciones NVARCHAR(250) NULL,
    Activo BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Equipos_Clientes FOREIGN KEY (IdCliente) REFERENCES Clientes(IdCliente)
);

-- 3. Técnicos
CREATE TABLE Tecnicos (
    IdTecnico INT IDENTITY(1,1) PRIMARY KEY,
    NombreCompleto NVARCHAR(100) NOT NULL,
    Especialidad VARCHAR(80) NOT NULL,
    Activo BIT NOT NULL DEFAULT 1
);

-- 4. Catálogo de Servicios y Refacciones
CREATE TABLE CatalogoItems (
    IdItem INT IDENTITY(1,1) PRIMARY KEY,
    Codigo VARCHAR(30) NOT NULL UNIQUE,
    Nombre NVARCHAR(120) NOT NULL,
    Categoria VARCHAR(20) NOT NULL
        CONSTRAINT CK_Catalogo_Categoria CHECK (Categoria IN ('Servicio', 'Refaccion')),
    PrecioUnitario DECIMAL(10, 2) NOT NULL
        CONSTRAINT CK_Catalogo_Precio CHECK (PrecioUnitario >= 0),
    Stock INT NOT NULL DEFAULT 0
        CONSTRAINT CK_Catalogo_Stock CHECK (Stock >= 0),
    Activo BIT NOT NULL DEFAULT 1
);

-- 5. Órdenes de Servicio
CREATE TABLE OrdenesServicio (
    IdOrden INT IDENTITY(1,1) PRIMARY KEY,
    Folio VARCHAR(20) NOT NULL UNIQUE,
    IdCliente INT NOT NULL,
    IdEquipo INT NOT NULL,
    IdTecnico INT NOT NULL,
    TipoServicio VARCHAR(20) NOT NULL
        CONSTRAINT CK_Ordenes_TipoServicio CHECK (TipoServicio IN ('Estandar', 'Express', 'Garantia')),
    Prioridad VARCHAR(20) NOT NULL DEFAULT 'Normal'
        CONSTRAINT CK_Ordenes_Prioridad CHECK (Prioridad IN ('Baja', 'Normal', 'Alta', 'Critica')),
    Estatus VARCHAR(20) NOT NULL DEFAULT 'Pendiente'
        CONSTRAINT CK_Ordenes_Estatus CHECK (Estatus IN ('Pendiente', 'En Proceso', 'Finalizada', 'Cancelada')),
    FechaInicio DATETIME2 NOT NULL,
    FechaFin DATETIME2 NOT NULL,
    Diagnostico NVARCHAR(500) NOT NULL,
    Subtotal DECIMAL(10, 2) NOT NULL DEFAULT 0,
    Descuento DECIMAL(10, 2) NOT NULL DEFAULT 0,
    Impuestos DECIMAL(10, 2) NOT NULL DEFAULT 0,
    Total DECIMAL(10, 2) NOT NULL DEFAULT 0,
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT CK_Ordenes_Intervalo CHECK (FechaFin > FechaInicio),
    CONSTRAINT FK_Ordenes_Clientes FOREIGN KEY (IdCliente) REFERENCES Clientes(IdCliente),
    CONSTRAINT FK_Ordenes_Equipos FOREIGN KEY (IdEquipo) REFERENCES Equipos(IdEquipo),
    CONSTRAINT FK_Ordenes_Tecnicos FOREIGN KEY (IdTecnico) REFERENCES Tecnicos(IdTecnico)
);

-- 6. Detalle de Servicios e Insumos por Orden
CREATE TABLE DetalleOrden (
    IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
    IdOrden INT NOT NULL,
    IdItem INT NOT NULL,
    Cantidad INT NOT NULL CONSTRAINT CK_Detalle_Cantidad CHECK (Cantidad > 0),
    PrecioAplicado DECIMAL(10, 2) NOT NULL,
    SubtotalLinea DECIMAL(10, 2) NOT NULL,
    CONSTRAINT FK_Detalle_Ordenes FOREIGN KEY (IdOrden) REFERENCES OrdenesServicio(IdOrden) ON DELETE CASCADE,
    CONSTRAINT FK_Detalle_Catalogo FOREIGN KEY (IdItem) REFERENCES CatalogoItems(IdItem)
);
GO