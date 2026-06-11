namespace TablaDeMultiplicar
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== -Tabla de multiplicar- ====\n");
            Console.Write("Ingrese el numero base: ");
            int valorBase = int.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine($"\n===== Tabla de multiplicar del {valorBase} =====\n");

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{valorBase} x {i} = {valorBase * i}");
            }
    }
}
}