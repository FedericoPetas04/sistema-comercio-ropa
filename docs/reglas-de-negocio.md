# Reglas de negocio

Los códigos `RN..` son los que aparecen en los comentarios del código.

## Acceso y permisos

- **RN01. Login.** Solo entran usuarios activos, con usuario y clave correctos.
- **RN02. Intentos.** Al tercer intento fallido, el programa se cierra.
- **RN03. Alta de usuarios.** Solo la hace un ADMIN. No hay registro libre.
- **RN04. Permisos por rol:**

| Función | ADMIN | VENDEDOR |
|---|:-:|:-:|
| Vender, consultar ventas y reimprimir | ✔ | ✔ |
| Anular ventas | ✔ | ✘ |
| Clientes: alta y modificación | ✔ | ✔ |
| Clientes: baja y reactivación | ✔ | ✘ |
| Productos | ✔ | Solo consulta |
| Categorías, talles, colores y métodos de pago | ✔ | ✘ |
| Reportes | ✔ | ✔ |
| Usuarios y backup | ✔ | ✘ |
| Cambiar la clave propia | ✔ | ✔ |

## Datos maestros

- **RN05. Baja lógica.** Clientes, productos, listas y usuarios se desactivan. No se borran y siguen en las ventas anteriores.
- **RN06. Consumidor final.** Es el cliente 1, el predeterminado al vender, y no se puede dar de baja, ni con *Eliminar* ni desde *Modificar*.
- **RN07. CUIT/DNI.** Es opcional, pero no se repite. CUIT de 11 dígitos, DNI de 7 u 8.
- **RN08. Producto.** Es la combinación de prenda, talle y color, y no se repite. El código de barras es opcional y único.
- **RN09. Precios.** El de venta es mayor que 0 y **ya incluye el IVA**. Si es menor que el costo, el programa avisa pero deja guardar.
- **RN10. Stock.** Nunca es negativo. Si llega al mínimo o menos, el producto se marca como *stock bajo*.

## Ventas

- **RN11. Requisitos.** Cliente activo, método de pago y al menos un producto con cantidad mayor que 0.
- **RN12. Producto repetido.** Se suma a la cantidad del renglón que ya existe.
- **RN13. Precio histórico.** Cada renglón guarda el precio del momento. Lo lee la base, no se confía en el que muestra la pantalla.
- **RN14. Todo o nada.** Cabecera, renglones, stock y totales se graban en una sola transacción. Si algo falla, no se graba nada y el carrito queda como estaba.
- **RN15. Numeración.** Si una transacción se cancela, puede quedar un salto en los números. No se reutilizan.
- **RN16. Venta cerrada.** No se modifica ni se borra. Para corregirla, se anula y se hace otra.
- **RN17. Anulación.** Solo un ADMIN, solo sobre ventas cerradas y con motivo obligatorio. Devuelve el stock de todos los renglones.

## IVA y comprobante

- **RN18. Letra.** Responsable Inscripto recibe **A**; el resto, **B**. Queda guardada en la venta.
- **RN19. Cálculo**, con alícuota del 21 % y precios con IVA incluido:
  - `total` = suma de cantidad × precio
  - `neto` = total ÷ 1,21, redondeado a 2 decimales
  - `iva` = total − neto
  - Ejemplo: $ 180.000,00 son $ 148.760,33 de neto y $ 31.239,67 de IVA.
- **RN20. Presentación.** El comprobante A muestra neto, IVA y total. El B, solo el total.
- **RN21. Leyenda.** Todos dicen "Documento no válido como factura": es un comprobante interno, no una factura electrónica.

La letra según el cliente es una simplificación. En la realidad también depende de la condición de quien vende.

## Otros

- **RN22. Backup.** Solo un ADMIN, desde el menú Archivo.
- **RN23. Fechas.** La de cada venta la pone el servidor, no la PC.
- **RN24. Carga de datos.** Los textos tienen el mismo largo máximo que en la base, los números se cargan con controles numéricos y las listas, con combos que no aceptan texto libre.
