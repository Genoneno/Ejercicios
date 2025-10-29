Console.WriteLine("Programa de Tabla de Multiplicar");
Console.Write("Por favor, ingrese un número: ");

// Leer el número ingresado por el usuario
if (int.TryParse(Console.ReadLine(), out int numero))
{
    Console.WriteLine($"\nTabla de multiplicar del {numero}:");
    Console.WriteLine("------------------------");

    // Imprimir la tabla de multiplicar del 1 al 10
    for (int i = 1; i <= 10; i++)
    {
        Console.WriteLine($"{numero} x {i} = {numero * i}");
    }
}
else
{
    Console.WriteLine("Error: Por favor ingrese un número válido.");
}

// Esperar a que el usuario presione una tecla para cerrar
Console.WriteLine("\nPresione cualquier tecla para salir...");
Console.ReadKey();
