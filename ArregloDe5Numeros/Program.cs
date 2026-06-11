namespace ArregloDe5Numeros
{
    class Program
    {
        static void Main(string[] args)
        {
            var numeros = new int[5];

            for (int i = 0; i < numeros.Length; i++)
            {
                Console.Write($"Ingresa el valor {i+1}: ");
                int valor = int.Parse(Console.ReadLine() ?? "0");
                numeros[i] = valor;
            }

            Console.WriteLine("\nValores del arreglo:\n");
            foreach (int numero in numeros)
            {
                Console.WriteLine(numero);
            }
        }
    }
}