using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Lb3
{
    public static class Utilclass3
    {
        public static void Task3_1()
        {
            Console.WriteLine("Завдання 3.1");
            Console.WriteLine("1 - Ввід з клавіатури");
            Console.WriteLine("2 - Ввід з файлу");
            Console.WriteLine("3 - Випадкові числа");
            Console.Write("Bибір користувача: ");

            int choice = int.Parse(Console.ReadLine());

            int[] arr = null;
            int n = 0;

            if (choice == 1)
            {
                Console.Write("Розмір масиву: ");
                n = int.Parse(Console.ReadLine());
                arr = new int[n];

                Console.WriteLine("Введіть елементи:");
                for (int i = 0; i < n; i++)
                {
                    arr[i] = int.Parse(Console.ReadLine());
                }
            }
            else if (choice == 2)
            {
                StreamReader reader = new StreamReader("input.txt");

                n = int.Parse(reader.ReadLine());

                arr = new int[n];
                string[] elements = reader.ReadLine().Split(' ');
                for (int i = 0; i < n; i++)
                {
                    arr[i] = int.Parse(elements[i]);
                }
                reader.Close();

            }
            else if (choice == 3)
            {
                Console.Write("Розмір масиву: ");
                n = int.Parse(Console.ReadLine());
                arr = new int[n];
                Random rand = new Random();
                for (int i = 0; i < n; i++)
                {
                    arr[i] = rand.Next(-20, 20);
                }
            }
            else
            {
                Console.WriteLine("Помилка!");
                return;

            }

            Console.WriteLine("Початковий масив:");

            foreach (int x in arr)
            {
                Console.Write(x + " ");
            }

            int pos = 0;
            bool foundpos = false;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > 0)
                {
                    pos = arr[i];
                    foundpos = true;
                    break;
                }
            }

            int neg = 0;
            bool foundneg = false;

            for (int i = arr.Length - 1; i >= 0; i--)
            {
                if (arr[i] < 0)
                {
                    neg = arr[i];
                    foundneg = true;
                    break;
                }
            }
            int diff = pos - neg;
            for (int i = 0; i < arr.Length / 2; i++)
            {
                arr[i] += diff;
            }
            Console.WriteLine("Результат:");

            foreach (int x in arr)
            {
                Console.Write(x + " ");
            }
            if (choice == 2)
            {
                StreamWriter writer = new StreamWriter("output.txt");

                writer.WriteLine("Результат:");

                foreach (int x in arr)
                {
                    writer.Write(x + " ");
                }

                writer.Close();
            }
        }

        public static void Task3_2()
        {
            Console.WriteLine("Завдання 3.2");
            Console.WriteLine("Оберіть спосіб введення:");
            Console.WriteLine("1 - Ввести вручну");
            Console.WriteLine("2 - Зчитати з файлу");
            Console.WriteLine("3 - Згенерувати випадково");

            int choice = int.Parse(Console.ReadLine());

            int[,] A;
            int[,] B;


            if (choice == 1)
            {
                Console.Write("Введіть n для матриці A: ");
                int n = int.Parse(Console.ReadLine());

                A = new int[n, n];

                Console.WriteLine("Введіть матрицю A:");

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        Console.Write($"A[{i},{j}] = ");
                        A[i, j] = int.Parse(Console.ReadLine());
                    }
                }

                Console.Write("Введіть m для матриці B: ");
                int m = int.Parse(Console.ReadLine());

                Console.Write("Введіть g для матриці B: ");
                int g = int.Parse(Console.ReadLine());

                B = new int[m, g];

                Console.WriteLine("Введіть матрицю B:");

                for (int i = 0; i < m; i++)
                {
                    for (int j = 0; j < g; j++)
                    {
                        Console.Write($"B[{i},{j}] = ");
                        B[i, j] = int.Parse(Console.ReadLine());
                    }
                }
            }



            else if (choice == 2)
            {

                string path = "LAB3_2.txt";

                StreamReader reader = new StreamReader(path);


                int n = int.Parse(reader.ReadLine());

                A = new int[n, n];

                for (int i = 0; i < n; i++)
                {
                    string[] parts = reader.ReadLine().Split(' ');

                    for (int j = 0; j < n; j++)
                    {
                        A[i, j] = int.Parse(parts[j]);
                    }
                }


                string[] sizes = reader.ReadLine().Split(' ');

                int m = int.Parse(sizes[0]);
                int g = int.Parse(sizes[1]);

                B = new int[m, g];

                for (int i = 0; i < m; i++)
                {
                    string[] parts = reader.ReadLine().Split(' ');

                    for (int j = 0; j < g; j++)
                    {
                        B[i, j] = int.Parse(parts[j]);
                    }
                }

                reader.Close();
            }


            else
            {
                Random rnd = new Random();

                Console.Write("Введіть n для матриці A: ");
                int n = int.Parse(Console.ReadLine());

                Console.Write("Введіть m для матриці B: ");
                int m = int.Parse(Console.ReadLine());

                Console.Write("Введіть g для матриці B: ");
                int g = int.Parse(Console.ReadLine());

                A = new int[n, n];
                B = new int[m, g];

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        A[i, j] = rnd.Next(-20, 21);
                    }
                }

                for (int i = 0; i < m; i++)
                {
                    for (int j = 0; j < g; j++)
                    {
                        B[i, j] = rnd.Next(-20, 21);
                    }
                }
            }


            Console.WriteLine("Матриця A:");

            for (int i = 0; i < A.GetLength(0); i++)
            {
                for (int j = 0; j < A.GetLength(1); j++)
                {
                    Console.Write($"{A[i, j],6}");
                }

                Console.WriteLine();
            }


            Console.WriteLine("Матриця B:");

            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    Console.Write($"{B[i, j],6}");
                }

                Console.WriteLine();
            }



            long productA = 1;
            int countA = 0;

            for (int i = 0; i < A.GetLength(0); i++)
            {
                for (int j = 0; j < A.GetLength(1); j++)
                {
                    if (A[i, j] < 0)
                    {
                        productA *= A[i, j];
                        countA++;
                    }
                }
            }

            if (countA == 0)
                productA = 0;

            long productB = 1;
            int countB = 0;

            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    if (B[i, j] < 0)
                    {
                        productB *= B[i, j];
                        countB++;
                    }
                }
            }

            if (countB == 0)
                productB = 0;

            Console.WriteLine("Матриця A:");
            Console.WriteLine("Кількість від'ємних елементів: " + countA);
            Console.WriteLine("Добуток від'ємних елементів: " + productA);

            Console.WriteLine("Матриця B:");
            Console.WriteLine("Кількість від'ємних елементів: " + countB);
            Console.WriteLine("Добуток від'ємних елементів: " + productB);


            for (int i = 0; i < A.GetLength(0); i++)
            {
                int[] row = new int[A.GetLength(1)];

                for (int j = 0; j < A.GetLength(1); j++)
                {
                    row[j] = A[i, j];
                }

                Array.Sort(row);

                for (int j = 0; j < A.GetLength(1); j++)
                {
                    A[i, j] = row[j];
                }
            }


            for (int j = 0; j < B.GetLength(1); j++)
            {
                int[] column = new int[B.GetLength(0)];

                for (int i = 0; i < B.GetLength(0); i++)
                {
                    column[i] = B[i, j];
                }

                Array.Sort(column);

                for (int i = 0; i < B.GetLength(0); i++)
                {
                    B[i, j] = column[i];
                }
            }


            Console.WriteLine("Матриця A після сортування рядків:");

            for (int i = 0; i < A.GetLength(0); i++)
            {
                for (int j = 0; j < A.GetLength(1); j++)
                {
                    Console.Write($"{A[i, j],6}");
                }

                Console.WriteLine();
            }

            Console.WriteLine("Матриця B після сортування стовпців:");

            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    Console.Write($"{B[i, j],6}");
                }

                Console.WriteLine();
            }

     


        }
        
    }
}
