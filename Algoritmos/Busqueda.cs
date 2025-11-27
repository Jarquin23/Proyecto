using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto.Algoritmos
{
    public class Busqueda
    {
        /// <summary>
        /// Implementa el algoritmo de Búsqueda por Saltos (Jump Search).
        /// Eficiencia: O(sqrt(n))
        /// </summary>
        /// <param name="arr">El array ordenado a buscar.</param>
        /// <param name="target">El valor a buscar.</param>
        /// <returns>El índice del elemento o -1 si no se encuentra.</returns>
        public static int JumpSearch(int[] arr, int target)
        {
            int n = arr.Length;
            // El tamaño de salto óptimo es la raíz cuadrada de n
            int blockSize = (int)Math.Floor(Math.Sqrt(n));

            int prev = 0;
            int actual = blockSize;
            
            // 1. Fase de salto: Encontrar el bloque donde puede estar el elemento(target)
            while (actual < n && arr[actual - 1] <= target)
            {
                prev = actual;
                actual += blockSize;
                if (actual > n)
                    actual = n; // Esto asegura que el límite superior no sobrepase el array
            }
            // 2. Búsquda Lineal: Retroceder y buscar linealmente en el bloque
            // El bloque a revisar es desde 'prev' hasta 'actual'
            for (int i = prev; i < actual; i++)
            {
                if (i < n && arr[i] == target)
                {
                    return i; // Elemento encontrado
                }
            }
            return -1; // Elemento no encontrado
        }

        /// <summary>
        /// Implementa el algoritmo de Búsqueda Interpolada (Interpolation Search).
        /// Eficiencia: O(log log n) en promedio, O(n) en peor caso.
        /// </summary>
        /// <param name="arr">El array ordenado a buscar.</param>
        /// <param name="target">El valor a buscar.</param>
        /// <returns>El índice del elemento o -1 si no se encuentra.</returns>
        public static int InterpolationSearch(int[] arr, int target)
        {
            int low = 0;
            int high = arr.Length - 1;
            while (low <=high && target >= arr[low] && target <= arr[high])
            {
                if (low == high)
                {
                    if (arr[low] == target)
                        return low;
                    return -1;
                }

                // Cálculo de la posición usando la fórmula de interpolación
                // Utilizamos (long) para evitar desbordamientos en la multiplicación
                long posLong = low + (((long)target - arr[low]) * (high - low) / (arr[high] - arr[low]));
                int pos = (int)posLong;

                // Validación de índice por seguridad
                if (pos >= arr.Length || pos < 0)
                    return -1; // Posición fuera de los límites del array
                if (arr[pos] == target)
                    return pos; // Elemento encontrado
                if (arr[pos] < target)
                    low = pos + 1; // Buscar en la parte derecha
                else
                    high = pos - 1; // Buscar en la parte izquierda
            }
            return -1; // Elemento no encontrado
        }
    }
}
