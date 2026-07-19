namespace ArreglosBidimensionales
{
    public class Prob1_PromedioEstudiantes
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== Promedio de Estudiantes ===\n");

            int numEstudiantes = 4;
            int numAsignaturas = 3;
            double[,] calificaciones = new double[numEstudiantes, numAsignaturas];

            string[] nombreAsignaturas = { "Asignatura 1", "Asignatura 2", "Asignatura 3" };

            for (int i = 0; i < numEstudiantes; i++)
            {
                Console.WriteLine($"Estudiante {i + 1}:");
                for (int j = 0; j < numAsignaturas; j++)
                {
                    Console.Write($"  {nombreAsignaturas[j]}: ");
                    calificaciones[i, j] = double.Parse(Console.ReadLine());
                }
            }

            Console.WriteLine("\n--- Promedio por Estudiante ---");
            for (int i = 0; i < numEstudiantes; i++)
            {
                double suma = 0;
                for (int j = 0; j < numAsignaturas; j++)
                    suma += calificaciones[i, j];

                double promedio = suma / numAsignaturas;
                Console.WriteLine($"Estudiante {i + 1}: {promedio:F2}");
            }

            Console.WriteLine("\n--- Promedio por Asignatura ---");
            for (int j = 0; j < numAsignaturas; j++)
            {
                double suma = 0;
                for (int i = 0; i < numEstudiantes; i++)
                    suma += calificaciones[i, j];

                double promedio = suma / numEstudiantes;
                Console.WriteLine($"{nombreAsignaturas[j]}: {promedio:F2}");
            }
        }
    }
}
