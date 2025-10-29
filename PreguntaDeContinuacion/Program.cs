string respuesta;
do
{
    Console.Write("¿Desea continuar S/N? ");
    respuesta = Console.ReadLine()?.ToUpper() ?? "N";
} while (respuesta != "N");

Console.WriteLine("Programa finalizado.");
