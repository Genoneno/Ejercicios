using System;

// Programa para calcular el salario neto de un obrero por quincena
// Valores por defecto según enunciado: 8 horas diarias, 15 días (quincena), 50 pesos/hora

Console.WriteLine("Calculadora de Salario Neto por Quincena\n");

static decimal ReadDecimal(string prompt, decimal defaultValue)
{
	Console.Write($"{prompt} (por defecto {defaultValue}): ");
	var input = Console.ReadLine();
	if (string.IsNullOrWhiteSpace(input)) return defaultValue;
	if (decimal.TryParse(input, out var v)) return v;
	Console.WriteLine("Entrada no válida. Se usará el valor por defecto.");
	return defaultValue;
}

// Leer datos (con valores por defecto). También se aceptan argumentos de línea de comandos:
// args[0] = horas por día, args[1] = días, args[2] = pago por hora
decimal hoursPerDay, days, ratePerHour;
if (args.Length >= 3 &&
	decimal.TryParse(args[0], out var a0) &&
	decimal.TryParse(args[1], out var a1) &&
	decimal.TryParse(args[2], out var a2))
{
	hoursPerDay = a0;
	days = a1;
	ratePerHour = a2;
	Console.WriteLine($"Usando argumentos: horas/día={hoursPerDay}, días={days}, pago/hora={ratePerHour}");
}
else
{
	// pedir al usuario (interactivo)
	hoursPerDay = ReadDecimal("Horas por día", 8m);
	days = ReadDecimal("Días en la quincena", 15m);
	ratePerHour = ReadDecimal("Pago por hora (pesos)", 50m);
}

// Porcentajes
const decimal compensationPct = 0.02m; // 2% compensación
const decimal imssPct = 0.015m; // 1.5% IMSS
const decimal isptPct = 0.012m; // 1.2% ISPT

// Cálculos
var totalHours = hoursPerDay * days;
var gross = totalHours * ratePerHour;
var compensation = gross * compensationPct;
var imss = gross * imssPct;
var ispt = gross * isptPct;
var deductions = imss + ispt;
var net = gross + compensation - deductions;

// Salida
Console.WriteLine();
Console.WriteLine("--- Desglose del salario ---");
Console.WriteLine($"Horas totales: {totalHours:0.##}");
Console.WriteLine($"Pago por hora: {ratePerHour:C}");
Console.WriteLine($"Sueldo bruto: {gross:C}");
Console.WriteLine($"Compensación (2%): {compensation:C}");
Console.WriteLine($"Descuento IMSS (1.5%): {imss:C}");
Console.WriteLine($"Descuento ISPT (1.2%): {ispt:C}");
Console.WriteLine($"Deducciones totales: {deductions:C}");
Console.WriteLine($"Salario neto a recibir: {net:C}");

Console.WriteLine();
Console.WriteLine("Presione ENTER para salir...");
Console.ReadLine();
