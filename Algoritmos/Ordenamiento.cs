using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto.Algoritmos
{
    public class Ordenamiento
    {
        // Algoritmo de Ordenamiento por Selección (Selection Sort)
        // Eficiencia: O(n^2)
        public static void SelectionSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int min_index = i;
                for (int j = i + 1; j < n; j++)
                    if (arr[j] < arr[min_index])
                        min_index = j;
                int temp = arr[min_index];
                arr[min_index] = arr[i];
                arr[i] = temp;
            }
        }
        // Algoritmo de ordenamiento por mezcla (Merge Sort)
        // Eficiencia: O(n log n)
        public static void MergeSort(int[] arr, int left, int right)
        {
            if ( left < right)
            {
                int mid = (left + right) / 2;
                MergeSort(arr, left, mid);
                MergeSort(arr, mid + 1, right);
                Merge(arr, left, mid, right);
            }
        }
        public static void Merge(int[] arr, int left, int mid, int right)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;
            int[] L = new int[n1];
            int[] R = new int[n2];
            int i, j, k;
            for (i = 0; i < n1; i++)
                L[i] = arr[left + i];
            for (j = 0; j < n2; j++)
                R[j] = arr[mid + 1 + j];
            i = 0; j = 0; k = left;
            while (i < n1 && j < n2)
            {
                if (L[i] <= R[j])
                    arr[k] = L[i++];
                else
                    arr[k] = R[j]; j++;
                k++;
            }
            while (i < n1)
                arr[k] = L[i]; k++; i++;
            while (j < n2)
                arr[k] = R[j]; k++; j++;
        }
        
    }
}
