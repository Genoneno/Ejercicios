// Programa para imprimir números del 1 al 30 con salto de línea cada 7 números
for (int i = 1; i <= 30; i++)
{
    Console.Write($"{i} ");
    
    // Si el número es divisible entre 7 o es el último número, hacemos un salto de línea
    if (i % 7 == 0 || i == 30)
    {
        Console.WriteLine();
    }
}
