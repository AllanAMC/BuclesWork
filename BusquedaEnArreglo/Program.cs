namespace BusquedaEnArreglo
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] numeros = { 1, 3, 5, 7, 9, 21, 32, 73, 100 };
            bool busquedaNum = false;
            int indice = 0;
            int num = 0;

            while (!busquedaNum)
            {
                Console.Write("Ingrese el numero a buscar en el arreglo: ");
                num = int.Parse(Console.ReadLine() ?? "0");

                if (numeros.Contains(num))
                {
                    indice = numeros.IndexOf(num);
                    busquedaNum = true;
                    break;
                }
                else
                {
                    Console.WriteLine("Valor no encontrado, ingrese otro.\n");
                }
            }
            Console.WriteLine($"El valor {num} fue encontrado en el indice {indice}");
        }
    }
}
