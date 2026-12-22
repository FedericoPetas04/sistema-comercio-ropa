# Instalación y configuración

## Requisitos

| Qué | Detalle |
|---|---|
| Windows | 10 u 11, de 64 bits |
| Visual Studio 2022 | Con la carga de trabajo **Desarrollo de escritorio de .NET** y el paquete de compatibilidad de .NET Framework 4.8 |
| SQL Server | 2022 Express, o LocalDB (viene con Visual Studio) |
| SSMS | Opcional, para ejecutar los scripts con una ventana |
| Internet | Solo la primera vez: Visual Studio descarga el paquete NuGet del ReportViewer |

Para editar los reportes con el diseñador visual hace falta la extensión *Microsoft RDLC Report Designer 2022*. Para compilar y usar el programa, no.

## 1. Crear la base

Los scripts están en [`database/`](../database/) y se ejecutan en este orden:

| Script | Qué hace |
|---|---|
| `01_crear_bd_comercio.sql` | Crea la base `comercio`: tablas, vistas, procedures, listas iniciales y el usuario `admin` |
| `02_datos_prueba.sql` | Opcional. Agrega clientes, productos y usuarios inventados. Se puede ejecutar más de una vez sin duplicar nada |

**Con SSMS:** abrir cada archivo y ejecutarlo completo (F5).

**Desde la consola**, en la carpeta del proyecto:

```powershell
sqlcmd -S .\SQLEXPRESS -E -b -I -i database\01_crear_bd_comercio.sql
sqlcmd -S .\SQLEXPRESS -E -b -I -i database\02_datos_prueba.sql
```

Si ya existe una base llamada `comercio`, el primer script falla: hay que renombrarla o borrarla antes.

## 2. Configurar la conexión

Todo se configura en [`ComercioRopa/App.config`](../ComercioRopa/App.config). Al compilar, se copia junto al programa como `ComercioRopa.exe.config`, y ahí se puede cambiar sin recompilar.

| Clave | Para qué | Valor inicial |
|---|---|---|
| `cnComercio` | Cadena de conexión | `.\SQLEXPRESS`, base `comercio`, autenticación de Windows |
| `NombreComercio` | Nombre en el login y en los reportes | Tienda de Ropa |
| `DatosComercio` | Dirección y teléfono del comprobante | Datos de ejemplo |
| `CarpetaBackup` | Dónde se guardan los `.bak` | Carpeta `Backup` de SQL Server 2022 Express |

`Data Source` según el servidor:

| Servidor | Valor |
|---|---|
| SQL Server Express | `.\SQLEXPRESS` |
| Instancia predeterminada | `.` |
| LocalDB | `(localdb)\MSSQLLocalDB` |

En `CarpetaBackup` tiene que poder escribir la **cuenta del servicio** de SQL Server, no la del usuario. Con otra versión, la ruta cambia (por ejemplo `MSSQL15.SQLEXPRESS`). Con LocalDB sirve cualquier carpeta propia.

## 3. Compilar y ejecutar

Abrir `ComercioRopa.sln` y apretar **F5**. Desde la *Developer PowerShell* de Visual Studio también se puede compilar así:

```powershell
msbuild ComercioRopa.sln -restore -p:Configuration=Release
```

El programa queda en `ComercioRopa\bin\Release\ComercioRopa.exe`.

## Usuarios iniciales

| Usuario | Clave | Rol | Lo crea |
|---|---|---|---|
| `admin` | `admin123` | ADMIN | `01_crear_bd_comercio.sql` |
| `vendedor` | `vend123` | VENDEDOR | `02_datos_prueba.sql` |
| `exempleado` | `baja123` | VENDEDOR, **inactivo** | `02_datos_prueba.sql` |

Son claves de prueba. Para usar el sistema en serio, hay que cambiar la de `admin` en **Administración → Cambiar mi clave**.

## Problemas frecuentes

| Qué pasa | Qué hacer |
|---|---|
| "No se pudo conectar a SQL Server" | Revisar que el servicio **SQL Server (SQLEXPRESS)** esté iniciado y que `Data Source` sea el correcto |
| "No se encontró la base de datos 'comercio'" | Falta ejecutar `01_crear_bd_comercio.sql` |
| "SQL Server rechazó el inicio de sesión" | El usuario de Windows no tiene permiso en esa instancia |
| Faltan paquetes al compilar | Clic derecho en la solución → **Restaurar paquetes NuGet** |
| El backup da error de acceso | La cuenta del servicio no puede escribir en `CarpetaBackup` |
| Al depurar, exportar a PDF se detiene en `PInvokeStackImbalance` | Es un aviso del depurador por un defecto del ReportViewer en 32 bits. El proyecto ya viene con `Prefer32Bit` desactivado para evitarlo |
