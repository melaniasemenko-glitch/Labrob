using System;
using System.Text;

namespace LB4_3
{
    internal class Program
    {
        static bool MagicSquare(int[,] matrix)
        {
            int n = matrix.GetLength(0);

            if (n != matrix.GetLength(1))
                return false;

            int magicSum = 0;

            for (int j = 0; j < n; j++)
            {
                magicSum += matrix[0, j];
            }

            for (int i = 0; i < n; i++)
            {
                int rowSum = 0;

                for (int j = 0; j < n; j++)
                {
                    rowSum += matrix[i, j];
                }

                if (rowSum != magicSum)
                    return false;
            }

            for (int j = 0; j < n; j++)
            {
                int colSum = 0;

                for (int i = 0; i < n; i++)
                {
                    colSum += matrix[i, j];
                }

                if (colSum != magicSum)
                    return false;
            }

            int dia1 = 0;
            for (int i = 0; i < n; i++)
            {
                dia1 += matrix[i, i];
            }

            if (dia1 != magicSum)
                return false;

            int dia2 = 0;
            for (int i = 0; i < n; i++)
            {
                dia2 += matrix[i, n - i - 1];
            }

            if (dia2 != magicSum)
                return false;

            return true;
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            int[,] matrix =
        {
            { 2, 7, 6 },
            { 9, 5, 1 },
            { 4, 3, 8 }
        };

            if (MagicSquare(matrix))
                Console.WriteLine("Масив є магічним квадратом.");
            else
                Console.WriteLine("Масив не є магічним квадратом.");


        }   
    }
}
