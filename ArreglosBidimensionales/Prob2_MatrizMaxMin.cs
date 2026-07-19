namespace ArreglosBidimensionales
{
    public class Prob2_MatrizMaxMin
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== Matriz: Maximo y Minimo ===\n");

            Console.Write("Ingrese el numero de filas: ");
            int filas = int.Parse(Console.ReadLine());

            Console.Write("Ingrese el numero de columnas: ");
            int columnas = int.Parse(Console.ReadLine());

            int[,] matriz = new int[filas, columnas];

            Console.WriteLine("\nIngrese los valores de la matriz:");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write($"  [{i},{j}]: ");
                    matriz[i, j] = int.Parse(Console.ReadLine());
                }
            }

            Console.WriteLine("\n--- Matriz ---");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                    Console.Write($"{matriz[i, j],5}");
                Console.WriteLine();
            }

            int max = matriz[0, 0], filaMax = 0, colMax = 0;
            int min = matriz[0, 0], filaMin = 0, colMin = 0;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (matriz[i, j] > max)
                    {
                        max = matriz[i, j];
                        filaMax = i;
                        colMax = j;
                    }

                    if (matriz[i, j] < min)
                    {
                        min = matriz[i, j];
                        filaMin = i;
                        colMin = j;
                    }
                }
            }

            Console.WriteLine($"\nValor maximo : {max}  (fila {filaMax}, columna {colMax})");
            Console.WriteLine($"Valor minimo : {min}  (fila {filaMin}, columna {colMin})");
        }
    }
}
