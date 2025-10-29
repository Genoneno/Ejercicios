Console.WriteLine("Calculadora de Costo de Bates de Béisbol");
Console.WriteLine("----------------------------------------");
Console.Write("Ingrese la cantidad de bates a comprar: ");

if (int.TryParse(Console.ReadLine(), out int cantidad))
{
    double costoTotal;
    if (cantidad <= 10)
    {
        costoTotal = cantidad * 250;
        Console.WriteLine("\nResumen de la compra:");
        Console.WriteLine($"Cantidad de bates: {cantidad}");
        Console.WriteLine($"Precio unitario: $250.00");
        Console.WriteLine($"Costo total: ${costoTotal:F2}");
    }
    else
    {
        double costoPrimerosDiez = 10 * 250;
        double costoRestantes = (cantidad - 10) * 230;
        costoTotal = costoPrimerosDiez + costoRestantes;
        
        Console.WriteLine("\nResumen de la compra:");
        Console.WriteLine($"Cantidad de bates: {cantidad}");
        Console.WriteLine($"Primeros 10 bates: $250.00 c/u = ${costoPrimerosDiez:F2}");
        Console.WriteLine($"Restantes {cantidad - 10} bates: $230.00 c/u = ${costoRestantes:F2}");
        Console.WriteLine($"Costo total: ${costoTotal:F2}");
    }
}
else
{
    Console.WriteLine("Error: Por favor ingrese un número válido.");
}
