using System;
using System.Text;

namespace Lab5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            int taskNum = 0;

            do
            {
                Console.WriteLine("1 - Завдання 1");
                Console.WriteLine("2 - Завдання 2");
                Console.WriteLine("0 - Вихід з програми");
                Console.Write("\nВведіть номер завдання: ");

                if (int.TryParse(Console.ReadLine() ?? "", out taskNum))
                {
                    switch (taskNum)
                    {
                        case 1:
                            UtilClass5.Task1();
                            break;

                        case 2:
                            UtilClass5.Task2();
                            break;
                        case 0:
                            Console.WriteLine("Завершення роботи");
                            break;

                        default:
                            Console.WriteLine("Помилка! Завдання з таким номером не існує.");
                            break;
                    
                    } 
                }
            } while (taskNum != 0);
        } 
    } 
}
    

