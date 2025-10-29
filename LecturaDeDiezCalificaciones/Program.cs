var calificaciones = new List<double>();
int contador = 0;

Console.WriteLine("Ingrese 10 calificaciones (rango válido: 6-10)");

while (contador < 10)
{
    Console.Write($"Ingrese la calificación {contador + 1}: ");
    if (double.TryParse(Console.ReadLine(), out double calificacion))
    {
        if (calificacion >= 6 && calificacion <= 10)
        {
            calificaciones.Add(calificacion);
            contador++;
        }
        else
        {
            Console.WriteLine("Error: La calificación debe estar entre 6 y 10.");
        }
    }
    else
    {
        Console.WriteLine("Error: Por favor ingrese un número válido.");
    }
}

Console.WriteLine("\nLas calificaciones ingresadas son:");
for (int i = 0; i < calificaciones.Count; i++)
{
    Console.WriteLine($"Calificación {i + 1}: {calificaciones[i]}");
}

double promedio = calificaciones.Average();
Console.WriteLine($"\nEl promedio de las calificaciones es: {promedio:F2}");
