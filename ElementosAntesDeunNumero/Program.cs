Console.WriteLine("Por favor, introduce un número:");
if (int.TryParse(Console.ReadLine(), out int numero))
{
    Console.WriteLine($"\nLos números antes de {numero} son:");
    for (int i = 1; i < numero; i++)
    {
        Console.Write($"{i} ");
    }
    Console.WriteLine();
}
else
{
    Console.WriteLine("Error: Debes introducir un número válido.");
}
