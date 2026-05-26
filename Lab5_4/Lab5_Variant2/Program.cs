using System;

namespace Lab5_4
{
    public interface IParent
    {
        string Info();
        bool Metod1();
        string Metod2();
    }

    public class Child1 : IParent
    {
        private double b, c;

        public Child1(double b, double c)
        {
            this.b = b;
            this.c = c;
        }

        public string Info() => $"{b}x + {c} = 0";

        public bool Metod1() => b != 0;

        public string Metod2()
        {
            return $"x={(-c / b):F2}";
        }
    }

    public class Child2 : IParent
    {
        private double a, b, c;

        public Child2(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public string Info() => $"{a}x^2 + {b}x + {c} = 0";

        public bool Metod1()
        {
            return (b * b - 4 * a * c) >= 0;
        }

        public string Metod2()
        {
            double d = b * b - 4 * a * c;
            double x1 = (-b + Math.Sqrt(d)) / (2 * a);
            double x2 = (-b - Math.Sqrt(d)) / (2 * a);

            if (d == 0) return $"x={x1:F2}";
            return $"x1={x1:F2} x2={x2:F2}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();

            for (int i = 0; i < 5; i++)
            {
                IParent obj;
                double a = rand.Next(-5, 6);
                double b = rand.Next(-10, 11);
                double c = rand.Next(-10, 11);

                if (a == 0) obj = new Child1(b, c);
                else obj = new Child2(a, b, c);

                Console.WriteLine(obj.Info());
                if (obj.Metod1())
                {
                    Console.WriteLine(obj.Metod2());
                }
                else
                {
                    Console.WriteLine("Корней нет!!!");
                }
            }
        }
    }
}