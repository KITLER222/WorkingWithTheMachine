using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkingWithTheMachine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите название марки");
            string brand = Console.ReadLine();

            Console.WriteLine("Введите год машины");
            int year = int.Parse(Console.ReadLine());

            Car car = new Car();
            Car car1 = new Car(brand, year);

            car.Print("c0");
            car1.Print("c1");
        }
    }
}
