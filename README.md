# Sistema de Reservas - Hotel Brisas del Este

**Nombre**: Samuel Augusto Diaz Cuevas
**Matrícula**: 2025-3588

## Descripción
El programa sirve para llevar el control de las reservas del hotel Brisas del Este, asegurándose primero de que no pongas datos malos (por ejemplo, letras donde van números o habitaciones fuera del 101 al 120) y avisándote con ventanitas si te equivocas en algo. Si alguien se queda más de 15 noches te pide permiso de gerencia, y antes de guardar siempre te pregunta si estás seguro. Luego saca la cuenta según el tipo de cuarto y las noches, le hace un 10% de descuento si son 5 noches o más, le suma el 18% de ITBIS y va guardando cuántas reservas llevas y cuánto dinero has sumado. Al terminar bloquea el botón de registrar para que no la metas dos veces; cuando le das a *Nueva reserva* limpia todo sin borrar tus totales acumulados, y *Salir* te pregunta si de verdad quieres cerrar.


## Datos de entrada
- Nombre del huésped 
- Teléfono de 10 dígitos 
- Número de habitación entre 101 y 120 
- Tipo de habitación: Sencilla, Doble o Suite 
- Cantidad de noches entre 1 y 30 

## Proceso
- Validación de campos con ErrorProvider y alertas con MessageBox Error, Warning para >15 noches, Question para confirmar/salir e Information al registrar.
- Cálculo del importe: tarifa * noches (con 10% de descuento a partir de 5 noches).
- Cálculo de ITBIS: 18% del importe.
- Cálculo del total: importe + ITBIS.
- Acumulación de la cantidad de reservas e ingresos totales en sesión.

## Salida
- Importe, ITBIS y Total de la reserva actual.
- Contador total de reservas y acumulador de ingresos.

## Capturas de pantalla
<img width="1600" height="845" alt="aeca4b65-c756-4772-8cb7-a699ede47255" src="https://github.com/user-attachments/assets/b9f22f4a-efd0-4ae0-9bf2-0f23772f4bd0" />

<img width="1600" height="825" alt="f14d2bd3-b2c4-4dfd-813d-77ebbe32637d" src="https://github.com/user-attachments/assets/696b6ae9-2c26-40b6-94d3-bbc5323c59b4" />


<img width="1600" height="816" alt="3d75be91-1c76-40da-be56-8a11c96a6f8a" src="https://github.com/user-attachments/assets/d57e15ce-1dac-4e36-88b8-32121f2a8a89" />
