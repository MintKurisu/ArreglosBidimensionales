namespace ArreglosBidimensionales
{
    class Program
    {
        static void Main(string[] args)
        {
            Prob1_PromedioEstudiantes.Ejecutar();

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();

            Console.WriteLine();
            Prob2_MatrizMaxMin.Ejecutar();

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
