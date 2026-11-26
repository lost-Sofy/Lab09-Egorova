// // // /* Шаг 2 */
// // // for (int room = 5; room <= 50; room += 5)
// // // {
// // //     Console.WriteLine($"Кабинет {room}");
// // // }

// /* Шаг 3 */
// int totalWeek = 3;

// for (int week = 1; week <= totalWeek; week++)
// {
//     for (int day = 1; day <= 5; day++)
//     {
//         Console.WriteLine($"Неделя {week}, день {day}");

//         if (day == 5)
//         {
//             Console.WriteLine("ToT");
//         }
//     }
// }

// // /* Шаг 4 */
// // Console.WriteLine();
// // int count = 0;

// // for (int ticket = 1; ticket <= 30; ticket++)
// // {
// //     if (ticket == 1 || ticket == 2 || ticket == 5)
// //     {
// //         count++;
// //         continue; //Билет уже вытянут
// //     }

// //     Console.WriteLine($"Первый доступный билет: {ticket}");
// //     Console.WriteLine($"Количество пропущенных билетов: {count}");
// //     break;
// // }

// /* Шаг 5 */
// for (; ; )
// {
//     Console.Write("Введите код группы (для выхода - 'выход'): ");
//     string groupCode = Console.ReadLine();

//     if (groupCode == "выход")
//     {
//         break;
//     }

//     Console.WriteLine($"Записан код группы: {groupCode}");
// }

// Console.WriteLine("Работа с журналом завершена");

// /* Задание Б */
// Console.WriteLine();
// for (int i = 100; i >= 0; i -= 10)
// {
//     Console.WriteLine(i);
// }

// /* Задание В */
// Console.WriteLine();
// for (int i = 1; i <= 9; i++)
// {
//     for (int j = 1; j <= 9; j++)
//     {
//         Console.WriteLine($"{i} * {j} = {i * j}");
//     }
// }

// /* Распределитель вариантов 
// Console.WriteLine();
// Console.Write("Введите свою фамилию: ");
// string surname = Console.ReadLine()!.Trim();

// if (string.IsNullOrEmpty(surname)) {
//     Console.WriteLine("Фамилия не введена. Завершение работы.");
//     return;
// }

// Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);

// var assigned = Enumerable.Range(1, 10)
//     .OrderBy(_ => rnd.Next())
//     .Take(2)
//     .OrderBy(x => x)
//     .ToList();

// Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}"); */

// /* Вариант 1 */
// Console.WriteLine();
// int N = 12;

// for (int i = N; i >= 1; i -= 1)
// {
//     if (i % 3 == 0)
//     {
//         Console.WriteLine(i);
//     }
// }

// /* Вариант 8 */
// Console.WriteLine();
// for (int i = 100; i >= 2; i -= 2)
// {
//     Console.WriteLine(i);
// }

/* Дополнительное задание */
Console.Write("Введите количество тренировочных недель: ");
int weeks = int.Parse(Console.ReadLine());
int count = 0;
bool enough = false;

for (int week = 1; week <= weeks && !enough; week++ )
{
    for (int day = 1; day <= 7; day++)
    {
        if (day == 7)
        {
            continue;
        }
        count++;
        if (count == 20)
        {
            Console.WriteLine($"Последняя неделя {week}, последний день {day}");
            enough = true;
            break;
        }
    }
}

