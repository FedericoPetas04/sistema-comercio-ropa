/* =====================================================================
   BD comercio  -  Tienda de ropa  -  Proyecto Final Programación I
   Motor  : SQL Server 2022 Express  (instancia .\SQLEXPRESS)
   Uso    : abrir en SSMS y ejecutar completo (F5).
   Nota   : si ya existe una base "comercio", renombrarla o borrarla antes.
   ===================================================================== */

CREATE DATABASE comercio;
GO
USE comercio;
GO
-- Necesarios para índices filtrados y columnas calculadas PERSISTED
-- (SSMS ya los trae en ON; sqlcmd no).
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* =====================================================================
   1) TABLAS PARAMÉTRICAS
   ===================================================================== */

CREATE TABLE condiciones_iva (
    id_condicion      INT IDENTITY(1,1) CONSTRAINT PK_condiciones_iva PRIMARY KEY,
    descripcion       VARCHAR(40) NOT NULL CONSTRAINT UQ_condiciones_iva_desc UNIQUE,
    tipo_comprobante  CHAR(1)     NOT NULL CONSTRAINT CK_condiciones_iva_tipo CHECK (tipo_comprobante IN ('A','B')),
    discrimina_iva    BIT         NOT NULL CONSTRAINT DF_condiciones_iva_discrimina DEFAULT 0
);

CREATE TABLE metodos_pago (
    id_metodo_pago INT IDENTITY(1,1) CONSTRAINT PK_metodos_pago PRIMARY KEY,
    descripcion    VARCHAR(40) NOT NULL CONSTRAINT UQ_metodos_pago_desc UNIQUE,
    activo         BIT NOT NULL CONSTRAINT DF_metodos_pago_activo DEFAULT 1
);

CREATE TABLE categorias (
    id_categoria INT IDENTITY(1,1) CONSTRAINT PK_categorias PRIMARY KEY,
    descripcion  VARCHAR(50) NOT NULL CONSTRAINT UQ_categorias_desc UNIQUE,
    activo       BIT NOT NULL CONSTRAINT DF_categorias_activo DEFAULT 1
);

CREATE TABLE talles (
    id_talle    INT IDENTITY(1,1) CONSTRAINT PK_talles PRIMARY KEY,
    descripcion VARCHAR(10) NOT NULL CONSTRAINT UQ_talles_desc UNIQUE,
    orden       SMALLINT    NOT NULL CONSTRAINT DF_talles_orden DEFAULT 0,   -- para ordenar XS < S < M < L ...
    activo      BIT         NOT NULL CONSTRAINT DF_talles_activo DEFAULT 1
);

CREATE TABLE colores (
    id_color    INT IDENTITY(1,1) CONSTRAINT PK_colores PRIMARY KEY,
    descripcion VARCHAR(30) NOT NULL CONSTRAINT UQ_colores_desc UNIQUE,
    activo      BIT NOT NULL CONSTRAINT DF_colores_activo DEFAULT 1
);

/* =====================================================================
   2) TABLAS PRINCIPALES
   ===================================================================== */

CREATE TABLE usuarios (
    id_usuario  INT IDENTITY(1,1) CONSTRAINT PK_usuarios PRIMARY KEY,
    usuario     VARCHAR(30)      NOT NULL CONSTRAINT UQ_usuarios_usuario UNIQUE,
    nombre      VARCHAR(80)      NOT NULL,
    clave_hash  VARBINARY(32)    NOT NULL,            -- SHA2_256(salt + clave). Nunca la clave en texto plano
    clave_salt  UNIQUEIDENTIFIER NOT NULL,
    rol         VARCHAR(10)      NOT NULL CONSTRAINT CK_usuarios_rol CHECK (rol IN ('ADMIN','VENDEDOR')),
    activo      BIT              NOT NULL CONSTRAINT DF_usuarios_activo DEFAULT 1,
    fecha_alta  DATETIME         NOT NULL CONSTRAINT DF_usuarios_fecha DEFAULT GETDATE()
);

CREATE TABLE clientes (
    id_cliente   INT IDENTITY(1,1) CONSTRAINT PK_clientes PRIMARY KEY,
    razon_social VARCHAR(100) NOT NULL,
    cuit_dni     VARCHAR(13)  NULL,
    id_condicion INT          NOT NULL CONSTRAINT FK_clientes_condiciones_iva REFERENCES condiciones_iva(id_condicion),
    telefono     VARCHAR(30)  NULL,
    email        VARCHAR(100) NULL,
    direccion    VARCHAR(150) NULL,
    activo       BIT          NOT NULL CONSTRAINT DF_clientes_activo DEFAULT 1,
    fecha_alta   DATETIME     NOT NULL CONSTRAINT DF_clientes_fecha DEFAULT GETDATE()
);
-- CUIT/DNI único, pero permitiendo varios NULL
CREATE UNIQUE INDEX UX_clientes_cuit_dni ON clientes(cuit_dni) WHERE cuit_dni IS NOT NULL;

CREATE TABLE productos (
    id_producto   INT IDENTITY(1,1) CONSTRAINT PK_productos PRIMARY KEY,
    codigo_barra  VARCHAR(30)   NULL,
    descripcion   VARCHAR(100)  NOT NULL,
    id_categoria  INT           NOT NULL CONSTRAINT FK_productos_categorias REFERENCES categorias(id_categoria),
    id_talle      INT           NOT NULL CONSTRAINT FK_productos_talles     REFERENCES talles(id_talle),
    id_color      INT           NOT NULL CONSTRAINT FK_productos_colores    REFERENCES colores(id_color),
    precio_costo  DECIMAL(12,2) NOT NULL CONSTRAINT DF_productos_costo    DEFAULT 0 CONSTRAINT CK_productos_costo    CHECK (precio_costo >= 0),
    precio_venta  DECIMAL(12,2) NOT NULL                                            CONSTRAINT CK_productos_precio   CHECK (precio_venta > 0),
    stock         INT           NOT NULL CONSTRAINT DF_productos_stock    DEFAULT 0 CONSTRAINT CK_productos_stock    CHECK (stock >= 0),
    stock_minimo  INT           NOT NULL CONSTRAINT DF_productos_stockmin DEFAULT 0 CONSTRAINT CK_productos_stockmin CHECK (stock_minimo >= 0),
    activo        BIT           NOT NULL CONSTRAINT DF_productos_activo   DEFAULT 1,
    fecha_alta    DATETIME      NOT NULL CONSTRAINT DF_productos_fecha    DEFAULT GETDATE(),
    CONSTRAINT UQ_productos_variante UNIQUE (descripcion, id_talle, id_color)   -- no repetir la misma prenda/talle/color
);
CREATE UNIQUE INDEX UX_productos_codigo_barra ON productos(codigo_barra) WHERE codigo_barra IS NOT NULL;

CREATE TABLE ventas (
    id_venta         INT IDENTITY(1,1) CONSTRAINT PK_ventas PRIMARY KEY,
    fecha            DATETIME      NOT NULL CONSTRAINT DF_ventas_fecha DEFAULT GETDATE(),
    id_cliente       INT           NOT NULL CONSTRAINT FK_ventas_clientes     REFERENCES clientes(id_cliente),
    id_usuario       INT           NOT NULL CONSTRAINT FK_ventas_usuarios     REFERENCES usuarios(id_usuario),
    id_metodo_pago   INT           NOT NULL CONSTRAINT FK_ventas_metodos_pago REFERENCES metodos_pago(id_metodo_pago),
    tipo_comprobante CHAR(1)       NOT NULL CONSTRAINT CK_ventas_tipo CHECK (tipo_comprobante IN ('A','B')),
    neto             DECIMAL(12,2) NOT NULL CONSTRAINT DF_ventas_neto  DEFAULT 0,
    iva              DECIMAL(12,2) NOT NULL CONSTRAINT DF_ventas_iva   DEFAULT 0,
    total            DECIMAL(12,2) NOT NULL CONSTRAINT DF_ventas_total DEFAULT 0,
    estado           VARCHAR(10)   NOT NULL CONSTRAINT DF_ventas_estado DEFAULT 'ABIERTA'
                                            CONSTRAINT CK_ventas_estado CHECK (estado IN ('ABIERTA','CERRADA','ANULADA')),
    fecha_anulacion  DATETIME      NULL,
    motivo_anulacion VARCHAR(200)  NULL
);
CREATE INDEX IX_ventas_fecha ON ventas(fecha);

CREATE TABLE detalle_ventas (
    id_venta        INT           NOT NULL CONSTRAINT FK_detalle_ventas_ventas    REFERENCES ventas(id_venta),
    id_producto     INT           NOT NULL CONSTRAINT FK_detalle_ventas_productos REFERENCES productos(id_producto),
    cantidad        INT           NOT NULL CONSTRAINT CK_detalle_cantidad CHECK (cantidad > 0),
    precio_unitario DECIMAL(12,2) NOT NULL CONSTRAINT CK_detalle_precio   CHECK (precio_unitario >= 0), -- precio histórico
    precio_renglon  AS (cantidad * precio_unitario) PERSISTED,
    CONSTRAINT PK_detalle_ventas PRIMARY KEY (id_venta, id_producto)
);
GO

/* =====================================================================
   3) VISTAS (para no repetir JOINs en SPs y reportes)
   ===================================================================== */

CREATE VIEW vw_productos AS
SELECT p.id_producto, p.codigo_barra, p.descripcion,
       p.id_categoria, c.descripcion  AS categoria,
       p.id_talle,     t.descripcion  AS talle, t.orden AS orden_talle,
       p.id_color,     co.descripcion AS color,
       p.precio_costo, p.precio_venta, p.stock, p.stock_minimo,
       CAST(CASE WHEN p.stock <= p.stock_minimo THEN 1 ELSE 0 END AS BIT) AS stock_bajo,
       p.activo
FROM productos p
JOIN categorias c  ON c.id_categoria = p.id_categoria
JOIN talles     t  ON t.id_talle     = p.id_talle
JOIN colores    co ON co.id_color    = p.id_color;
GO

CREATE VIEW vw_ventas AS
SELECT v.id_venta, v.fecha, CAST(v.fecha AS DATE) AS dia,
       v.id_cliente, cl.razon_social AS cliente, cl.cuit_dni, ci.descripcion AS condicion_iva,
       v.tipo_comprobante,
       CAST(CASE WHEN v.tipo_comprobante = 'A' THEN 1 ELSE 0 END AS BIT) AS discrimina_iva,
       v.id_metodo_pago, mp.descripcion AS metodo_pago,
       v.id_usuario, u.usuario, u.nombre AS vendedor,
       v.neto, v.iva, v.total, v.estado, v.fecha_anulacion, v.motivo_anulacion
FROM ventas v
JOIN clientes        cl ON cl.id_cliente     = v.id_cliente
JOIN condiciones_iva ci ON ci.id_condicion   = cl.id_condicion
JOIN metodos_pago    mp ON mp.id_metodo_pago = v.id_metodo_pago
JOIN usuarios        u  ON u.id_usuario      = v.id_usuario;
GO

/* =====================================================================
   4) STORED PROCEDURES - USUARIOS / LOGIN
   ===================================================================== */

CREATE PROCEDURE spu_login
    @usuario VARCHAR(30),
    @clave   VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    -- Devuelve 1 fila si usuario+clave son correctos; 0 filas si no.
    SELECT id_usuario, usuario, nombre, rol
    FROM usuarios
    WHERE usuario = @usuario
      AND activo  = 1
      AND clave_hash = HASHBYTES('SHA2_256', CONVERT(VARCHAR(36), clave_salt) + @clave);
END
GO

CREATE PROCEDURE spu_mostrarUsuarios
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_usuario, usuario, nombre, rol, activo, fecha_alta
    FROM usuarios
    ORDER BY usuario;
END
GO

CREATE PROCEDURE spu_altaUsuario
    @usuario    VARCHAR(30),
    @nombre     VARCHAR(80),
    @clave      VARCHAR(100),
    @rol        VARCHAR(10),
    @id_usuario INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @salt UNIQUEIDENTIFIER = NEWID();
    INSERT INTO usuarios (usuario, nombre, clave_hash, clave_salt, rol)
    VALUES (@usuario, @nombre, HASHBYTES('SHA2_256', CONVERT(VARCHAR(36), @salt) + @clave), @salt, @rol);
    SET @id_usuario = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE spu_updateUsuario
    @id_usuario INT,
    @nombre     VARCHAR(80),
    @rol        VARCHAR(10),
    @activo     BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE usuarios
    SET nombre = @nombre, rol = @rol, activo = @activo
    WHERE id_usuario = @id_usuario;
END
GO

-- Lo usa el ADMIN para blanquear la clave de otro usuario
CREATE PROCEDURE spu_resetearClave
    @id_usuario  INT,
    @clave_nueva VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @salt UNIQUEIDENTIFIER = NEWID();
    UPDATE usuarios
    SET clave_salt = @salt,
        clave_hash = HASHBYTES('SHA2_256', CONVERT(VARCHAR(36), @salt) + @clave_nueva)
    WHERE id_usuario = @id_usuario;
END
GO

-- Lo usa cada usuario para cambiar su propia clave
CREATE PROCEDURE spu_cambiarClave
    @id_usuario   INT,
    @clave_actual VARCHAR(100),
    @clave_nueva  VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM usuarios
                   WHERE id_usuario = @id_usuario
                     AND clave_hash = HASHBYTES('SHA2_256', CONVERT(VARCHAR(36), clave_salt) + @clave_actual))
        THROW 50010, 'La clave actual no es correcta.', 1;

    EXEC spu_resetearClave @id_usuario, @clave_nueva;
END
GO

/* =====================================================================
   5) STORED PROCEDURES - TABLAS PARAMÉTRICAS
   ===================================================================== */

CREATE PROCEDURE spu_mostrarCondicionesIva
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_condicion, descripcion, tipo_comprobante, discrimina_iva
    FROM condiciones_iva
    ORDER BY id_condicion;
END
GO

-- ---------- Categorías ----------
CREATE PROCEDURE spu_mostrarCategorias
    @solo_activos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_categoria, descripcion, activo
    FROM categorias
    WHERE (@solo_activos = 0 OR activo = 1)
    ORDER BY descripcion;
END
GO

CREATE PROCEDURE spu_altaCategoria
    @descripcion  VARCHAR(50),
    @id_categoria INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO categorias (descripcion) VALUES (@descripcion);
    SET @id_categoria = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE spu_updateCategoria
    @id_categoria INT,
    @descripcion  VARCHAR(50),
    @activo       BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE categorias SET descripcion = @descripcion, activo = @activo
    WHERE id_categoria = @id_categoria;
END
GO

CREATE PROCEDURE spu_bajaCategoria
    @id_categoria INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE categorias SET activo = 0 WHERE id_categoria = @id_categoria;   -- baja lógica
END
GO

-- ---------- Talles ----------
CREATE PROCEDURE spu_mostrarTalles
    @solo_activos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_talle, descripcion, orden, activo
    FROM talles
    WHERE (@solo_activos = 0 OR activo = 1)
    ORDER BY orden, descripcion;
END
GO

CREATE PROCEDURE spu_altaTalle
    @descripcion VARCHAR(10),
    @orden       SMALLINT,
    @id_talle    INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO talles (descripcion, orden) VALUES (@descripcion, @orden);
    SET @id_talle = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE spu_updateTalle
    @id_talle    INT,
    @descripcion VARCHAR(10),
    @orden       SMALLINT,
    @activo      BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE talles SET descripcion = @descripcion, orden = @orden, activo = @activo
    WHERE id_talle = @id_talle;
END
GO

CREATE PROCEDURE spu_bajaTalle
    @id_talle INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE talles SET activo = 0 WHERE id_talle = @id_talle;
END
GO

-- ---------- Colores ----------
CREATE PROCEDURE spu_mostrarColores
    @solo_activos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_color, descripcion, activo
    FROM colores
    WHERE (@solo_activos = 0 OR activo = 1)
    ORDER BY descripcion;
END
GO

CREATE PROCEDURE spu_altaColor
    @descripcion VARCHAR(30),
    @id_color    INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO colores (descripcion) VALUES (@descripcion);
    SET @id_color = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE spu_updateColor
    @id_color    INT,
    @descripcion VARCHAR(30),
    @activo      BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE colores SET descripcion = @descripcion, activo = @activo
    WHERE id_color = @id_color;
END
GO

CREATE PROCEDURE spu_bajaColor
    @id_color INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE colores SET activo = 0 WHERE id_color = @id_color;
END
GO

-- ---------- Métodos de pago ----------
CREATE PROCEDURE spu_mostrarMetodosPago
    @solo_activos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_metodo_pago, descripcion, activo
    FROM metodos_pago
    WHERE (@solo_activos = 0 OR activo = 1)
    ORDER BY id_metodo_pago;
END
GO

CREATE PROCEDURE spu_altaMetodoPago
    @descripcion    VARCHAR(40),
    @id_metodo_pago INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO metodos_pago (descripcion) VALUES (@descripcion);
    SET @id_metodo_pago = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE spu_updateMetodoPago
    @id_metodo_pago INT,
    @descripcion    VARCHAR(40),
    @activo         BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE metodos_pago SET descripcion = @descripcion, activo = @activo
    WHERE id_metodo_pago = @id_metodo_pago;
END
GO

CREATE PROCEDURE spu_bajaMetodoPago
    @id_metodo_pago INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE metodos_pago SET activo = 0 WHERE id_metodo_pago = @id_metodo_pago;
END
GO

/* =====================================================================
   6) STORED PROCEDURES - CLIENTES
   ===================================================================== */

CREATE PROCEDURE spu_mostrarClientes
    @filtro       VARCHAR(100) = NULL,
    @solo_activos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.id_cliente, c.razon_social, c.cuit_dni,
           c.id_condicion, ci.descripcion AS condicion_iva,
           c.telefono, c.email, c.direccion, c.activo
    FROM clientes c
    JOIN condiciones_iva ci ON ci.id_condicion = c.id_condicion
    WHERE (@solo_activos = 0 OR c.activo = 1)
      AND (@filtro IS NULL OR c.razon_social LIKE '%' + @filtro + '%' OR c.cuit_dni LIKE @filtro + '%')
    ORDER BY c.razon_social;
END
GO

CREATE PROCEDURE spu_obtenerCliente
    @id_cliente INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.id_cliente, c.razon_social, c.cuit_dni,
           c.id_condicion, ci.descripcion AS condicion_iva, ci.tipo_comprobante, ci.discrimina_iva,
           c.telefono, c.email, c.direccion, c.activo
    FROM clientes c
    JOIN condiciones_iva ci ON ci.id_condicion = c.id_condicion
    WHERE c.id_cliente = @id_cliente;
END
GO

CREATE PROCEDURE spu_altaCliente
    @razon_social VARCHAR(100),
    @cuit_dni     VARCHAR(13),
    @id_condicion INT,
    @telefono     VARCHAR(30),
    @email        VARCHAR(100),
    @direccion    VARCHAR(150),
    @id_cliente   INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO clientes (razon_social, cuit_dni, id_condicion, telefono, email, direccion)
    VALUES (@razon_social, NULLIF(@cuit_dni, ''), @id_condicion,
            NULLIF(@telefono, ''), NULLIF(@email, ''), NULLIF(@direccion, ''));
    SET @id_cliente = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE spu_updateCliente
    @id_cliente   INT,
    @razon_social VARCHAR(100),
    @cuit_dni     VARCHAR(13),
    @id_condicion INT,
    @telefono     VARCHAR(30),
    @email        VARCHAR(100),
    @direccion    VARCHAR(150),
    @activo       BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF @id_cliente = 1 AND @activo = 0
        THROW 50020, 'El cliente CONSUMIDOR FINAL no se puede dar de baja.', 1;
    UPDATE clientes
    SET razon_social = @razon_social,
        cuit_dni     = NULLIF(@cuit_dni, ''),
        id_condicion = @id_condicion,
        telefono     = NULLIF(@telefono, ''),
        email        = NULLIF(@email, ''),
        direccion    = NULLIF(@direccion, ''),
        activo       = @activo
    WHERE id_cliente = @id_cliente;
END
GO

CREATE PROCEDURE spu_bajaCliente
    @id_cliente INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @id_cliente = 1
        THROW 50020, 'El cliente CONSUMIDOR FINAL no se puede dar de baja.', 1;
    UPDATE clientes SET activo = 0 WHERE id_cliente = @id_cliente;   -- baja lógica
END
GO

/* =====================================================================
   7) STORED PROCEDURES - PRODUCTOS
   ===================================================================== */

CREATE PROCEDURE spu_mostrarProductos
    @filtro       VARCHAR(100) = NULL,
    @id_categoria INT = NULL,
    @solo_activos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_producto, codigo_barra, descripcion, categoria, talle, color,
           precio_costo, precio_venta, stock, stock_minimo, stock_bajo, activo,
           id_categoria, id_talle, id_color
    FROM vw_productos
    WHERE (@solo_activos = 0 OR activo = 1)
      AND (@id_categoria IS NULL OR id_categoria = @id_categoria)
      AND (@filtro IS NULL OR descripcion LIKE '%' + @filtro + '%' OR codigo_barra = @filtro)
    ORDER BY descripcion, orden_talle, color;
END
GO

CREATE PROCEDURE spu_obtenerProducto
    @id_producto INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_productos WHERE id_producto = @id_producto;
END
GO

CREATE PROCEDURE spu_buscarProductoPorCodigoBarra
    @codigo_barra VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_productos WHERE codigo_barra = @codigo_barra AND activo = 1;
END
GO

CREATE PROCEDURE spu_productosStockBajo
    @id_categoria INT = NULL          -- NULL = todas las categorías
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_producto, codigo_barra, descripcion, categoria, talle, color,
           stock, stock_minimo, (stock_minimo - stock) AS faltante
    FROM vw_productos
    WHERE activo = 1 AND stock_bajo = 1
      AND (@id_categoria IS NULL OR id_categoria = @id_categoria)
    ORDER BY categoria, descripcion, orden_talle;
END
GO

CREATE PROCEDURE spu_altaProducto
    @codigo_barra VARCHAR(30),
    @descripcion  VARCHAR(100),
    @id_categoria INT,
    @id_talle     INT,
    @id_color     INT,
    @precio_costo DECIMAL(12,2),
    @precio_venta DECIMAL(12,2),
    @stock        INT,
    @stock_minimo INT,
    @id_producto  INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO productos (codigo_barra, descripcion, id_categoria, id_talle, id_color,
                           precio_costo, precio_venta, stock, stock_minimo)
    VALUES (NULLIF(@codigo_barra, ''), @descripcion, @id_categoria, @id_talle, @id_color,
            @precio_costo, @precio_venta, @stock, @stock_minimo);
    SET @id_producto = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE spu_updateProducto
    @id_producto  INT,
    @codigo_barra VARCHAR(30),
    @descripcion  VARCHAR(100),
    @id_categoria INT,
    @id_talle     INT,
    @id_color     INT,
    @precio_costo DECIMAL(12,2),
    @precio_venta DECIMAL(12,2),
    @stock        INT,
    @stock_minimo INT,
    @activo       BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE productos
    SET codigo_barra = NULLIF(@codigo_barra, ''),
        descripcion  = @descripcion,
        id_categoria = @id_categoria,
        id_talle     = @id_talle,
        id_color     = @id_color,
        precio_costo = @precio_costo,
        precio_venta = @precio_venta,
        stock        = @stock,
        stock_minimo = @stock_minimo,
        activo       = @activo
    WHERE id_producto = @id_producto;
END
GO

CREATE PROCEDURE spu_bajaProducto
    @id_producto INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE productos SET activo = 0 WHERE id_producto = @id_producto;   -- baja lógica (puede tener ventas)
END
GO

/* =====================================================================
   8) STORED PROCEDURES - VENTAS
   Flujo desde C# (todo dentro de UNA SqlTransaction):
     1. spu_altaVenta          -> devuelve @id_venta (estado ABIERTA)
     2. spu_altaDetalleVenta   -> una vez por renglón (valida y descuenta stock)
     3. spu_cerrarVenta        -> calcula neto / iva / total y pasa a CERRADA
     4. Commit  (si algo falla -> Rollback y no queda nada a medias)
   ===================================================================== */

CREATE PROCEDURE spu_altaVenta
    @id_cliente     INT,
    @id_usuario     INT,
    @id_metodo_pago INT,
    @id_venta       INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @tipo CHAR(1);

    SELECT @tipo = ci.tipo_comprobante
    FROM clientes c
    JOIN condiciones_iva ci ON ci.id_condicion = c.id_condicion
    WHERE c.id_cliente = @id_cliente AND c.activo = 1;

    IF @tipo IS NULL
        THROW 50030, 'El cliente no existe o está inactivo.', 1;

    INSERT INTO ventas (id_cliente, id_usuario, id_metodo_pago, tipo_comprobante)
    VALUES (@id_cliente, @id_usuario, @id_metodo_pago, @tipo);

    SET @id_venta = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE spu_altaDetalleVenta
    @id_venta    INT,
    @id_producto INT,
    @cantidad    INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @precio DECIMAL(12,2), @stock INT, @desc VARCHAR(100), @msg NVARCHAR(300);

    IF NOT EXISTS (SELECT 1 FROM ventas WHERE id_venta = @id_venta AND estado = 'ABIERTA')
        THROW 50031, 'La venta no existe o no está ABIERTA.', 1;

    SELECT @precio = precio_venta, @stock = stock, @desc = descripcion
    FROM productos WITH (UPDLOCK, ROWLOCK)
    WHERE id_producto = @id_producto AND activo = 1;

    IF @precio IS NULL
        THROW 50032, 'El producto no existe o está inactivo.', 1;

    IF @cantidad > @stock
    BEGIN
        SET @msg = CONCAT('Stock insuficiente para "', @desc, '". Disponible: ', @stock, ', pedido: ', @cantidad, '.');
        THROW 50033, @msg, 1;
    END

    IF EXISTS (SELECT 1 FROM detalle_ventas WHERE id_venta = @id_venta AND id_producto = @id_producto)
        UPDATE detalle_ventas SET cantidad = cantidad + @cantidad
        WHERE id_venta = @id_venta AND id_producto = @id_producto;
    ELSE
        INSERT INTO detalle_ventas (id_venta, id_producto, cantidad, precio_unitario)
        VALUES (@id_venta, @id_producto, @cantidad, @precio);

    UPDATE productos SET stock = stock - @cantidad WHERE id_producto = @id_producto;
END
GO

CREATE PROCEDURE spu_cerrarVenta
    @id_venta INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @alicuota DECIMAL(5,2) = 21.00;   -- precios de venta CON IVA incluido
    DECLARE @total DECIMAL(12,2), @neto DECIMAL(12,2);

    SELECT @total = SUM(precio_renglon) FROM detalle_ventas WHERE id_venta = @id_venta;

    IF @total IS NULL
        THROW 50034, 'La venta no tiene productos.', 1;

    SET @neto = ROUND(@total / (1 + @alicuota / 100), 2);

    UPDATE ventas
    SET total  = @total,
        neto   = @neto,
        iva    = @total - @neto,
        estado = 'CERRADA'
    WHERE id_venta = @id_venta AND estado = 'ABIERTA';

    IF @@ROWCOUNT = 0
        THROW 50035, 'La venta no está ABIERTA.', 1;
END
GO

CREATE PROCEDURE spu_anularVenta
    @id_venta INT,
    @motivo   VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;

        -- Primero cambia el estado: si dos PC anulan la misma venta a la vez, la segunda
        -- espera, ya no la encuentra CERRADA y el stock se devuelve una sola vez
        UPDATE ventas
        SET estado = 'ANULADA', fecha_anulacion = GETDATE(), motivo_anulacion = @motivo
        WHERE id_venta = @id_venta AND estado = 'CERRADA';

        IF @@ROWCOUNT = 0
            THROW 50036, 'Solo se pueden anular ventas CERRADAS.', 1;

        -- Devuelve el stock de todos los renglones (UPDATE con JOIN = sirve para N filas)
        UPDATE p
        SET p.stock = p.stock + d.cantidad
        FROM productos p
        JOIN detalle_ventas d ON d.id_producto = p.id_producto
        WHERE d.id_venta = @id_venta;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE spu_mostrarVentas
    @desde      DATE,
    @hasta      DATE,
    @id_cliente INT = NULL,
    @estado     VARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_venta, fecha, cliente, tipo_comprobante, metodo_pago, vendedor, total, estado
    FROM vw_ventas
    WHERE fecha >= @desde AND fecha < DATEADD(DAY, 1, @hasta)
      AND (@id_cliente IS NULL OR id_cliente = @id_cliente)
      AND (@estado     IS NULL OR estado     = @estado)
      AND estado <> 'ABIERTA'
    ORDER BY fecha DESC;
END
GO

CREATE PROCEDURE spu_obtenerVentaCabecera
    @id_venta INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_ventas WHERE id_venta = @id_venta;
END
GO

CREATE PROCEDURE spu_mostrarDetalleVenta
    @id_venta INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.id_venta, d.id_producto, p.codigo_barra, p.descripcion, p.talle, p.color,
           d.cantidad, d.precio_unitario, d.precio_renglon
    FROM detalle_ventas d
    JOIN vw_productos p ON p.id_producto = d.id_producto
    WHERE d.id_venta = @id_venta
    ORDER BY p.descripcion, p.orden_talle;
END
GO

/* =====================================================================
   9) STORED PROCEDURES - REPORTES / DASHBOARD
   ===================================================================== */

CREATE PROCEDURE spu_rptVentasPorFecha
    @desde DATE,
    @hasta DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_venta, fecha, dia, cliente, tipo_comprobante, metodo_pago, vendedor, neto, iva, total
    FROM vw_ventas
    WHERE estado = 'CERRADA'
      AND fecha >= @desde AND fecha < DATEADD(DAY, 1, @hasta)
    ORDER BY fecha;
END
GO

CREATE PROCEDURE spu_rptVentasPorMetodoPago
    @desde DATE,
    @hasta DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT metodo_pago, COUNT(*) AS cantidad_ventas, SUM(total) AS total
    FROM vw_ventas
    WHERE estado = 'CERRADA'
      AND fecha >= @desde AND fecha < DATEADD(DAY, 1, @hasta)
    GROUP BY metodo_pago
    ORDER BY total DESC;
END
GO

CREATE PROCEDURE spu_rptProductosMasVendidos
    @desde DATE,
    @hasta DATE,
    @top   INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@top)
           p.descripcion, p.categoria, p.talle, p.color,
           SUM(d.cantidad)       AS unidades,
           SUM(d.precio_renglon) AS importe
    FROM detalle_ventas d
    JOIN ventas       v ON v.id_venta    = d.id_venta
    JOIN vw_productos p ON p.id_producto = d.id_producto
    WHERE v.estado = 'CERRADA'
      AND v.fecha >= @desde AND v.fecha < DATEADD(DAY, 1, @hasta)
    GROUP BY p.descripcion, p.categoria, p.talle, p.color
    ORDER BY unidades DESC, importe DESC;
END
GO

CREATE PROCEDURE spu_resumenDelDia
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        (SELECT COUNT(*)              FROM ventas WHERE estado = 'CERRADA' AND CAST(fecha AS DATE) = CAST(GETDATE() AS DATE)) AS ventas_hoy,
        (SELECT ISNULL(SUM(total), 0) FROM ventas WHERE estado = 'CERRADA' AND CAST(fecha AS DATE) = CAST(GETDATE() AS DATE)) AS total_hoy,
        (SELECT COUNT(*)              FROM productos WHERE activo = 1 AND stock <= stock_minimo)                                AS productos_stock_bajo;
END
GO

/* =====================================================================
   10) UTILIDADES
   ===================================================================== */

-- OJO: la carpeta tiene que tener permiso de escritura para la cuenta del servicio
-- de SQL Server (NT Service\MSSQL$SQLEXPRESS). La carpeta "Backup" de la instancia ya lo tiene:
-- C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\Backup
CREATE PROCEDURE spu_backupFull
    @carpeta NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @db SYSNAME = DB_NAME();
    DECLARE @archivo NVARCHAR(400) = @carpeta + N'\' + @db + N'_' + FORMAT(GETDATE(), 'yyyyMMdd_HHmmss') + N'.bak';
    BACKUP DATABASE @db TO DISK = @archivo WITH INIT, NAME = N'Backup full comercio';
    SELECT @archivo AS archivo;
END
GO

/* =====================================================================
   11) DATOS INICIALES
   ===================================================================== */

INSERT INTO condiciones_iva (descripcion, tipo_comprobante, discrimina_iva) VALUES
('CONSUMIDOR FINAL',      'B', 0),
('MONOTRIBUTISTA',        'B', 0),
('EXENTO',                'B', 0),
('RESPONSABLE INSCRIPTO', 'A', 1);

INSERT INTO metodos_pago (descripcion) VALUES
('Efectivo'), ('Débito'), ('Crédito'), ('Transferencia'), ('Mercado Pago');

INSERT INTO categorias (descripcion) VALUES
('Remeras'), ('Pantalones'), ('Buzos'), ('Camperas'), ('Vestidos'), ('Calzado'), ('Accesorios');

INSERT INTO talles (descripcion, orden) VALUES
('XS', 1), ('S', 2), ('M', 3), ('L', 4), ('XL', 5), ('XXL', 6), ('ÚNICO', 99);

INSERT INTO colores (descripcion) VALUES
('Negro'), ('Blanco'), ('Gris'), ('Azul'), ('Rojo'), ('Verde'), ('Beige');

-- id_cliente = 1 SIEMPRE es el consumidor final genérico (cliente por defecto en Ventas)
INSERT INTO clientes (razon_social, id_condicion) VALUES ('CONSUMIDOR FINAL', 1);

-- Usuario inicial de prueba. CAMBIAR la clave al primer ingreso.
DECLARE @id INT;
EXEC spu_altaUsuario 'admin', 'Administrador', 'admin123', 'ADMIN', @id OUTPUT;

-- Productos de ejemplo (una fila = una prenda en un talle y color)
INSERT INTO productos (codigo_barra, descripcion, id_categoria, id_talle, id_color, precio_costo, precio_venta, stock, stock_minimo) VALUES
('7790000000011', 'Remera básica algodón', 1, 2, 1,  6000, 12000, 10, 3),
('7790000000012', 'Remera básica algodón', 1, 3, 1,  6000, 12000,  2, 3),
('7790000000013', 'Remera básica algodón', 1, 4, 2,  6000, 12000,  8, 3),
('7790000000021', 'Jean recto',            2, 3, 4, 18000, 35000,  5, 2),
('7790000000031', 'Buzo canguro',          3, 4, 3, 15000, 29000,  0, 2);
GO
