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
int contProductos = 0;
int opcion = 0;
while (opcion != 6)
{
    Console.WriteLine("======= MENU ======");
    Console.WriteLine("1. Registrar productos");
    Console.WriteLine("2. Mostrar productos");
    Console.WriteLine("3. Calcular total vendido");
    Console.WriteLine("4. Mostrar el producto más vendido");
    Console.WriteLine("5. Mostrar el promedio de ventas");
    Console.WriteLine("6. Salir");
    Console.Write("Seleccione una opción: ");

    opcion = int.Parse(Console.ReadLine()!);

    switch (opcion)
    {
        case 1:
            if (contProductos < 10)
            {
                
                Console.Write("Ingrese el nombre del producto: ");
                productos[contProductos] = Console.ReadLine()!;

                Console.Write("Ingrese la cantidad vendida: ");
                cantidades[contProductos] = int.Parse(Console.ReadLine()!);

                Console.Write("Ingrese el precio de venta: ");
                ventas[contProductos] = double.Parse(Console.ReadLine()!);

                contProductos++;
            }
            else
            {
                Console.WriteLine("No se pueden registrar más productos.");
            }
            break;
        case 2:
            Console.WriteLine("Productos registrados:");
            for (int i = 0; i < contProductos; i++)
            {
                Console.WriteLine($"{i + 1}. {productos[i]} - Cantidad: {cantidades[i]} - Precio: {ventas[i]}");
            }
            break;
        case 3:
            //lo realiza estudiante 3
        case 4:
           // lo realiza estudiante 3
        case 5:
            //lo realiza estudiante 3
            break;
        case 6:
            Console.WriteLine("Saliendo del programa...");
            break;
        default:
            Console.WriteLine("Opción no válida. Intente nuevamente.");
            break;
    }
}
/*Integrante 3 — Procesamiento
Realizar cálculos y estadísticas.*/



/*Integrante 4 — Salida y pruebas
Mostrar reportes.
Probar el sistema y corregir errores.*/