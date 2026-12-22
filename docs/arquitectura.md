# Arquitectura

Aplicación de escritorio en **C# con Windows Forms** (.NET Framework 4.8). Es un solo proyecto, separado en capas por carpetas.

## Capas

```
ComercioRopa/
├── Program.cs        arranque: formato argentino, prueba de conexión, login y menú
├── App.config        conexión, datos del comercio y carpeta de backup
├── Formularios/      14 pantallas, más Impresiones.cs, que abre los reportes
├── Entidades/        clases de datos: Cliente, Producto, Usuario, ItemVenta
├── Datos/            único lugar que se conecta a SQL Server
├── Utilidades/       sesión, mensajes, validaciones, grillas y combos
└── Reportes/         5 diseños .rdlc, incluidos dentro del .exe
```

- **Formularios** usa las demás capas y nunca escribe SQL.
- **Datos** llama a los procedures y nunca muestra mensajes.
- **Entidades** no depende de nadie.

## De un botón a la base

Así se guarda un cliente nuevo. Las demás pantallas de carga siguen el mismo camino:

```mermaid
sequenceDiagram
    participant F as frmClientes
    participant D as ClienteDatos
    participant C as Conexion
    participant S as SQL Server
    F->>F: ValidarCampos()
    F->>F: LeerCampos() arma un Cliente
    F->>D: Alta(cliente)
    D->>C: EjecutarNoQuery("spu_altaCliente", parámetros)
    C->>S: ejecuta el procedure
    S-->>F: id nuevo, o un error que se traduce y se muestra
```

Hay dos controles. El formulario revisa el **formato** (campos vacíos, largo del CUIT, email) y la base revisa las **reglas** (duplicados, relaciones, stock). Si la base rechaza el dato, lo escrito queda en pantalla para corregirlo.

## La venta

El carrito vive en memoria hasta finalizar. Recién ahí [`VentaDatos.Registrar`](../ComercioRopa/Datos/VentaDatos.cs) graba todo junto:

```mermaid
sequenceDiagram
    participant F as frmVentas
    participant V as VentaDatos
    participant S as SQL Server
    F->>V: Registrar(cliente, usuario, pago, carrito)
    V->>S: BEGIN TRANSACTION
    V->>S: spu_altaVenta
    loop por cada producto
        V->>S: spu_altaDetalleVenta (controla y descuenta stock)
    end
    V->>S: spu_cerrarVenta (neto, IVA y total)
    alt todo bien
        V->>S: COMMIT
        V-->>F: número de venta
    else algo falla
        V->>S: ROLLBACK
        V-->>F: error, y el carrito queda igual
    end
```

## Acceso a datos

[`Conexion.cs`](../ComercioRopa/Datos/Conexion.cs) concentra el uso de ADO.NET:

- Siempre stored procedures con `SqlParameter`; nunca SQL armado con texto del usuario. Eso evita la inyección SQL.
- Una conexión por operación, dentro de `using`.
- Tres métodos: `EjecutarTabla` (filas), `EjecutarNoQuery` (altas, cambios y bajas) y `EjecutarEscalar` (un valor).

[`Mensajes.TraducirError`](../ComercioRopa/Utilidades/Mensajes.cs) convierte los errores de SQL Server en texto entendible:

| Error | Significado |
|---|---|
| 50000 o más | Regla propia: se muestra el mensaje del procedure |
| 2627, 2601 | Dato repetido |
| 547 | Relación o valor no permitido |
| 4060, 18456 | No existe la base, o se rechazó el acceso |
| 53, 2, −1, −2 | Sin conexión |

## Pantallas de carga

Clientes, Productos, Usuarios y Tablas auxiliares comparten el mismo esquema, con tres modos:

| Modo | Qué se puede hacer |
|---|---|
| Consulta | Recorrer la grilla; los campos son de solo lectura |
| Alta | Cargar uno nuevo |
| Edición | Modificar el elegido |

`ActualizarControles()` habilita cada botón según el modo, la fila elegida y el rol. `frmTablasAuxiliares` es una sola pantalla para cuatro tablas, porque las cuatro tienen la misma forma.

## Detalles que conviene conocer

Problemas que aparecieron al desarrollar y cómo se resolvieron:

- **Grillas: `CurrentCellChanged`, no `SelectionChanged`.** Al elegir una fila desde el código, `SelectionChanged` se dispara antes de que cambie `CurrentRow`, y se mostraban los datos del registro anterior.
- **Visor: `SetDisplayMode` va en `RenderingComplete`.** Llamado antes, falla o corta el procesamiento del reporte.
- **64 bits.** `Prefer32Bit` está desactivado porque el ReportViewer tiene un defecto al exportar a PDF en 32 bits.
- **Fechas.** Los `DateTimePicker` usan el formato de Windows, no el del programa. Por eso llevan `CustomFormat = "dd/MM/yyyy"`.
- **`Focus()` no funciona en `Load`**, porque la ventana todavía no es visible. Se usa `ActiveControl`.

## Convenciones

- Controles con prefijo: `txt` texto, `cbo` combo, `nud` número, `dgv` grilla, `btn` botón, `lbl` etiqueta, `chk` casilla, `dtp` fecha, `tsm` ítem de menú.
- Código en PascalCase y camelCase; tablas y columnas en `snake_case`.
- Dinero siempre en `decimal`.
- Las letras A a E de algunos comentarios identifican los cinco módulos principales: login, menú, clientes, productos y ventas.

## Cómo agregar un reporte

1. Crear o elegir el procedure y sumar el método en `ReporteDatos`.
2. Diseñar el `.rdlc` en `Reportes/`, con acción de compilación **Recurso incrustado**.
3. Agregar un método en `Impresiones`. El nombre del `ReportDataSource` tiene que ser igual al del DataSet del diseño.
4. Sumarlo a `frmReportes`: el `enum`, la lista, la descripción y el `case` de `Generar()`.

Los procedures de *ventas por método de pago* y *productos más vendidos* ya están hechos.
