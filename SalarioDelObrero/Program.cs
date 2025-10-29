using System;

class Program
{
    static void Main(string[] args)
    {
        const double regularRate = 50.0; // pago por hora hasta 40 horas
        const double overtimeRate = 70.0; // pago por hora extra
        const double regularHours = 40.0;

        Console.Write("Ingrese el número de horas trabajadas en la semana: ");
        string? input = Console.ReadLine();

        if (!double.TryParse(input, out double hours) || hours < 0)
        {
            Console.WriteLine("Entrada inválida. Por favor ingrese un número de horas no negativo.");
            return;
        }

        if (hours <= regularHours)
        {
            double salario = hours * regularRate;
            Console.WriteLine();
            Console.WriteLine($"Horas trabajadas: {hours:N2}");
            Console.WriteLine($"Tarifa por hora: ${regularRate:N2}");
            Console.WriteLine($"Salario semanal: ${salario:N2}");
        }
        else
        {
            double horasExtra = hours - regularHours;
            double pagoRegular = regularHours * regularRate;
            double pagoExtra = horasExtra * overtimeRate;
            double salarioTotal = pagoRegular + pagoExtra;

            Console.WriteLine();
            Console.WriteLine($"Horas trabajadas: {hours:N2}");
            Console.WriteLine($"Pago por primeras {regularHours} horas (@ ${regularRate:N2}): ${pagoRegular:N2}");
            Console.WriteLine($"Horas extra: {horasExtra:N2} (@ ${overtimeRate:N2}): ${pagoExtra:N2}");
            Console.WriteLine($"Salario semanal total: ${salarioTotal:N2}");
        }
    }
}
