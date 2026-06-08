using System.Text;

namespace Lb3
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
                Console.WriteLine("1- Завдання 1");
                Console.WriteLine("2- Завдання 2");
                Console.WriteLine("0- Вихід");

                Console.WriteLine("Введіть номер завдання: ");

                if (int.TryParse(Console.ReadLine() ?? "", out tasknum))
                {
                    switch (tasknum)
                    {
                        case 1:
                            Utilclass3.Task3_1();
                            break;

                        case 2:
                            Utilclass3.Task3_2();
                            break;
                        case 0:
                            Console.WriteLine("Вихід з програми.");
                            break;
                        default:
                            Console.WriteLine("Невірний номер завдання. Спробуйте ще раз.");
                            break;
                    }
                }
            } while (tasknum != 0);
        }
    }
}
