// Programa para encontrar el máximo de cinco números
Console.WriteLine("Programa para encontrar el máximo de cinco números");
Console.WriteLine("-----------------------------------------------");

// Array para almacenar los cinco números
int[] numeros = new int[5];

// Solicitar los cinco números
for (int i = 0; i < 5; i++)
{
    Console.Write($"Ingrese el número {i + 1}: ");
    while (!int.TryParse(Console.ReadLine(), out numeros[i]))
    {
        Console.WriteLine("Por favor, ingrese un número válido.");
        Console.Write($"Ingrese el número {i + 1}: ");
    }
}

// Encontrar el máximo
int maximo = numeros[0];
for (int i = 1; i < numeros.Length; i++)
{
    if (numeros[i] > maximo)
    {
        maximo = numeros[i];
    }
}

// Mostrar el resultado
Console.WriteLine("\nLos números ingresados son:");
for (int i = 0; i < numeros.Length; i++)
{
    Console.WriteLine($"Número {i + 1}: {numeros[i]}");
}

Console.WriteLine($"\nEl número máximo es: {maximo}");
Console.WriteLine("\nPresione cualquier tecla para salir...");
Console.ReadKey();
for (int i = 1; i < numeros.Length; i++)
{
    if (numeros[i] > maximo)
    {
        maximo = numeros[i];
    }
}

// Mostrar el resultado
Console.WriteLine("\nLos números ingresados son:");
for (int i = 0; i < numeros.Length; i++)
{
    Console.WriteLine($"Número {i + 1}: {numeros[i]}");
}

Console.WriteLine($"\nEl número máximo es: {maximo}");
Console.WriteLine("\nPresione cualquier tecla para salir...");
Console.ReadKey();