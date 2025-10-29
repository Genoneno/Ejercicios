// Solicitar el primer número
Console.WriteLine("Por favor, ingrese el primer número:");
int numero1 = Convert.ToInt32(Console.ReadLine());

// Solicitar el segundo número
Console.WriteLine("Por favor, ingrese el segundo número:");
int numero2 = Convert.ToInt32(Console.ReadLine());

// Comparar los números y mostrar el mayor
if (numero1 > numero2)
{
    Console.WriteLine($"El número mayor es: {numero1}");
}
else if (numero2 > numero1)
{
    Console.WriteLine($"El número mayor es: {numero2}");
}
else
{
    Console.WriteLine("Los números son iguales");
}

// Esperar a que el usuario presione una tecla para cerrar
Console.WriteLine("\nPresione cualquier tecla para salir...");
Console.ReadKey();
