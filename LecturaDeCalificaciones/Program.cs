using System.Globalization;

const int numAlumnos = 5;
const int numCalificaciones = 3;
double totalPromedios = 0.0;

Console.WriteLine("Lectura de calificaciones");
Console.WriteLine($"Se leerán {numAlumnos} alumnos, con {numCalificaciones} calificaciones cada uno.\n");

for (int alumno = 1; alumno <= numAlumnos; alumno++)
{
	Console.WriteLine($"Alumno {alumno}:");
	double suma = 0.0;

	for (int c = 1; c <= numCalificaciones; c++)
	{
		double nota = ReadDouble($"  Ingrese calificación {c} (0-100): ", 0, 100);
		suma += nota;
	}

	double promedio = suma / numCalificaciones;
	totalPromedios += promedio;
	Console.WriteLine($"  Promedio del alumno {alumno}: {promedio:F2}\n");
}

double promedioGeneral = totalPromedios / numAlumnos;
Console.WriteLine($"Promedio general de la clase: {promedioGeneral:F2}");
Console.WriteLine("\nPresione Enter para finalizar...");
Console.ReadLine();

static double ReadDouble(string prompt, double min, double max)
{
	while (true)
	{
		Console.Write(prompt);
		string? entrada = Console.ReadLine();
		if (string.IsNullOrWhiteSpace(entrada))
		{
			Console.WriteLine("    Entrada vacía. Intente de nuevo.");
			continue;
		}

		if (double.TryParse(entrada, NumberStyles.Number, CultureInfo.CurrentCulture, out double valor)
			|| double.TryParse(entrada, NumberStyles.Number, CultureInfo.InvariantCulture, out valor))
		{
			if (valor < min || valor > max)
			{
				Console.WriteLine($"    La calificación debe estar entre {min} y {max}. Intente de nuevo.");
				continue;
			}
			return valor;
		}

		Console.WriteLine("    Entrada inválida. Ingrese un número válido (ej. 85 o 85.5).");
	}
}
