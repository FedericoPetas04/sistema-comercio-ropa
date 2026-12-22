# Pantallas y reportes

## Navegación

```mermaid
flowchart TD
    L[frmLogin] --> M[frmMain · menú]
    M --> C[frmClientes]
    M --> P[frmProductos]
    M --> V[frmVentas]
    M --> CV[frmConsultaVentas]
    M --> R[frmReportes]
    M --> T[frmTablasAuxiliares]
    M --> U[frmUsuarios]
    M --> CC[frmCambiarClave]
    V -- F2 --> BC[frmBuscarCliente]
    V -- F4 --> BP[frmBuscarProducto]
    V -- F5 --> CV
    BC -- cliente nuevo --> C
    CV -- anular --> MA[frmMotivoAnulacion]
    U -- resetear clave --> CC
    V & CV & C & P & R --> VR[frmVisorReporte]
```

## Pantallas

| Pantalla | Para qué | Rol |
|---|---|---|
| `frmLogin` | Ingreso, con 3 intentos | Todos |
| `frmMain` | Menú, resumen del día, cambio de usuario y backup | Todos |
| `frmClientes` | Carga de clientes, búsqueda y listado | Todos; baja solo ADMIN |
| `frmProductos` | Carga de productos, variantes, filtros y colores de stock | ADMIN; VENDEDOR consulta |
| `frmVentas` | Punto de venta | Todos |
| `frmBuscarCliente`, `frmBuscarProducto` | Buscadores que abre la venta | Todos |
| `frmConsultaVentas` | Ventas anteriores, detalle, reimpresión y anulación | Todos; anular solo ADMIN |
| `frmMotivoAnulacion` | Pide el motivo al anular | ADMIN |
| `frmTablasAuxiliares` | Categorías, talles, colores y métodos de pago | ADMIN |
| `frmUsuarios` | Alta y edición de usuarios, reseteo de claves | ADMIN |
| `frmCambiarClave` | Cambio de la clave propia | Todos |
| `frmReportes` | Elección de reportes y sus parámetros | Todos |
| `frmVisorReporte` | Vista previa, impresión y exportación | Todos |

### Productos

La grilla marca en rojo lo que no tiene stock y en amarillo lo que llegó al mínimo. **Nueva variante** copia la prenda elegida para cargar otro talle o color sin escribir todo de nuevo.

![Productos filtrados por categoría](capturas/productos.png)

### Consulta de ventas

Las ventas anuladas quedan visibles, tachadas y con su motivo, y no suman al total.

![Consulta de ventas con una anulada](capturas/consulta-ventas.png)

## Atajos de teclado

| Dónde | Tecla | Acción |
|---|---|---|
| Menú | F9 | Nueva venta |
| Ventas | F2 / F4 | Buscar cliente / buscar producto |
| Ventas | Enter | Agregar el producto elegido |
| Ventas | F3 o Supr | Quitar el renglón |
| Ventas | F5 | Consultar ventas |
| Ventas | F12 | Finalizar |
| Pantallas de carga | Ctrl+N / Ctrl+G | Nuevo / guardar |
| Todas | Esc | Cancelar o cerrar |

## Reportes

Se ven en `frmVisorReporte`, que permite imprimir, buscar, hacer zoom y exportar a PDF, Excel y Word.

| Reporte | Diseño | Parámetros | Se abre desde |
|---|---|---|---|
| Listado de clientes | `rptClientes.rdlc` | — | Clientes, menú y centro de reportes |
| Lista de precios y stock | `rptProductos.rdlc` | Categoría | Productos, menú y centro de reportes |
| Stock bajo | `rptStockBajo.rdlc` | Categoría | Productos, menú, resumen del día y centro de reportes |
| Comprobante de venta | `rptComprobanteVenta.rdlc` | Venta | Al vender y desde la consulta |
| Ventas por período | `rptVentasPorFecha.rdlc` | Desde y hasta | Centro de reportes |

El comprobante A discrimina el IVA; el B muestra solo el total:

![Comprobante A](capturas/comprobante.png)

El de ventas por período agrupa por día e incluye solo las cerradas:

![Ventas por período](capturas/ventas-por-periodo.png)
