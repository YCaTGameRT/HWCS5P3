using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS5P3 {
    class Program {
        static void Main(string[] args) {
            Console.Write("Введите кол-во строк и столбцов через пробел\n>>: ");
            string[] size = Console.ReadLine().Split();
            int cols = int.Parse(size[0]);
            int rows = int.Parse(size[1]);
            double[,] matrix = new double[cols, rows];

            for (int i = 0; i < cols; i++) {
                Console.Write($"Введите элементы {i + 1} строки через пробел\n>>: ");
                string[] row = Console.ReadLine().Split();
                for (int j = 0; j < rows; j++) {
                    matrix[i, j] = double.Parse(row[j]);
                }
            }

            Matrix mat = new Matrix(matrix, rows, cols);
        }
    }
}
