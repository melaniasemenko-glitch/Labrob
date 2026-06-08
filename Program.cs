using System;
using System.Text;

namespace Lab3_3
{
    internal class Program
    {
        static Random rnd = new Random();
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;


            int[,] field = new int[4, 4];

            AddTile(field);
            AddTile(field);

            int score = 0;

            while (true)
            {
                Console.Clear();

                Console.WriteLine("===== 2048 =====");
                Console.WriteLine("W - вгору");
                Console.WriteLine("S - вниз");
                Console.WriteLine("A - вліво");
                Console.WriteLine("D - вправо");
                Console.WriteLine();

                Print(field);

                Console.WriteLine("\nРахунок: " + score);

                if (IsGameOver(field))
                {
                    Console.WriteLine("\nГРУ ЗАКІНЧЕНО!");
                    break;
                }

                ConsoleKey key = Console.ReadKey(true).Key;

                int[,] oldField = Copy(field);

                int addScore = 0;

                switch (key)
                {
                    case ConsoleKey.A:
                        addScore = MoveLeft(field);
                        break;

                    case ConsoleKey.D:
                        addScore = MoveRight(field);
                        break;

                    case ConsoleKey.W:
                        addScore = MoveUp(field);
                        break;

                    case ConsoleKey.S:
                        addScore = MoveDown(field);
                        break;

                    default:
                        continue;
                }

                if (!EqualsArray(oldField, field))
                {
                    score += addScore;
                    AddTile(field);
                }
            }

            Console.ReadKey();
        }

        static void Print(int[,] a)
        {
            Console.WriteLine("---------------------");

            for (int i = 0; i < 4; i++)
            {
                Console.Write("|");

                for (int j = 0; j < 4; j++)
                {
                    Console.Write($"{a[i, j],4}|");
                }

                Console.WriteLine();
                Console.WriteLine("---------------------");
            }
        }

        static void AddTile(int[,] a)
        {
            int count = 0;

            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                    if (a[i, j] == 0)
                        count++;

            if (count == 0)
                return;

            int pos = rnd.Next(count);

            count = 0;

            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (a[i, j] == 0)
                    {
                        if (count == pos)
                        {
                            a[i, j] = rnd.Next(100) < 90 ? 2 : 4;
                            return;
                        }
                        count++;
                    }
                }
            }
        }

        static int MoveLeft(int[,] a)
        {
            int sum = 0;

            for (int i = 0; i < 4; i++)
            {
                int[] temp = new int[4];
                int k = 0;

                for (int j = 0; j < 4; j++)
                    if (a[i, j] != 0)
                        temp[k++] = a[i, j];

                for (int j = 0; j < k - 1; j++)
                {
                    if (temp[j] == temp[j + 1])
                    {
                        temp[j] *= 2;
                        sum += temp[j];

                        for (int t = j + 1; t < k - 1; t++)
                            temp[t] = temp[t + 1];

                        temp[k - 1] = 0;
                        k--;
                    }
                }

                for (int j = 0; j < 4; j++)
                    a[i, j] = temp[j];
            }

            return sum;
        }

        static int MoveRight(int[,] a)
        {
            int sum = 0;

            for (int i = 0; i < 4; i++)
            {
                int[] temp = new int[4];
                int k = 3;

                for (int j = 3; j >= 0; j--)
                    if (a[i, j] != 0)
                        temp[k--] = a[i, j];

                for (int j = 3; j > 0; j--)
                {
                    if (temp[j] != 0 && temp[j] == temp[j - 1])
                    {
                        temp[j] *= 2;
                        sum += temp[j];

                        for (int t = j - 1; t > 0; t--)
                            temp[t] = temp[t - 1];

                        temp[0] = 0;
                    }
                }

                for (int j = 0; j < 4; j++)
                    a[i, j] = temp[j];
            }

            return sum;
        }

        static int MoveUp(int[,] a)
        {
            int sum = 0;

            for (int j = 0; j < 4; j++)
            {
                int[] temp = new int[4];
                int k = 0;

                for (int i = 0; i < 4; i++)
                    if (a[i, j] != 0)
                        temp[k++] = a[i, j];

                for (int i = 0; i < k - 1; i++)
                {
                    if (temp[i] == temp[i + 1])
                    {
                        temp[i] *= 2;
                        sum += temp[i];

                        for (int t = i + 1; t < k - 1; t++)
                            temp[t] = temp[t + 1];

                        temp[k - 1] = 0;
                        k--;
                    }
                }

                for (int i = 0; i < 4; i++)
                    a[i, j] = temp[i];
            }

            return sum;
        }

        static int MoveDown(int[,] a)
        {
            int sum = 0;

            for (int j = 0; j < 4; j++)
            {
                int[] temp = new int[4];
                int k = 3;

                for (int i = 3; i >= 0; i--)
                    if (a[i, j] != 0)
                        temp[k--] = a[i, j];

                for (int i = 3; i > 0; i--)
                {
                    if (temp[i] != 0 && temp[i] == temp[i - 1])
                    {
                        temp[i] *= 2;
                        sum += temp[i];

                        for (int t = i - 1; t > 0; t--)
                            temp[t] = temp[t - 1];

                        temp[0] = 0;
                    }
                }

                for (int i = 0; i < 4; i++)
                    a[i, j] = temp[i];
            }

            return sum;
        }

        static int[,] Copy(int[,] a)
        {
            int[,] b = new int[4, 4];

            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                    b[i, j] = a[i, j];

            return b;
        }

        static bool EqualsArray(int[,] a, int[,] b)
        {
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                    if (a[i, j] != b[i, j])
                        return false;

            return true;
        }

        static bool IsGameOver(int[,] a)
        {
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                    if (a[i, j] == 0)
                        return false;

            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 3; j++)
                    if (a[i, j] == a[i, j + 1])
                        return false;

            for (int j = 0; j < 4; j++)
                for (int i = 0; i < 3; i++)
                    if (a[i, j] == a[i + 1, j])
                        return false;

            return true;
        }
    }
}




