using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkingWithTheMachine
{
    internal class Car
    {
        public string brand;
        public int year;

        public Car()
        {
            brand = "Неизвестно";
            year = 0;
        }

        public Car(string b, int y)
        {
            brand = b;
            year = y;
        }

        public void Print(string label)
        {
            Console.WriteLine($"{label}: {brand}, {year}");
        }
    }
}
