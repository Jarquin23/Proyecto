using Proyecto.Algoritmos;
using Proyecto.Utilidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto
{
    public partial class Form1 : Form
    {
        // Tamaños de muestra
        private readonly int[] N_VALUES = { 500000, 1000000, 5000000 };
        private const string COMPLEXITY_SELECTION = "O(n²)";
        private const string COMPLEXITY_MERGE = "O(n log n)";
        private const string COMPLEXITY_JUMP = "O(sqrt(n))";
        private const string COMPLEXITY_INTERPOLATION = "O(log log n)";
        public Form1()
        {
            InitializeComponent();
            ConfigurarDataGridView();
        }
        private void ConfigurarDataGridView()
        {
            dgvResultados.Columns.Clear();
            dgvResultados.Columns.Add("Algoritmo", "Algoritmo");
            dgvResultados.Columns.Add("TamañoN", "Tamaño (N)");
            dgvResultados.Columns.Add("TiempoMs", "Tiempo (ms)");
            dgvResultados.Columns.Add("Complejidad", "Complejidad (Big O)");
            dgvResultados.Columns.Add("Nota", "Nota"); // Ésta es una columna adicional para un Selection Sort omitido

            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnEjecutarAnalisis_Click(object sender, EventArgs e)
        {
            dgvResultados.Rows.Clear();
            MessageBox.Show("El análisis puede tardar bastante, por favor espere...", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            foreach (int N in N_VALUES)
            {
                int[] datosOriginales = Medicion.GenerarArray(N, "Aleatorio");

                // Pruebas de ordenamiento
                // 1. Selection Sort (limitado a 500K)
                if (N <= 500000)
                {
                    int[] datosSeleccion = (int[])datosOriginales.Clone();
                    long tiempoSeleccion = Medicion.MedirTiempoMS(() =>
                    {
                        Ordenamiento.SelectionSort(datosSeleccion);
                    });
                    RegistrarResultado("Selection Sort", N, -1, COMPLEXITY_SELECTION, "Prueba omitida (demasiado lento para N > 500K)");
                }
                // 2. Merge Sort
                int[] mergeDatos = (int[])datosOriginales.Clone();
                long tiempoMerge = Medicion.MedirTiempoMS(() =>
                {
                    Ordenamiento.MergeSort(mergeDatos, 0, mergeDatos.Length - 1);
                });
                RegistrarResultado("Merge Sort", N, tiempoMerge, COMPLEXITY_MERGE);

                // Pruebas de búsqueda
                int target = mergeDatos[N / 2];
                // 3. Búsqueda por saltos
                long tiempoJump = Medicion.MedirTiempoMS(() =>
                {
                    Busqueda.JumpSearch(mergeDatos, target);
                });
                RegistrarResultado("Búsqueda por Saltos", N, tiempoJump, COMPLEXITY_JUMP);

                // 4. Búsqueda por interpolación
                long interpTime = Medicion.MedirTiempoMS(() =>
                {
                    Busqueda.InterpolationSearch(mergeDatos, target);
                });
                RegistrarResultado("Búsqueda por Interpolación", N, interpTime, COMPLEXITY_INTERPOLATION);
            }
            MessageBox.Show("Análisis de datos completo", "Finalizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void RegistrarResultado(string algoritmo, int n, long tiempoMs, string complejidad, string nota = "")
        {
            string tiempoStr = (tiempoMs < 0) ? "N/A" : tiempoMs.ToString();
            dgvResultados.Rows.Add(algoritmo, n, tiempoStr, complejidad, nota);
        }
    }
}
