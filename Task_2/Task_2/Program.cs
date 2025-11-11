namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задача \"Вычисление значения функции по графику\"");
            Console.WriteLine("Введите значение x:");
            double x = Convert.ToDouble(Console.ReadLine());
            double y;
            if (x < -7.0 || x > 3.0)
            {
                Console.WriteLine("Значение функции в точке x не определено.");
            }
            else
            {
                if (x < -6.0) // -7.0 : -6.0
                {
                    y = 2.0;
                }
                else
                {
                    if (x < -2.0) // -6.0 : -2.0
                    {
                        y = -1 + (x + 6) / 4;
                    }
                    else
                    {
                        if (x < 0.0) // -2.0 : 0.0
                        {
                            y = Math.Sin(-Math.Acos((x + 2) / 2)) * 2 + 2;
                        }
                        else
                        {
                            if (x < 2.0) // 0.0 : 2.0
                            {
                                y = Math.Sin(Math.Acos(x / 2)) * 2;
                            }
                            else // 2.0 : 3.0
                            {
                                y = -x + 2;
                            }
                        }
                    }
                }
                Console.WriteLine("y = " + y);
            }
            Console.ReadKey();
        }
    }
}
