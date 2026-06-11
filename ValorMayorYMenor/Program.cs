namespace ValorMayorYMenor
{
    class Program
    {
        static void Main(string[] args)
        {
            var numeros = new int[10];

            for (int i = 0; i < numeros.Length; i++)
            {
                Console.Write($"Ingrese numero {i + 1}: ");
                int valor = int.Parse(Console.ReadLine() ?? "0");
                numeros[i] = valor;
            }
            int max = numeros[0];
            int min = numeros[1];

            for (int i = 0; i < numeros.Length; i++)
            {
                if (numeros[i] > max)
                {
                    max = numeros[i];
                }
                else if (numeros[i] < min)
                {
                    min = numeros[i];
                }
            }
            Console.WriteLine($"\nEl numero mayor es: {max}");
            Console.WriteLine($"El numero menor es: {min}");
        }
    }
}

