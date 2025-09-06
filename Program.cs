namespace Lab1_Homework_Морозова_ИСП_231
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1
            Console.WriteLine();
            Console.WriteLine("Задание 1");
            Console.Write("Введите число 1: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("Введите число 2: ");
            int num2 = int.Parse(Console.ReadLine());

            Console.WriteLine($"Сумма: {num1} + {num2} = {num1 + num2}");
            Console.WriteLine($"Разность: {num1} - {num2} = {num1 - num2}");
            Console.WriteLine($"Произведение: {num1} * {num2} = {num1 * num2}");
            double num1d = num1;
            double num2d = num2;
            Console.WriteLine($"Частное: {num1d} / {num2d} = {num1d / num2d}");


            //Задание 2
            Console.WriteLine();
            Console.WriteLine("Задание 2");
            Console.Write("Введите ваше имя: ");
            string name_2 = Console.ReadLine();
            Console.Write("Введите ваш возраст: ");
            int age_2 = int.Parse(Console.ReadLine());
            Console.Write("Введите ваш любимый язык \r\nпрограммирования: ");
            string program_language = Console.ReadLine();

            Console.WriteLine($"Привет, {name_2}!");
            Console.WriteLine($"Тебе {age_2} лет.");
            Console.WriteLine($"Твой любимый язык программирования — {program_language}");

            //Задание 3
            Console.WriteLine();
            Console.WriteLine("Задание 3");
            Console.Write("Введите a : ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Введите b : ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("Введите c : ");
            int c = int.Parse(Console.ReadLine());
            int x = 5;
            Console.WriteLine(a * Math.Pow(x, 2) + b * x + c);

            //Задание 4
            Console.WriteLine();
            Console.WriteLine("Задание 4");
            Console.Write("Введите ваше имя: ");
            string name_4 = Console.ReadLine();
            Console.Write("Введите ваш возраст: ");
            int age_4 = int.Parse(Console.ReadLine());
            Console.Write("Введите ваш город: ");
            string city = Console.ReadLine();
            Console.Write("Введите ваше любимое число: ");
            int fav_num = int.Parse(Console.ReadLine());
            Console.Write("Введите температуру в градусах Цельсия: ");
            int temper_cel = int.Parse(Console.ReadLine());

            Console.WriteLine();
            Console.WriteLine("=== ПЕРСОНАЛЬНЫЙ ПРОФИЛЬ ===");
            Console.WriteLine();

            Console.WriteLine($"Привет, {name_4}!");
            Console.WriteLine($"Тебе {age_4} лет.");
            Console.WriteLine($"В следующем году тебе будет {age_4 + 1}.");

            Console.WriteLine();

            Console.WriteLine($"Ты живешь в городе {city}.");
            Console.WriteLine($"Твоё любимое число: {fav_num} (в квадрате {Math.Pow(fav_num, 2)})");

            Console.WriteLine();

            Console.WriteLine("Температура за окном:");
            Console.WriteLine($"- В Цельсиях: {temper_cel}°С");
            Console.WriteLine($"- В Фаренгейтах: {(temper_cel * 9 / 5) + 32}°F");

            Console.WriteLine("");
            Console.WriteLine("=== КОНЕЦ ПРОФИЛЯ ===");
        }
    }
}
