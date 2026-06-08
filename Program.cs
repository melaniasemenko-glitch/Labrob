using System;
using System.Text;
namespace Lb4

{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            int tasknum = 0;

            do
            {
                Console.WriteLine("1 - Завдання 1");
                Console.WriteLine("2 - Завдання 2");
                Console.WriteLine("0 - Вихід з програми");
                Console.Write("Введіть номер завдання: ");

                if (int.TryParse(Console.ReadLine() ?? "", out tasknum))
                {
                    switch (tasknum)
                    {
                        case 1:
                            UtilClass4.Task1();
                            break;

                        case 2:
                            UtilClass4.Task2();
                            break;

                        case 0:
                            Console.WriteLine("Завершення роботи. До побачення!");
                            break;

                        default:
                            Console.WriteLine("Помилка! Завдання з таким номером не існує.");
                            break;
                    }
                    }




                }while (tasknum != 0);
        }
} 
    
    } 

    

