/* =====================================================================
   BD comercio  -  DATOS DE PRUEBA
   Uso    : ejecutar DESPUÉS de 01_crear_bd_comercio.sql (SSMS → F5).
   Se puede correr varias veces: cada bloque inserta solo lo que falta,
   así que no duplica nada ni pisa lo que cargaste a mano.
   Todos los nombres, CUIT y DNI son inventados.
   ===================================================================== */

USE comercio;
GO
SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ---------------------------------------------------------------------
   1) TABLAS AUXILIARES: talles numéricos para calzado y un color más
   --------------------------------------------------------------------- */

-- Talles de calzado. El "orden" los ubica después de XXL y antes de ÚNICO (99)
INSERT INTO talles (descripcion, orden)
SELECT v.descripcion, v.orden
FROM (VALUES ('38', 10), ('39', 11), ('40', 12), ('41', 13), ('42', 14)) AS v(descripcion, orden)
WHERE NOT EXISTS (SELECT 1 FROM talles t WHERE t.descripcion = v.descripcion);

-- Color para cinturones y calzado
INSERT INTO colores (descripcion)
SELECT 'Marrón'
WHERE NOT EXISTS (SELECT 1 FROM colores WHERE descripcion = 'Marrón');
GO

/* ---------------------------------------------------------------------
   2) USUARIOS: un vendedor activo y uno dado de baja
   Se crean con spu_altaUsuario para que la clave quede hasheada con salt.
   --------------------------------------------------------------------- */

DECLARE @id_usuario INT;

-- vendedor / vend123 → para probar los permisos del rol VENDEDOR
IF NOT EXISTS (SELECT 1 FROM usuarios WHERE usuario = 'vendedor')
    EXEC spu_altaUsuario 'vendedor', 'Vendedor de mostrador', 'vend123', 'VENDEDOR', @id_usuario OUTPUT;

-- exempleado / baja123 → inactivo: el login lo tiene que rechazar
IF NOT EXISTS (SELECT 1 FROM usuarios WHERE usuario = 'exempleado')
BEGIN
    EXEC spu_altaUsuario 'exempleado', 'Ex empleado', 'baja123', 'VENDEDOR', @id_usuario OUTPUT;
    UPDATE usuarios SET activo = 0 WHERE id_usuario = @id_usuario;
END
GO

/* ---------------------------------------------------------------------
   3) CLIENTES: uno por cada condición de IVA y uno inactivo
   La condición se busca por su descripción (no por id) para no depender
   del orden en que se cargaron. La clave para no repetir es la razón social.
   --------------------------------------------------------------------- */

INSERT INTO clientes (razon_social, cuit_dni, id_condicion, telefono, email, direccion, activo)
SELECT v.razon_social, v.cuit_dni, c.id_condicion, v.telefono, v.email, v.direccion, v.activo
FROM (VALUES
    ('TEXTIL DEL NORTE S.R.L.',     '30714523682', 'RESPONSABLE INSCRIPTO', '0381 421-5566',  'compras@textil.example.com', 'San Martín 1450, San Miguel de Tucumán', 1),
    ('BOUTIQUE LA ESQUINA S.A.',    '30709852147', 'RESPONSABLE INSCRIPTO', '011 4785-2210',  'administracion@laesquina.example.com', 'Av. Cabildo 2280, CABA',              1),
    ('PEREZ, JUAN CARLOS',          '20287654325', 'MONOTRIBUTISTA',        '11 5432-8890',   'jcperez@example.com',             'Belgrano 845, Quilmes',                  1),
    ('ASOCIACION CIVIL BARRIO SUR', '30698745122', 'EXENTO',                '0341 456-7788',  'contacto@barriosur.example.com',     'Mitre 320, Rosario',                     1),
    ('GOMEZ, MARIA LAURA',          '32456789',    'CONSUMIDOR FINAL',      '11 6123-4455',   'mlgomez@example.com',           'Rivadavia 5120, CABA',                   1),
    ('RODRIGUEZ, LUCIA',            '40123456',    'CONSUMIDOR FINAL',      '351 488-1200',   NULL,                            NULL,                                     1),
    ('FERNANDEZ, PABLO',            '29876543',    'CONSUMIDOR FINAL',      NULL,             NULL,                            NULL,                                     0)   -- inactivo: aparece solo con "Ver inactivos"
) AS v(razon_social, cuit_dni, condicion, telefono, email, direccion, activo)
JOIN condiciones_iva c ON c.descripcion = v.condicion
WHERE NOT EXISTS (SELECT 1 FROM clientes x WHERE x.razon_social = v.razon_social)
  AND NOT EXISTS (SELECT 1 FROM clientes x WHERE x.cuit_dni = v.cuit_dni);   -- respeta el índice único de CUIT/DNI
GO

/* ---------------------------------------------------------------------
   4) PRODUCTOS: una fila = una prenda en un talle y un color
   Hay casos a propósito para probar la pantalla y los reportes:
     - stock 0                → fila en rojo (sin stock)
     - stock <= stock mínimo  → fila en amarillo y sale en R3 Stock bajo
     - un producto inactivo   → aparece solo con "Ver inactivos"
   Categoría, talle y color se buscan por descripción.
   --------------------------------------------------------------------- */

INSERT INTO productos (codigo_barra, descripcion, id_categoria, id_talle, id_color,
                       precio_costo, precio_venta, stock, stock_minimo, activo)
SELECT v.codigo_barra, v.descripcion, cat.id_categoria, t.id_talle, col.id_color,
       v.precio_costo, v.precio_venta, v.stock, v.stock_minimo, v.activo
FROM (VALUES
    -- Remeras (se suman a las 3 que trae el script 01)
    ('7790000000014', 'Remera básica algodón',      'Remeras',    'M',     'Blanco',  6000, 12000, 12,  3, 1),
    ('7790000000015', 'Remera básica algodón',      'Remeras',    'XL',    'Negro',   6000, 12000,  4,  3, 1),
    ('7790000000016', 'Remera oversize estampada',  'Remeras',    'L',     'Gris',    8500, 17500,  6,  2, 1),
    ('7790000000017', 'Remera vintage lavada',      'Remeras',    'M',     'Verde',   7000, 14000,  3,  2, 0),   -- inactiva
    -- Pantalones
    ('7790000000022', 'Jean recto',                 'Pantalones', 'S',     'Azul',   18000, 35000,  3,  2, 1),
    ('7790000000023', 'Jean recto',                 'Pantalones', 'L',     'Azul',   18000, 35000,  7,  2, 1),
    ('7790000000024', 'Jean recto',                 'Pantalones', 'L',     'Negro',  18000, 35000,  1,  2, 1),   -- stock bajo
    ('7790000000025', 'Pantalón cargo gabardina',   'Pantalones', 'M',     'Beige',  16000, 31000,  4,  2, 1),
    -- Buzos
    ('7790000000032', 'Buzo canguro',               'Buzos',      'M',     'Gris',   15000, 29000,  6,  2, 1),
    ('7790000000033', 'Buzo canguro',               'Buzos',      'M',     'Negro',  15000, 29000,  9,  2, 1),
    -- Camperas
    ('7790000000041', 'Campera rompeviento',        'Camperas',   'M',     'Negro',  25000, 48000,  4,  2, 1),
    ('7790000000042', 'Campera rompeviento',        'Camperas',   'L',     'Verde',  25000, 48000,  2,  2, 1),   -- stock = mínimo
    ('7790000000043', 'Campera de jean',            'Camperas',   'L',     'Azul',   22000, 42000,  3,  1, 1),
    -- Vestidos
    ('7790000000051', 'Vestido floreado',           'Vestidos',   'S',     'Rojo',   14000, 27000,  5,  2, 1),
    ('7790000000052', 'Vestido floreado',           'Vestidos',   'M',     'Beige',  14000, 27000,  0,  2, 1),   -- sin stock
    -- Calzado (usa los talles numéricos de arriba)
    ('7790000000061', 'Zapatillas urbanas',         'Calzado',    '40',    'Blanco', 30000, 58000,  3,  1, 1),
    ('7790000000062', 'Zapatillas urbanas',         'Calzado',    '42',    'Negro',  30000, 58000,  2,  1, 1),
    ('7790000000063', 'Botas de cuero',             'Calzado',    '39',    'Marrón', 38000, 72000,  1,  1, 1),   -- stock = mínimo
    -- Accesorios (talle ÚNICO)
    ('7790000000071', 'Gorra con visera',           'Accesorios', 'ÚNICO', 'Negro',   4000,  8500, 15,  5, 1),
    ('7790000000072', 'Cinturón de cuero',          'Accesorios', 'ÚNICO', 'Marrón',  5500, 11000,  6,  3, 1),
    ('7790000000073', 'Medias deportivas pack x3',  'Accesorios', 'ÚNICO', 'Blanco',  2500,  5200, 20, 10, 1)
) AS v(codigo_barra, descripcion, categoria, talle, color, precio_costo, precio_venta, stock, stock_minimo, activo)
JOIN categorias cat ON cat.descripcion = v.categoria
JOIN talles     t   ON t.descripcion   = v.talle
JOIN colores    col ON col.descripcion = v.color
WHERE NOT EXISTS (SELECT 1 FROM productos p WHERE p.codigo_barra = v.codigo_barra)
  AND NOT EXISTS (SELECT 1 FROM productos p                                   -- respeta UQ_productos_variante
                  WHERE p.descripcion = v.descripcion AND p.id_talle = t.id_talle AND p.id_color = col.id_color);
GO

/* ---------------------------------------------------------------------
   5) CONTROL: cuántas filas quedaron en cada tabla
   --------------------------------------------------------------------- */

SELECT 'usuarios' AS tabla, COUNT(*) AS filas, SUM(CASE WHEN activo = 1 THEN 1 ELSE 0 END) AS activas FROM usuarios
UNION ALL SELECT 'clientes',  COUNT(*), SUM(CASE WHEN activo = 1 THEN 1 ELSE 0 END) FROM clientes
UNION ALL SELECT 'productos', COUNT(*), SUM(CASE WHEN activo = 1 THEN 1 ELSE 0 END) FROM productos
UNION ALL SELECT 'talles',    COUNT(*), SUM(CASE WHEN activo = 1 THEN 1 ELSE 0 END) FROM talles
UNION ALL SELECT 'colores',   COUNT(*), SUM(CASE WHEN activo = 1 THEN 1 ELSE 0 END) FROM colores;
GO
