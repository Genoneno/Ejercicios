using System;

// Programa simple que solicita una calificación entre 0 y 10.
// Si la entrada no está en el intervalo válido, vuelve a pedirla.

double calificacion;
while (true)
{
	Console.Write("Ingrese una calificación (0-10): ");
	var entrada = Console.ReadLine();
	if (string.IsNullOrWhiteSpace(entrada))
	{
		Console.WriteLine("Entrada vacía. Intente de nuevo.");
		continue;
	}

	// Intentar parsear como número (acepta el formato según la cultura del sistema)
	if (!double.TryParse(entrada, out calificacion))
	{
		Console.WriteLine("Entrada no válida. Debe introducir un número.");
		continue;
	}

	if (calificacion < 0 || calificacion > 10)
	{
		Console.WriteLine("La calificación debe estar entre 0 y 10. Intente de nuevo.");
		continue;
	}

	// Si llegamos aquí, la calificación es válida
	break;
}

Console.WriteLine($"Calificación aceptada: {calificacion}");
