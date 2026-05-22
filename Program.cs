/*Ejercicio: Sistema de Registro de Ventas usando Arreglos

Contexto

Una tienda de tecnología desea registrar las ventas realizadas durante una semana.
El sistema será desarrollado en equipos de 4 estudiantes utilizando arreglos en C#.

Objetivo del ejercicio

Desarrollar un programa que permita almacenar y procesar información de ventas utilizando arreglos unidimensionales y bidimensionales.*/


/*Integrante 1 — Diseño de datos
Crear los arreglos.
Definir variables y arreglos.*/
string[] productos = new string[10];
double[] ventas = new double[10];
int[] cantidades = new int[10];

/*Integrante 2 — Entrada de datos
Programar el ingreso de información.
Validar datos.*/


/*Integrante 3 — Procesamiento
Realizar cálculos y estadísticas.*/
double totalVentas = 0;
for (int i = 0; i< productos.Length; i++)
{
    totalVentas += ventas [i] * cantidades[i];
}

Console.WriteLine ("total vendido:$" + totalVentas);

// buscar productos mas vendidos 
int mayorCantidad = cantidades [0];
string productoMasVendido = productos [0];

for (int i = 1; i < productos.Length; i++)
{
    if (cantidades [i] > mayorCantidad )
    {
        mayorCantidad = cantidades [i];
        productoMasVendido = productos [i];
    }
}
 Console.WriteLine ("Producto más vendido: " + productoMasVendido );
Console.WriteLine ("cantidad vendida: " + mayorCantidad);

// calcular el promedio de ventas por producto
double promedioVentas = totalVentas / productos.Length;

Console.WriteLine ("Promedio de ventas por producto: $" + promedioVentas);




/*Integrante 4 — Salida y pruebas
Mostrar reportes.
Probar el sistema y corregir errores.*/