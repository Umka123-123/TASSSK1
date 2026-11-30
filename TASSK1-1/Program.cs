namespace Task1_1
{
    internal class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args"> Аргументы. </param>
        static void Main(string[] args)
        {
            const double a = 1;
            const double b = 2;
            const double c = 2;
            double x = GetNumber("x = ");
            double y = GetResult(x, a, b, c);
            Console.WriteLine($"x = {x}, y = {y}");
        }

        /// <summary>
        /// Расчитывает значение заданной функции.
        /// </summary>
        /// <param name="x"> Аргумент x.</param>
        /// <param name="a"> Аргумент a.</param>
        /// <param name="b"> Аргумент b.</param>
        /// <param name="c"> Аргумент c.</param>
        /// <returns> Значение функции.</returns>
        private static double GetResult(
            double x,
            double a,
            double b,
            double c)
        {
            double numerator = a * Math.Abs(x * x * x) + 4.0 / 5 * b;
            double denominator = c * Math.Sqrt(x * x + 1) + Math.Sin(x);
            return numerator / denominator;
        }

        /// <summary>
        /// Считывает число с клавиатуры.
        /// </summary>
        /// <param name="message"> Надпись для пользователя. </param>
        /// <returns> Число.</returns>
        private static double GetNumber(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine();
            return double.Parse(input);
        }
    }
}

