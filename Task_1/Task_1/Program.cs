namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задача \"Расчёт по двум формулам\"");
            Console.WriteLine("Введите a:");
            double a = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine();
            double firstDenominator = 2 * a + a * a;
            double secondDenominator = 2 * a - a * a;
            if (firstDenominator != 0.0f && secondDenominator != 0.0f)
            {
                double z1 = Math.Pow((1 + a + a * a) / firstDenominator + 2 - (1 - a + a * a) / secondDenominator, -1) * (5 - 2 * a * a);
                Console.WriteLine("z1 = " + z1);
            }
            else
            {
                Console.WriteLine("Как минимум один из знаменателей равен нулю, z1 не будет вычислено.");
            }
            double z2 = (4 - a * a) / 2;
            Console.WriteLine("z2 = " + z2);
            Console.ReadKey();
        }
    }
}
