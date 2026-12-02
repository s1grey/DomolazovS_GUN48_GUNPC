namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ===== Задание 1: Первые 10 чисел Фибоначчи =====
            Console.WriteLine("Задание 1: Числа Фибоначчи");
            int a = 0, b = 1;
            for (int i = 0; i < 10; i++)
            {
                Console.Write(a + " ");
                int temp = a + b;
                a = b;
                b = temp;
            }
            Console.WriteLine();
            Console.WriteLine();

            // ===== Задание 2: Все чётные числа от 2 до 20 =====
            Console.WriteLine("Задание 2: Чётные числа от 2 до 20");
            for (int i = 2; i <= 20; i += 2)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
            Console.WriteLine();

            // ===== Задание 3: Таблица умножения от 1 до 5 =====
            Console.WriteLine("Задание 3: Таблица умножения от 1 до 5");
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    Console.Write($"{i} * {j} = {i * j}    ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // ===== Задание 4: Ввод пароля =====
            Console.WriteLine("Задание 4: Ввод пароля");
            string password = "qwerty";
            string input;
            do
            {
                Console.Write("Введите пароль: ");
                input = Console.ReadLine();
                if (input != password)
                {
                    Console.WriteLine("Неверный пароль! Попробуйте снова.");
                }
            } while (input != password);

            Console.WriteLine("Пароль верный! Доступ разрешён.");
            Console.WriteLine();

            // Ожидание нажатия клавиши перед закрытием
            Console.WriteLine("Нажмите Enter для выхода...");
            Console.ReadLine();
        }
    }
}
