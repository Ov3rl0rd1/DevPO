using System;
using System.Globalization;
using System.Linq;

namespace Task8
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("Task 8.1");
            Task81();

            Console.WriteLine("Task 8.1.2");
            Task812();

            Console.WriteLine("Task 8.2");
            Task82();

            Console.WriteLine("Task 8.3");
            Task83();
        }

        public static void Task81()
        {
            int a = 10;
            int b = 30;

            a += 8;
            a += 3;

            int c = a + b;

            bool f1 = c == a;
            bool f2 = c != 0;
            bool f3 = (new int[] {a, b, c}).All(x => x > 10);
            bool f4 = (new int[] {a, b, c}).Any(x => x > 10);

            int h = (int)Math.Pow(a, b);

            string t = "C# language";

            Console.WriteLine(a);
            Console.WriteLine(b);
            Console.WriteLine(c);
            Console.WriteLine(h);
            Console.WriteLine(t);

            Console.WriteLine(a.GetType());
            Console.WriteLine(b.GetType());
            Console.WriteLine(c.GetType());
            Console.WriteLine(h.GetType());
            Console.WriteLine(t.GetType());

            b -= 6;
            int ba = b / a;
            int bc = b % c;
        }

        static void Task812()
        {
            int a = 15, b = 42, c = 8, h = 23;
            Console.WriteLine($"Исходные переменные: a = {a}, b = {b}, c = {c}, h = {h}");

            Console.Write("Введите целое число in1: ");
            int in1 = int.Parse(Console.ReadLine());

            int[] numbers = { a, b, c, h, in1 };
            string[] names = { "a", "b", "c", "h", "in1" };

            int maxVal = numbers.Max();
            Console.WriteLine($"Максимальное значение: {maxVal}");

            int minVal = numbers.Min();
            Console.WriteLine($"Минимальное значение: {minVal}");

            Console.WriteLine("Двоичное представление:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"  {names[i]} ({numbers[i]}) = {Convert.ToString(numbers[i], 2)}");
            }

            Console.WriteLine("\nВосьмеричное представление:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"  {names[i]} ({numbers[i]}) = {Convert.ToString(numbers[i], 8)}");
            }

            double r = 18.947301;
            double rRounded = Math.Round(r, 3);
            Console.WriteLine($"\nИсходное r = {r}, округленное до тысячных: {rRounded}");

            Console.Write("\nВведите два числа (вещественное a1 и целое a2 через пробел): ");
            string[] input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            
            double a1 = double.Parse(input[0].Replace(',', '.'), CultureInfo.InvariantCulture);
            int a2 = int.Parse(input[1]);

            double r_in = Math.Round(a1, a2);
            Console.WriteLine($"r_in = {r_in}");
        }

        private static void Task82()
        {
            Console.Write("Введите номер товара: ");
            int itemNum1 = int.Parse(Console.ReadLine());
            Console.WriteLine($"Товар номер {itemNum1} поступил на склад\n");

            Console.Write("Введите номер товара и его вес в граммах (через пробел): ");
            string[] singleItem = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int id = int.Parse(singleItem[0]);
            double weightG = double.Parse(singleItem[1].Replace(',', '.'), CultureInfo.InvariantCulture);
            double weightKg = weightG / 1000.0;
            Console.WriteLine($"Товар номер {id} весом {weightG} г ({weightKg} кг) поступил на склад\n");

            Console.WriteLine("Введите информацию по 2 товарам:");
            
            int[] ids = new int[2];
            double totalWeightG = 0;

            for (int i = 0; i < 2; i++)
            {
                Console.Write("Введите номер товара и его вес в граммах (через пробел): ");
                string[] data = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                
                ids[i] = int.Parse(data[0]);
                double wG = double.Parse(data[1].Replace(',', '.'), CultureInfo.InvariantCulture);
                double wKg = wG / 1000.0;
                
                totalWeightG += wG;
                Console.WriteLine($"Товар номер {ids[i]} весом {wG} г ({wKg} кг) поступил на склад");
            }

            double totalWeightKg = totalWeightG / 1000.0;
            Console.WriteLine($"На складе 2 товара (с номерами {ids[0]}, {ids[1]}) с общим весом {totalWeightG} г ({totalWeightKg} кг)");
        }

        private static void Task83()
        {
            double sideA = 34.5;
            double sideB = 11.0;

            double perimeter1 = 2 * (sideA + sideB);
            double area1 = sideA * sideB;

            Console.WriteLine($"П.1-2. Поле со сторонами {sideA} м и {sideB} м:");
            Console.WriteLine($"Периметр: {perimeter1} м");
            Console.WriteLine($"Площадь в м2: {area1} м2");
            Console.WriteLine($"Площадь в сотках: {area1 * 0.01}");
            Console.WriteLine($"Площадь в гектарах: {area1 * 0.0001}");
            Console.WriteLine($"Площадь в акрах: {area1 * 0.000237}\n");

            Console.Write("П.3. Введите длины сторон прямоугольного поля через пробел (м): ");
            string[] sidesInput = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            double userA = double.Parse(sidesInput[0].Replace(',', '.'), CultureInfo.InvariantCulture);
            double userB = double.Parse(sidesInput[1].Replace(',', '.'), CultureInfo.InvariantCulture);

            double userPerimeter = 2 * (userA + userB);
            double userArea = userA * userB;
            Console.WriteLine($"Периметр поля: {userPerimeter} м, Площадь поля: {userArea} м2\n");

            Console.Write("Введите площадь в м2 для конвертации: ");
            double sqMeters = double.Parse(Console.ReadLine().Replace(',', '.'), CultureInfo.InvariantCulture);

            Console.WriteLine($"\nРезультаты конвертации для {sqMeters} м2:");
            Console.WriteLine($"  см2:      {sqMeters * 10000}");
            Console.WriteLine($"  сотки:    {sqMeters * 0.01}");
            Console.WriteLine($"  гектары:  {sqMeters * 0.0001}");
            Console.WriteLine($"  км2:      {sqMeters * 1e-6}");
            Console.WriteLine($"  дюймы2:   {sqMeters * 1550}");
            Console.WriteLine($"  футы2:    {sqMeters * 10.76}");
            Console.WriteLine($"  акры:     {sqMeters * 0.000237}");
            Console.WriteLine($"  мили2:    {sqMeters * 3.86e-7}");
        }
    }
}