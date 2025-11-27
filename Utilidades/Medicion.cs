using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto.Utilidades
{
    public class Medicion
    {
        //Rango de valores para la distribución de datos
        private const int Max_Value = 50000000;
        /// <summary>
        /// Generar un array de tamaño n con valores aleatorios
        /// </summary>
        /// <param name="n"></param>
        /// <param name="escenario"></param>
        /// <returns></returns>
        public static int[] GenerarArray(int n, string escenario)
        {
            int[] arr = new int[n];
            Random rnd = new Random();
            for (int i = 0; i < n; i++)
            {
                arr[i] = rnd.Next(1, Max_Value);
            }

            // Para los algoritmos de búsqueda se requiere una lista ordenada
            if (escenario == "Ordenado")
            {
                Array.Sort(arr);
            }
            return arr;
        }
        /// <summary>
        /// Medir el tiempo de ejecución en milisegundos
        /// </summary>
        /// <param name="action"></param>
        /// <returns></returns>
        public static long MedirTiempoMS(Action action)
        {
            Stopwatch sw = new Stopwatch();
            //Limpieza previa a la medición para reducir interferencias
            GC.Collect();
            GC.WaitForPendingFinalizers();

            sw.Start();
            action();
            sw.Stop();
            return sw.ElapsedMilliseconds;
        }
    }
}
