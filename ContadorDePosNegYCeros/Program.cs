namespace ContadorDePosNegYCeros
{
    class Program
    {
        static void Main(string[] args)
        {
            var numeros = new int[10];
            int contador = 0;
            int contPos = 0;
            int contNeg = 0;
            int ceros = 0;

            do
            {
                Console.Write($"Ingrese el numero {contador + 1}: ");
                int valor = int.Parse(Console.ReadLine() ?? "0");
                numeros[contador] = valor; contador++;

                if (valor > 0)
                {
                    contPos++;
                }
                else if (valor < 0)
                {
                    contNeg++;
                }
                else
                {
                    ceros++;
                }
            } while (contador < numeros.Length);

            Console.WriteLine($"\nCantidad de numeros positivos: {contPos}");
            Console.WriteLine($"Cantidad de numeros negativos: {contNeg}");
            Console.WriteLine($"Cantidad de ceros: {ceros}");
        }
    }
}