// Programa para encontrar el menor de dos números
Console.WriteLine("Por favor, ingrese el primer número entero:");
int numero1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Por favor, ingrese el segundo número entero:");
int numero2 = Convert.ToInt32(Console.ReadLine());

if (numero1 < numero2)
{
    Console.WriteLine($"El número menor es: {numero1}");
}
else if (numero2 < numero1)
{
    Console.WriteLine($"El número menor es: {numero2}");
}
else
{
    Console.WriteLine("Los números son iguales");
}

Console.WriteLine("Presione cualquier tecla para salir...");
Console.ReadKey();
