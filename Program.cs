// /* Шаг 2 */
// for (int room = 5; room <= 50; room += 5)
// {
//     Console.WriteLine($"Кабинет {room}");
// }

/* Шаг 3 */
int totalWeek = 3;

for (int week = 1; week <= totalWeek; week++)
{
    for (int day = 1; day <= 5; day++)
    {
        Console.WriteLine($"Неделя {week}, день {day}");

        if (day == 5)
        {
            Console.WriteLine("ToT");
        }
    }
}

/* Шаг 4 */
Console.WriteLine();
int count = 0;

for (int ticket = 1; ticket <= 30; ticket++)
{
    if (ticket == 1 || ticket == 2 || ticket == 5)
    {
        count++;
        continue; //Билет уже вытянут
    }

    Console.WriteLine($"Первый доступный билет: {ticket}");
    Console.WriteLine($"Количество пропущенных билетов: {count}");
    break;
}

/* Шаг 5 */