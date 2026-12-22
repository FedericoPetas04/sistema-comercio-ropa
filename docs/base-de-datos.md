# Base de datos

Base `comercio` en SQL Server: **10 tablas, 2 vistas y 47 stored procedures**. No usa triggers. Se crea completa con [`01_crear_bd_comercio.sql`](../database/01_crear_bd_comercio.sql).

![Diagrama entidad-relación](diagrama-der.png)

## Tablas

| Tabla | Qué guarda | Restricciones principales |
|---|---|---|
| `condiciones_iva` | Condición frente al IVA y letra de comprobante que le corresponde (A o B) | Lista fija, sin pantalla de carga |
| `metodos_pago`, `categorias`, `talles`, `colores` | Listas que alimentan los combos | Descripción única. `talles.orden` ordena S antes que M |
| `usuarios` | Acceso al sistema, rol y hash de la clave | Usuario único, rol `ADMIN` o `VENDEDOR` |
| `clientes` | Clientes y su condición de IVA | CUIT/DNI opcional pero sin repetir. El cliente 1 es CONSUMIDOR FINAL |
| `productos` | Una fila por **prenda + talle + color**, con su stock | Combinación única, precio de venta mayor que 0, stock nunca negativo |
| `ventas` | Cabecera: cliente, vendedor, pago, totales y estado | Estado `ABIERTA`, `CERRADA` o `ANULADA` |
| `detalle_ventas` | Renglones de cada venta | Clave compuesta: un producto aparece una sola vez por venta |

Las claves primarias son `INT IDENTITY`, salvo la de `detalle_ventas`. Los importes son `DECIMAL(12,2)`. Todas las restricciones tienen nombre (`PK_`, `FK_`, `UQ_`, `CK_`, `DF_`) para que los errores se entiendan.

| Vista | Para qué |
|---|---|
| `vw_productos` | Producto con los nombres de categoría, talle y color, y la marca `stock_bajo` |
| `vw_ventas` | Venta con los nombres de cliente, método de pago y vendedor |

## Decisiones de diseño

**Una fila por variante.** "Remera básica" negra en S, M y L son tres filas, porque el stock se lleva por talle y color. La alternativa, separar artículo y variante en dos tablas, evita repetir la descripción y el precio, pero convierte la carga en un maestro-detalle. Para este tamaño no lo justificaba.

**Precio histórico.** `detalle_ventas.precio_unitario` es una copia del precio al momento de vender. Si después el producto aumenta, la venta vieja sigue mostrando lo que se cobró. `neto`, `iva` y `total` se guardan por el mismo motivo. `precio_renglon` es una columna calculada, así que no puede quedar desactualizada.

**Únicos filtrados.** El CUIT/DNI y el código de barras son opcionales. Un `UNIQUE` común aceptaría un solo `NULL`; un índice único con `WHERE ... IS NOT NULL` permite varios vacíos y ningún valor repetido.

**Baja lógica.** Nada se borra: se marca `activo = 0`. Deja de aparecer en combos y buscadores, y las ventas anteriores no pierden sus datos.

**Stock en los procedures, no en triggers.** Hay un solo lugar que descuenta (`spu_altaDetalleVenta`) y uno que devuelve (`spu_anularVenta`), a la vista de quien lee el código.

## Stored procedures

El nombre sigue el formato `spu_<acción><Entidad>`. Los de alta devuelven el id nuevo en un parámetro `OUTPUT`.

| Área | Procedures |
|---|---|
| Usuarios | `spu_login`, `spu_mostrarUsuarios`, `spu_altaUsuario`, `spu_updateUsuario`, `spu_resetearClave`, `spu_cambiarClave` |
| Listas | `spu_mostrarCondicionesIva` y, para categorías, talles, colores y métodos de pago, los cuatro de `mostrar`, `alta`, `update` y `baja` |
| Clientes | `spu_mostrarClientes`, `spu_obtenerCliente`, `spu_altaCliente`, `spu_updateCliente`, `spu_bajaCliente` |
| Productos | `spu_mostrarProductos`, `spu_obtenerProducto`, `spu_buscarProductoPorCodigoBarra` *, `spu_productosStockBajo`, `spu_altaProducto`, `spu_updateProducto`, `spu_bajaProducto` |
| Ventas | `spu_altaVenta`, `spu_altaDetalleVenta`, `spu_cerrarVenta`, `spu_anularVenta`, `spu_mostrarVentas`, `spu_obtenerVentaCabecera`, `spu_mostrarDetalleVenta` |
| Reportes y sistema | `spu_rptVentasPorFecha`, `spu_rptVentasPorMetodoPago` *, `spu_rptProductosMasVendidos` *, `spu_resumenDelDia`, `spu_backupFull` |

\* Están en la base, pero el programa todavía no los usa.

### Cómo se graba una venta

1. `spu_altaVenta` crea la cabecera en estado `ABIERTA` y copia la letra de comprobante del cliente.
2. `spu_altaDetalleVenta`, una vez por producto: bloquea la fila del producto, controla el stock, guarda el renglón con el precio actual y descuenta.
3. `spu_cerrarVenta` calcula total, neto e IVA, y pasa la venta a `CERRADA`.

El programa ejecuta los tres dentro de una misma transacción. El bloqueo del paso 2 es lo que evita que dos cajas vendan la misma última unidad:

```sql
SELECT @precio = precio_venta, @stock = stock, @desc = descripcion
FROM productos WITH (UPDLOCK, ROWLOCK)
WHERE id_producto = @id_producto AND activo = 1;
```

`spu_anularVenta` abre su propia transacción: marca la venta como anulada, con la fecha y el motivo, y devuelve el stock de todos los renglones. El cambio de estado va primero y solo se aplica si la venta sigue cerrada: si dos PC la anulan a la vez, la segunda recibe el error 50036 y el stock se devuelve una sola vez.

### Errores propios

Se lanzan con `THROW`, y el programa muestra el mensaje tal cual.

| Nº | Cuándo |
|---|---|
| 50010 | La clave actual no es correcta |
| 50020 | Se intentó dar de baja a CONSUMIDOR FINAL |
| 50030 | El cliente no existe o está inactivo |
| 50031 | Se agregó un renglón a una venta que no está abierta |
| 50032 | El producto no existe o está inactivo |
| 50033 | Stock insuficiente |
| 50034 | La venta no tiene productos |
| 50035 | Se intentó cerrar una venta que no está abierta |
| 50036 | Se intentó anular una venta que no está cerrada |

## Claves de usuario

La tabla `usuarios` no guarda claves. Guarda `clave_hash`, que es el SHA-256 de un valor al azar más la clave, y `clave_salt`, ese valor al azar, distinto para cada usuario. `spu_login` repite la cuenta con la clave escrita y compara los resultados: el hash nunca sale de la base.
