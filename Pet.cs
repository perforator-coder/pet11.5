using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet11._5
{
    internal class Pet
    {
        private string name;
        private bool er_name;
        private int energy;
        private bool er_energy;

        public string Name {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) == true)
                {
                    Console.WriteLine("Ошибка: Имя не может быть пустым.");
                    er_name = true;
                }
                else {
                    name = value;
                    er_name= false;
                }
            }
        }
        public int Energy {
            get { return energy; }
            set
            {
                if (value < 0 || value > 100)
                {
                    Console.WriteLine("Ошибка: Число не в диапозоне.");
                    er_energy = true;
                }
                else
                {
                    energy = value;
                    er_energy = false;
                }
            }
        }

        public void Play() {
            if (er_energy == false && er_name == false && energy > 0) {
                energy -= 20;
                Console.WriteLine($"{name} играет,энергия:{energy}.");
            }
            else if (er_energy == false && er_name == false && energy == 0 || energy < 0)
            {
                energy = 0;
                Console.WriteLine($"{name} устал,энергия:{energy}.");
            }
        }
        public void Rest() {
            if (er_energy == false && er_name == false&& energy < 100)
            {
                energy += 30;
                if (energy > 100) { 
                    energy = 100;
                }
                Console.WriteLine($"{name} отдыхает,энергия:{energy}.");
            }
            else if (er_energy == false && er_name == false && energy >= 100)
            {
                energy = 100;
                Console.WriteLine($"{name} отдыхает,энергия:{energy}.");

            }
        }
    }
}
