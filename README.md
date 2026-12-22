# Sistema de comercio para tienda de ropa

Sistema de escritorio para el mostrador de una tienda de ropa: ventas con control de stock por talle y color, clientes, productos, comprobantes A y B con IVA, reportes y usuarios con permisos. Está hecho en **C# con Windows Forms** y **SQL Server**.

> **In English:** a desktop point-of-sale system for a clothing store, built with C# (Windows Forms, .NET Framework 4.8) and SQL Server. It tracks stock by size and color, records each sale in a single transaction, prints receipts and reports (RDLC) and has role-based permissions. All data access goes through 47 parameterized stored procedures.

![Punto de venta con dos productos y el IVA discriminado](docs/capturas/venta.png)

## Qué incluye

| Área | Implementación |
|---|---|
| Ventas | Carrito con buscadores y atajos de teclado, control de stock y comprobante A o B según el cliente |
| Consulta | Ventas por período, estado y cliente, reimpresión y anulación con devolución de stock |
| Productos | Una variante por talle y color, margen, stock mínimo y aviso de reposición |
| Clientes | Condición frente al IVA, CUIT o DNI sin repetir y alta rápida desde la venta |
| Reportes | 5 en RDLC, con vista previa, impresión y exportación a PDF, Excel y Word |
| Usuarios | Roles ADMIN y VENDEDOR, y claves guardadas con hash y salt |
| Base de datos | 10 tablas, 2 vistas y 47 stored procedures |

| Productos | Consulta de ventas |
|---|---|
| ![Productos filtrados por categoría, con el stock bajo en amarillo](docs/capturas/productos.png) | ![Consulta con una venta anulada, tachada](docs/capturas/consulta-ventas.png) |
| **Menú con el resumen del día** | **Comprobante A** |
| ![Menú principal con ventas, facturación y stock bajo](docs/capturas/menu.png) | ![Comprobante con neto, IVA y total](docs/capturas/comprobante.png) |

## Cómo levantarlo

Requisitos: Windows, Visual Studio 2022 con *Desarrollo de escritorio de .NET* y SQL Server 2022 Express o LocalDB.

1. Crear la base, desde la carpeta del proyecto o abriendo los scripts en SSMS:

   ```powershell
   sqlcmd -S .\SQLEXPRESS -E -b -I -i database\01_crear_bd_comercio.sql
   sqlcmd -S .\SQLEXPRESS -E -b -I -i database\02_datos_prueba.sql
   ```

2. Si el servidor no es `.\SQLEXPRESS`, cambiar `Data Source` en [`ComercioRopa/App.config`](ComercioRopa/App.config).
3. Abrir `ComercioRopa.sln` y apretar **F5**.
4. Entrar con `admin` / `admin123`, o con `vendedor` / `vend123` para ver los permisos limitados.

El detalle y los problemas frecuentes están en [Instalación y configuración](docs/instalacion.md).

## Decisiones de diseño

- **La venta es todo o nada.** Cabecera, renglones, stock y totales van en una sola transacción. Si falta stock de un producto, no se graba nada y el carrito queda igual.
- **El stock se bloquea al vender.** El procedure toma la fila del producto con `UPDLOCK`, para que dos cajas no vendan la misma última unidad.
- **Precio histórico.** Cada renglón guarda el precio del momento: un aumento no cambia las ventas anteriores.
- **Nada se borra.** Las bajas son lógicas, y una venta cerrada se anula con motivo en lugar de editarse.
- **Sin SQL en las pantallas.** Los formularios llaman a la capa de datos, y esta, a procedures con parámetros.
- **Una pantalla para cuatro tablas.** Categorías, talles, colores y métodos de pago comparten formulario y código.

## Limitaciones

- El comprobante es interno: no hay factura electrónica ni conexión con ARCA.
- La alícuota del 21 % es fija y está en dos lugares: el procedure que cierra la venta y el cálculo que muestra la pantalla.
- Se anula la venta completa; no hay devoluciones parciales.
- Los permisos por rol los controla el programa. La base no los vuelve a verificar.
- Las claves usan SHA-256 con salt. Un algoritmo lento, como PBKDF2 o Argon2, resistiría mejor un ataque por fuerza bruta.
- No hay pruebas automatizadas en el repositorio; la verificación es un [recorrido manual](docs/pruebas.md).

## Documentación

| Documento | Contenido |
|---|---|
| [Instalación y configuración](docs/instalacion.md) | Requisitos, base, conexión y problemas frecuentes |
| [Arquitectura](docs/arquitectura.md) | Capas, recorrido de los datos, transacción de la venta y cómo agregar un reporte |
| [Base de datos](docs/base-de-datos.md) | Diagrama, tablas, procedures y errores propios |
| [Reglas de negocio](docs/reglas-de-negocio.md) | Permisos, ventas, IVA y comprobantes |
| [Pantallas y reportes](docs/pantallas-y-reportes.md) | Navegación, atajos y reportes |
| [Pruebas](docs/pruebas.md) | Recorrido completo con los resultados esperados |

## Estructura

```
├── ComercioRopa.sln       solución de Visual Studio
├── ComercioRopa/          código del programa
│   ├── Formularios/       pantallas
│   ├── Datos/             acceso a SQL Server
│   ├── Entidades/         clases de datos
│   ├── Utilidades/        sesión, mensajes y validaciones
│   └── Reportes/          diseños RDLC
├── database/              scripts para crear la base y cargar datos de prueba
└── docs/                  documentación, diagrama y capturas
```

## Créditos

Hecho por **Federico Petas** como proyecto final de Programación I (2026).

Los clientes, productos y ventas de los ejemplos son inventados.
