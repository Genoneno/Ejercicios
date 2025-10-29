using System;

// Calcula la suma de los cuadrados de los 100 primeros números enteros
long suma = 0;
for (int i = 1; i <= 100; i++)
{
	suma += (long)i * i;
}

Console.WriteLine("La suma de los cuadrados de los 100 primeros números enteros es: " + suma);

// Fin del programa
