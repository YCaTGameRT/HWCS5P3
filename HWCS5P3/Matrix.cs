using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS5P3
{
    class Matrix
    {
        private double[,] _matrix;
        private int _rows, _cols;

        public Matrix(double[,] matrix, int rows, int cols) {
            _matrix = matrix;
            _rows = rows;
            _cols = cols;
        }

        public double this[int i, int j] {
            get { return _matrix[i, j]; }
            set { _matrix[i, j] = value; }
        }

        public static Matrix operator +(Matrix a, Matrix b) {
            double[,] res = new double[a._rows, a._cols];
            for (int i = 0; i < a._rows; i++) {
                for (int j = 0; j < a._cols; j++) {
                    res[i, j] = a[i, j] + b[i, j];
                }
            }
            return new Matrix(res, a._rows, a._cols);
        }

        public static Matrix operator +(Matrix a, double b) {
            double[,] res = new double[a._rows, a._cols];
            for (int i = 0; i < a._rows; i++) {
                for (int j = 0; j < a._cols; j++) {
                    res[i, j] = a[i, j] + b;
                }
            }
            return new Matrix(res, a._rows, a._cols);
        }


        public static Matrix operator -(Matrix a, Matrix b) {
            double[,] res = new double[a._rows, a._cols];
            for (int i = 0; i < a._rows; i++) {
                for (int j = 0; j < a._cols; j++) {
                    res[i, j] = a[i, j] - b[i, j];
                }
            }
            return new Matrix(res, a._rows, a._cols);
        }

        public static Matrix operator -(Matrix a, double b) {
            double[,] res = new double[a._rows, a._cols];
            for (int i = 0; i < a._rows; i++) {
                for (int j = 0; j < a._cols; j++) {
                    res[i, j] = a[i, j] - b;
                }
            }
            return new Matrix(res, a._rows, a._cols);
        }

        public static Matrix operator *(Matrix a, double b) {
            double[,] res = new double[a._rows, a._cols];
            for (int i = 0; i < a._rows; i++) {
                for (int j = 0; j < a._cols; j++) {
                    res[i, j] = a[i, j] * b;
                }
            }
            return new Matrix(res, a._rows, a._cols);
        }

        public static Matrix operator *(Matrix a, Matrix b) {
            double[,] res = new double[a._rows, b._cols];
            for (int i = 0; i < a._rows; i++) {
                for (int j = 0; j < b._cols; j++) {
                    for (int k = 0; k < a._cols; k++) {
                        res[i, j] += a[i, k] * b[k, j];
                    }
                }
            }
            return new Matrix(res, a._rows, b._cols);
        }

        private double GetSum() {
            double sum = 0;
            foreach (double item in _matrix) {
                sum += item;
            }
            return sum;
        }

        public static bool operator >(Matrix a, Matrix b) {
            return a.GetSum() > b.GetSum();
        }

        public static bool operator <(Matrix a, Matrix b) {
            return a.GetSum() < b.GetSum();
        }
    }
}
}