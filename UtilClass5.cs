using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    public static class UtilClass5
    {

        public static void Task1()
        {
            Console.WriteLine("Завдання 1:");
            Console.Write("Введіть рядок: ");
            string input = Console.ReadLine();
            Console.Write("Зсув: ");
            int shift = int.Parse(Console.ReadLine());
            string encryp = "";

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (c >= 'A' && c <= 'Z')
                {
                    encryp += (char)(((c - 'A' + shift) % 26) + 'A');
                }
                else if (c >= 'a' && c <= 'z')
                {
                    encryp += (char)(((c - 'a' + shift) % 26) + 'a');
                }
                else
                {
                    encryp += c;
                }
            }
            Console.WriteLine("Зашифрований рядок: " + encryp);

            string decryp = "";
            for (int i = 0; i < encryp.Length; i++)
            {
                char c = encryp[i];
                if (c >= 'A' && c <= 'Z')
                {
                    decryp += (char)(((c - 'A' - shift + 26) % 26) + 'A');
                }
                else if (c >= 'a' && c <= 'z')
                {
                    decryp += (char)(((c - 'a' - shift + 26) % 26) + 'a');
                }
                else
                {
                    decryp += c;
                }

            }
            Console.WriteLine("Розшифрований рядок: " + decryp);
        }

        public static void Task2()
        {
            Console.WriteLine("Завдання 2:");

            Console.WriteLine("Спосіб введеня: ");
            Console.WriteLine("1- з клавіатури");
            Console.WriteLine("2- з файлу");
            Console.WriteLine("Вибір користувача: ");



            string choice = Console.ReadLine();

            string[] lines;

            if (choice == "1")
            {
                Console.WriteLine("Введіть кількість рядків: ");
                int n = int.Parse(Console.ReadLine());
                lines = new string[n];

                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine($"{i + 1}: ");
                    lines[i] = Console.ReadLine();
                }
            }

            else if (choice == "2")
            {

                StreamReader streamReader = new StreamReader("strings.txt");
                string text = streamReader.ReadToEnd();

                lines = text.Split('\n');


            }
            else
            {
                Console.WriteLine("Помилка!");
                return;
            }

            StringBuilder result = new StringBuilder();

            for (int i = 0; i < lines.Length; i++)
            {
                string[] words = lines[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);

                for (int j = 0; j < words.Length; j++)
                {
                    string word = words[j];

                    int wordNumber = j + 1;

                    if (wordNumber % 3 == 0)
                    {
                        word = word + " " + word;
                    }


                    if (wordNumber % 2 == 0)
                    {
                        if (word.Length == 1)
                        {
                            word = "Я";
                        }
                        else if (word.Length > 1)
                        {
                            word = "Я" + word.Substring(1, word.Length - 2) + "Я";
                        }
                    }

                    words[j] = word;
                }

                string newLine = string.Join(" ", words);
                result.AppendLine(newLine);

                Console.WriteLine(newLine);
            }


            StreamWriter sw = new StreamWriter("result.txt", false, Encoding.UTF8);

            sw.Write(result.ToString());
            sw.Close();


            Console.WriteLine(result.ToString());
        }
    }
}
