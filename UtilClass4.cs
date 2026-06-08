using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lb4
{
    public static class UtilClass4
    {
        public static void Task1()
        {
            Console.WriteLine("Завдання 1");
            Console.Write("Введіть розмірність матриці n: ");
            int n = int.Parse(Console.ReadLine());

            double[][] A = new double[n][];
            double[][] B = new double[n][];
            double[] Z = new double[n];

            for (int i = 0; i < n; i++)
            {
                A[i] = new double[n];
                B[i] = new double[n];
            }

            Console.WriteLine("Виберіть спосіб введення:");
            Console.WriteLine("1 - З клавіатури");
            Console.WriteLine("2 - З файлу");
            Console.WriteLine("3 - Випадкова генерація");

            Console.Write("Ваш вибір: ");
            int choice = int.Parse(Console.ReadLine());

            Random rnd = new Random();


            if (choice == 1)
            {
                Console.WriteLine("Введіть елементи матриці A:");

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        Console.Write($"A[{i}][{j}] = ");
                        A[i][j] = double.Parse(Console.ReadLine());
                    }
                }

                Console.WriteLine("Введіть елементи вектора Z:");

                for (int i = 0; i < n; i++)
                {
                    Console.Write($"Z[{i}] = ");
                    Z[i] = double.Parse(Console.ReadLine());
                }
            }


            else if (choice == 2)
            {
                string path = "Matrix.txt";



                using (StreamReader reader = new StreamReader(path))
                {
                    for (int i = 0; i < n; i++)
                    {
                        string line = reader.ReadLine();
                        string[] numbers = line.Split(' ');

                        for (int j = 0; j < n; j++)
                        {
                            A[i][j] = double.Parse(numbers[j]);
                        }
                    }

                    string vecLine = reader.ReadLine();
                    string[] vecNumbers = vecLine.Split(' ');

                    for (int i = 0; i < n; i++)
                    {
                        Z[i] = double.Parse(vecNumbers[i]);
                    }
                }
            }


            else if (choice == 3)
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        A[i][j] = rnd.Next(-10, 11);
                    }
                }

                for (int i = 0; i < n; i++)
                {
                    Z[i] = rnd.Next(-10, 11);
                }
            }

            else
            {
                Console.WriteLine("Помилка!");
                return;
            }


            Console.WriteLine("Матриця A:");

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{A[i][j]}");
                }

                Console.WriteLine();
            }


            Console.WriteLine("Вектор Z:");

            for (int i = 0; i < n; i++)
            {
                Console.Write($"{Z[i]}");
            }

            Console.WriteLine();


            double g = Z[0];

            for (int i = 1; i < n; i++)
            {
                if (Z[i] > g)
                {
                    g = Z[i];
                }
            }

            Console.WriteLine($"Найбільший елемент вектора g = {g}");


            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    B[i][j] = A[i][j] * g;
                }
            }

            Console.WriteLine("Матриця B = g * A:");

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{B[i][j]}");
                }

                Console.WriteLine();
            }


            for (int j = 0; j < n; j++)
            {
                double max = B[0][j];

                for (int i = 1; i < n; i++)
                {
                    if (B[i][j] > max)
                    {
                        Console.Write($"{B[i][j],8:F2}");
                    }
                    {
                        max = B[i][j];
                    }
                }

                B[j][j] = max;
            }

            Console.WriteLine("Матриця B після заміни діагональних елементів:");

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)


                    Console.WriteLine();
            }
        }

        public static void Task2()
        {
            Console.WriteLine("Завдання 2");
            int[][] arr =
       {
            new int[] { 3, 5, 1 },
            new int[] { 6, 7, 2 },
            new int[] { 4, 9, 8 }
        
            };


            Console.WriteLine("Масив:");
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    Console.Write(arr[i][j]);
                }
                Console.WriteLine();
            }


            int max = arr[0][0];
            int maxRow = 0;
            int maxCol = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    if (arr[i][j] > max)
                    {
                        max = arr[i][j];
                        maxRow = i;
                        maxCol = j;
                    }
                }
            }

            Console.WriteLine($"Максимальний елемент: {max}");
            Console.WriteLine($"Позиція: {maxRow},{maxCol}");


            int[] tempRow = arr[0];
            arr[0] = arr[maxRow];
            arr[maxRow] = tempRow;


            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i].Length > maxCol)
                {
                    int t = arr[i][0];
                    arr[i][0] = arr[i][maxCol];
                    arr[i][maxCol] = t;
                }
            }


            Console.WriteLine("Масив після перестановки:");
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    Console.Write(arr[i][j] + "\t");
                }
                Console.WriteLine();
            }

        }
    }
}
