using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet11._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pet Input_info = new Pet();
            Console.Write("Введите имя:");
            string input_name = Console.ReadLine();
            Console.Write("Введите энергию:");
            if (int.TryParse(Console.ReadLine(), out int input_energy) == false) {
                Console.WriteLine("Ошибка: Не коректное значение.");
                return;
            }
            Input_info.Energy = input_energy;
            Input_info.Name = input_name;
            Input_info.Play();// проверка
            Input_info.Play();
            Input_info.Play();
            Input_info.Play();
            Input_info.Play();

            Input_info.Rest();
            Input_info.Rest();
            Input_info.Rest();
            Input_info.Rest();
        }
    }
}
