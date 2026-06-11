namespace ContarRepeticionNumeros
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingresa la cantidad de numeros: ");
            int cantidad = int.Parse(Console.ReadLine() ?? "0");
            var numeros = new int[cantidad];


            for (int i = 0; i < numeros.Length; i++)
            {
                Console.Write($"Ingresa el numero {i+1}: ");
                int valor = int.Parse(Console.ReadLine() ?? "0");
                numeros[i] = valor;
            }

            var numerosRepetidos = new Dictionary<int, int>();
           
            for (int i = 0; i < numeros.Length; i++)
            {
                if (!numerosRepetidos.ContainsKey(numeros[i]))
                {
                    numerosRepetidos.Add(numeros[i], 1);
                } else { numerosRepetidos[numeros[i]]++; }
            }


            Console.WriteLine("\n=== -- Repeticiones -- ===\n");
            foreach (var par in numerosRepetidos)
            {
                Console.WriteLine($"El numero {par.Key} se repite {par.Value} veces");
            }

        }
    }
}
