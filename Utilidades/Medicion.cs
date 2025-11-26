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
        private const int Max_Value = 50000000;
        public static int[] GenerarArray(int n, string escenario)
        {
            int[] arr = new int[n];
            Random rnd = new Random();
            for (int i = 0; i < n; i++)
            {
                arr[i] = rnd.Next(1, Max_Value);
            }
            if (escenario == "Ordenado")
            {
                Array.Sort(arr);
            }
            return arr;
        }
        public static long MedirTiempoMS(Action action)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            action();
            sw.Stop();
            return sw.ElapsedMilliseconds;
        }
    }
}
