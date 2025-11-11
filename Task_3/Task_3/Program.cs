using System.Runtime.InteropServices;

namespace Task_3
{
    internal class Program
    {
        static bool Is_inside_parabola(double x, double y)
        {
            double function_value = Math.Pow((x - 2), 2) - 3;
            return y > function_value;
        }

        static bool Is_inside_cone(double x, double y)
        {
            return Math.Abs(y) < x;
        }

        static void Main(string[] args)
        {
            double x, y;
            bool hit;
            Console.WriteLine("Задача \"Мишень\"");
            Console.WriteLine("Введите x-координату попадания:");
            x=Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите y-координату попадания:");
            y = Convert.ToDouble(Console.ReadLine());
            if (y > 0.0)
            {
                hit = Is_inside_cone(x,y) && Is_inside_parabola(x,y);
            }
            else
            {
                hit = Is_inside_parabola(x, y) && !Is_inside_cone(x, y);
            }
            if (hit)
            {
                Console.WriteLine("Вы попали в мишень.");
            }
            else
            {
                Console.WriteLine("Вы промахнулись.");
            }
            Console.ReadKey();
        }
    }
}
