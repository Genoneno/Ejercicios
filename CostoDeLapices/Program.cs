class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Calculadora de Costo de Lápices");
        Console.WriteLine("-------------------------------");
        Console.Write("Ingrese la cantidad de lápices a comprar: ");
        
        if (int.TryParse(Console.ReadLine(), out int cantidad))
        {
            double costoUnitario;
            
            if (cantidad >= 100)
            {
                costoUnitario = 0.80; // 80 centavos para 100 o más
            }
            else if (cantidad > 50)
            {
                costoUnitario = 1.20; // $1.20 para 51-99
            }
            else if (cantidad >= 30)
            {
                costoUnitario = 1.50; // $1.50 para 30-50
            }
            else
            {
                costoUnitario = 2.10; // $2.10 para menos de 30
            }
            
            double costoTotal = cantidad * costoUnitario;
            
            Console.WriteLine("\nResumen de la compra:");
            Console.WriteLine($"Cantidad de lápices: {cantidad}");
            Console.WriteLine($"Costo unitario: ${costoUnitario:F2}");
            Console.WriteLine($"Costo total: ${costoTotal:F2}");
        }
        else
        {
            Console.WriteLine("\nError: Por favor ingrese un número válido.");
        }
        
        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }
}
