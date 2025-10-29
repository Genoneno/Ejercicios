class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Números pares entre 2 y 15:");
        
        for (int i = 2; i <= 15; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}
