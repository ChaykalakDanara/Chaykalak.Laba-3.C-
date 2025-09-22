//// Цикл for
//for (int i = 1; i <= 10; i++)
//{
//    Console.WriteLine(i);
//}

//for (int i = 1, j = 1; i < 10; i++, j++)
//{
//    Console.WriteLine($"{i * j}");
//}

//int sum = 0;
//for (int i = 1; i <= 10; i++)
//{
//    sum += i;
//}
//Console.WriteLine($"Сумма: {sum}");

//for (int i = 0; i < 9; i++)
//{
//    if (i == 5)
//        break;
//    Console.WriteLine(i);
//}

//for (int i = 1; i < 10; i++)
//{
//    for (int j = 1; j < 10; j++)
//    {
//        Console.Write($"{i * j}\t");
//    }
//    Console.WriteLine();
//}

//// Шаг 8
//string? input;
//Console.WriteLine("Добро пожаловать в Эхо-чат! Напиши что-нибудь (или 'выход' для завершения):");

//while (true)
//{
//    Console.Write("> ");
//    input = Console.ReadLine();

//    if (input == null) continue;

//    if (input.ToLower() == "выход")
//    {
//        Console.WriteLine("До встречи!");
//        break;
//    }

//    Console.WriteLine($"Вы сказали: {input}");
//}

//// Шаг 9
//enum DayOfWeek
//{
//    Monday,
//    Tuesday,
//    Wednesday,
//    Thursday,
//    Friday,
//    Saturday,
//    Sunday
//}

//enum TaskPriority
//{
//    Low = 1,
//    Medium = 2,
//    High = 3
//}

//DayOfWeek today = DayOfWeek.Friday;
//Console.WriteLine(today);

//TaskPriority priority = TaskPriority.High;
//Console.WriteLine((int)priority);

//DayOfWeek day = DayOfWeek.Saturday;
//switch (day)
//{
//    case DayOfWeek.Saturday:
//    case DayOfWeek.Sunday:
//        Console.WriteLine("Выходной!");
//        break;
//    default:
//        Console.WriteLine("Будний день.");
//        break;
//}

//// Шаг 10
//enum Hero { воин, маг, вор }
//enum TimeOfDay { Утро, День, Вечер, Ночь }

//var times = Enum.GetValues(typeof(TimeOfDay));
//var heroes = Enum.GetValues(typeof(Hero));

//for (int i = 0; i < times.Length; i++)
//{
//    TimeOfDay time = (TimeOfDay)times.GetValue(i);
//    Console.WriteLine($"\nВремя сейчас: {time}");

//    for (int j = 0; j < heroes.Length; j++)
//    {
//        Hero h = (Hero)heroes.GetValue(j);
//        Console.Write($"{h} - ");

//        switch (time)
//        {
//            case TimeOfDay.Утро:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "делает зарядку мечом",
//                    Hero.маг => "заваривает зелья",
//                    Hero.вор => "крадётся по базару",
//                    _ => "ничего не делает"
//                });
//                break;

//            case TimeOfDay.День:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "тренируется на арене",
//                    Hero.маг => "изучает древние книги",
//                    Hero.вор => "прячется в тенях",
//                    _ => ""
//                });
//                break;

//            case TimeOfDay.Вечер:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "ест мясо у костра",
//                    Hero.маг => "создаёт магический щит",
//                    Hero.вор => "планирует налёт",
//                    _ => ""
//                });
//                break;

//            case TimeOfDay.Ночь:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "спит в казарме",
//                    Hero.маг => "медитирует под луной",
//                    Hero.вор => "проникает в замок",
//                    _ => ""
//                });
//                break;
//        }
//    }
//}

//Самостоятельные задания

// Задание 1
//using System;

//enum TrafficLight { Red, Yellow, Green }

//class Program
//{
//    static void Main()
//    {
//        TrafficLight current = TrafficLight.Green;
//        TrafficLight next = TrafficLight.Red;

//        Console.WriteLine($"Сигнал после {current}: {next}");
//    }
//}

//Задание 2

// Задание 3. Обратный отсчёт
using System;

class Program
{
    static void Main()
    {
        //for (int i = 10; i > 0; i--)
        //{
        //    Console.WriteLine(i);
        //}


        //Задание 4

        //for (int i = 1; i <= 10; i++)
        //{
        //    Console.WriteLine($"5 * {i} = {5 * i}");
        //}

        //Задание 5

        //for (int i = 0; i < 10; i++)
        //{
        //    Console.WriteLine("Запомни: всего одна ошибка и ты ошибся.");
        //}

        //Задание 6

        //string kv = Console.ReadLine();
        //int n = Convert.ToInt32(kv);
        //for (int i = 0; i <= n; i++)
        //{
        //    Console.WriteLine($"Квадрат числа {i} равен {i * i}");
        //}

        //Задание 7

        //string text = Console.ReadLine();
        //int count = Convert.ToInt32(Console.ReadLine());
        //for (int i = 0; i < count; i++)
        //{
        //    Console.WriteLine(text);
        //}

        //Задание 8

        //bool chetn = true;
        //for (int i = 0; i < 10; i++)
        //{
        //    int num = Convert.ToInt32(Console.ReadLine());
        //    if (num % 2 == 1)
        //        chetn = false;
        //}
        //if (chetn)
        //    Console.WriteLine("YES");
        //else
        //    Console.WriteLine("NO");

        //Задание 9

        //int k = 0;
        //Console.WriteLine("Добро пожаловать на стрельбище!");
        //Console.WriteLine("Введите 'Стоп', чтобы завершить стрельбу:");
        //for (; ; )
        //{
        //    Console.WriteLine("Нажмите Enter для выстрела");
        //    string n = Console.ReadLine();
        //    if (n == "Стоп")
        //        break;
        //    Console.WriteLine("Выстрел совершен");
        //    k++;
        //}
        //Console.WriteLine("Стрельба завершена");
        //Console.WriteLine($"Израсходовано боеприпасов: {k}");
    }
}
