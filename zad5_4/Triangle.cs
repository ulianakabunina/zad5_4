using System;
using System.Collections.Generic;
using System.Text;

namespace zad5_4
{
    public class Triangle
    {
        public double a;
        public double b;
        public double c;

        // Конструктор с this
        public Triangle(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        // Проверка существования треугольника
        public bool IsValid()
        {
            return (a + b > c) &&
                   (a + c > b) &&
                   (b + c > a);
        }

        // Вывод сторон
        public string PrintSides()
        {
            return $"Стороны: a={a}, b={b}, c={c}";
        }
    }
}
