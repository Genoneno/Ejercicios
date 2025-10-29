using System;

// Programa para calcular el costo de los balones según la cantidad comprada.
// Reglas de precio:
// - Más de 15 unidades: $85 cada una
// - Más de 10 y hasta 15: $92 cada una
// - 10 o menos: $99 cada una

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Cálculo del costo de balones de fútbol");
Console.WriteLine("Ingrese la cantidad de balones a comprar:");

string? line = Console.ReadLine();
if (!int.TryParse(line, out int cantidad))
{
	Console.WriteLine("Entrada no válida. Por favor ingrese un número entero.");
	return;
}

if (cantidad < 0)
{
	Console.WriteLine("La cantidad no puede ser negativa.");
	return;
}

decimal precioUnitario;

if (cantidad > 15)
{
	precioUnitario = 85m;
}
else if (cantidad > 10)
{
	precioUnitario = 92m;
}
else
{
	precioUnitario = 99m;
}

decimal total = precioUnitario * cantidad;

if (cantidad == 0)
{
	Console.WriteLine("No se compraron balones. Costo total: $0.00");
}
else
{
	Console.WriteLine($"Precio unitario: ${precioUnitario:0.##}");
	Console.WriteLine($"Cantidad: {cantidad}");
	Console.WriteLine($"Costo total: ${total:0.##}");
}
