namespace PromedioNotas
{
    class Program
    {
        static void Main(string[] args)
        {
            double notas = 0;

            Console.WriteLine("=== Promedio de notas ===");
            Console.Write("\nIngrese la cantidad de notas: ");
            int cantidad = int.Parse(Console.ReadLine() ?? "0");

            for (int i = 1; i <= cantidad; i++)
            {
                Console.Write($"Ingresa la nota {i}: ");
                double nota = double.Parse(Console.ReadLine() ?? "0");
                notas += nota;
            }

            double promedioNotas = notas / cantidad;
            Console.WriteLine($"El promedio de notas es: {promedioNotas:F2}");
        }
    }
}
