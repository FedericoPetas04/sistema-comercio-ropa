# Pruebas

El repositorio no incluye pruebas automatizadas. La verificación es este recorrido manual, que pasa por todas las funciones y lleva alrededor de una hora.

**Antes de empezar:** los números esperados suponen una base recién creada con los dos scripts y sin ventas. Hay que seguir el orden, porque cada parte usa lo que se cargó en la anterior.

## 1. Login

| Qué hacer | Qué tiene que pasar |
|---|---|
| Ingresar sin escribir nada | "Ingresá el usuario." No cuenta como intento |
| `admin` / `mala` | Intento 1 de 3 y se borra la clave |
| `exempleado` / `baja123` | Intento 2 de 3: la clave es correcta, pero el usuario está inactivo |
| Usuario `admin' --` | Tercer intento: avisa y cierra. La inyección SQL no entra |
| Abrir de nuevo, `admin` / `admin123` | Entra al menú |

## 2. Menú

| Qué hacer | Qué tiene que pasar |
|---|---|
| Mirar el resumen | 0 ventas, $ 0,00 y 6 productos con stock bajo |
| Clic en "6 productos" | Abre el reporte de stock bajo |
| **Archivo → Backup** | Genera `comercio_AAAAMMDD_HHMMSS.bak` |

## 3. Tablas auxiliares

| Qué hacer | Qué tiene que pasar |
|---|---|
| Colores: crear "Bordó" | Queda seleccionado en la lista |
| Colores: crear "Negro" | Avisa que ya existe |
| Métodos de pago: dar de baja Transferencia | Desaparece, y vuelve a verse con *Ver inactivos* |

## 4. Clientes

| Qué hacer | Qué tiene que pasar |
|---|---|
| Elegir CONSUMIDOR FINAL | *Eliminar* está deshabilitado |
| Modificar CONSUMIDOR FINAL | *Activo* está deshabilitado. Cancelar |
| Nuevo: LA PERCHA S.R.L., Responsable Inscripto, CUIT `123` | Pide 11 dígitos, o 7 u 8 para DNI |
| CUIT `30714523682`, email `ventas@laperchacom` | Avisa que el email no es válido |
| Email `ventas@lapercha.com` | Avisa que el CUIT ya existe |
| CUIT `30700000008` | Se guarda y queda seleccionado |
| Dar de baja a GOMEZ y reactivarla desde *Ver inactivos* | Desaparece y vuelve |

## 5. Productos

| Qué hacer | Qué tiene que pasar |
|---|---|
| Nuevo: "Campera inflable", Camperas, M, Bordó, costo 30.000, venta 25.000, stock 3, mínimo 2 | Margen −16,7 % en rojo, y pide confirmación al guardar. Responder **No** |
| Venta 60.000 y guardar | Margen 100 % y se guarda |
| *Nueva variante*: talle L, stock 1 | Copia los datos y se guarda |
| *Nueva variante*: talle L otra vez | Avisa que esa combinación ya existe. Cancelar |
| *Nueva variante*: talle S, stock 0 | Se guarda y se ve en rojo |
| Filtrar Camperas y abrir *Stock bajo* | 3 productos, todos camperas |
| Volver al menú | 8 productos con stock bajo |

## 6. Ventas

**Venta 1, comprobante A**

| Qué hacer | Qué tiene que pasar |
|---|---|
| F9, F2 y elegir LA PERCHA | Cambia a comprobante A |
| Abrir el combo de pago | No está Transferencia |
| F4, campera M, cantidad 2 | Renglón de $ 120.000,00 |
| F4, campera L, cantidad 2 | "Stock insuficiente". Con cantidad 1 se agrega |
| Mirar los totales | Neto $ 148.760,33, IVA $ 31.239,67, total $ 180.000,00 |
| Crédito, F12, confirmar e imprimir | Comprobante A Nº 00000001 |

**Venta 2, comprobante B**

| Qué hacer | Qué tiene que pasar |
|---|---|
| F2, *Nuevo cliente*: MARTINEZ, ANA, DNI `30123456` | Vuelve al buscador con el cliente elegido |
| Agregar dos veces la remera básica S negra | Un solo renglón con cantidad 2 |
| Agregar una gorra | Total $ 32.500,00, sin neto ni IVA a la vista |
| F12, confirmar y no imprimir | Venta Nº 00000002 |

En el menú quedan 2 ventas, $ 212.500,00 y 9 productos con stock bajo.

## 7. Consulta y anulación

| Qué hacer | Qué tiene que pasar |
|---|---|
| Poner *Desde* posterior a *Hasta* | Avisa en rojo y vacía la grilla |
| Anular la venta 2 con motivo `abc` | Pide al menos 5 caracteres |
| Anularla con un motivo válido | Queda tachada y el total baja a $ 180.000,00 |
| Revisar el stock | Remera S negra vuelve a 10 y gorra a 15 |
| Reimprimirla | El comprobante dice ANULADA en rojo |

## 8. Reportes

| Qué hacer | Qué tiene que pasar |
|---|---|
| Recorrer la lista del centro de reportes | Cada uno muestra solo sus parámetros |
| Ventas por período, de hoy a hoy | 1 venta de $ 180.000,00; la anulada no aparece |
| Exportar desde el visor | Genera PDF y Excel |

## 9. Usuarios y permisos

| Qué hacer | Qué tiene que pasar |
|---|---|
| Crear `cajera`, VENDEDOR, clave `abc` | Pide al menos 6 caracteres. Con `cajera1` se crea |
| Desactivar `admin` | No deja: es el usuario en uso |
| Resetear la clave de `cajera` a `reset1` | No pide la anterior |
| **Cambiar usuario** y entrar con `cajera1` | Rechaza la clave vieja. Con `reset1` entra |
| Mirar los menús | No están Backup, listas ni Usuarios |
| Modificar un cliente | *Activo* está deshabilitado. Cancelar |
| Abrir Productos | Solo consulta |
| Vender una gorra | Venta Nº 00000003 a nombre de la cajera |
| Abrir la consulta de ventas | No existe el botón *Anular* |

El resumen final es de 2 ventas y $ 188.500,00.
