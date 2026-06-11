namespace SumaDePrimeros100NumerosNaturales
{
    class Program
    {
        static void Main(string[] args)
        {
            int suma = 0;
            int contador = 1;

            while (contador <= 100)
            {
                suma += contador;
                contador++;
            }
            Console.WriteLine($"La suma de los primeros 100 numeros naturales es: {suma}");
        }
    }
}