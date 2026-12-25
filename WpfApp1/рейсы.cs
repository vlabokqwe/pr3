using System.Collections.Generic;

namespace WpfApp1
{
    public class Рейс
    {
        public string Номер { get; set; }
        public string Направление { get; set; }
        public string Дата { get; set; }
        public string Время { get; set; }
        public string Самолет { get; set; }
        public string Статус { get; set; }

        public override string ToString()
        {
            return Номер + " — " + Направление + " (" + Дата + " " + Время + ")";
        }
    }

    public class Сотрудник
    {
        public string Фио { get; set; }
        public string Должность { get; set; }
        public string Телефон { get; set; }
    }

    public class Билет
    {
        public string РейсНомер { get; set; }
        public string Пассажир { get; set; }
        public string Паспорт { get; set; }
        public string Телефон { get; set; }
        public string Почта { get; set; }
        public string Класс { get; set; }
        public string Место { get; set; }
        public double Стоимость { get; set; }
    }

    public static class БазаРейсов
    {
        public static string[] статусы = new string[] { "запланирован", "в полёте", "завершён" };
        public static string[] самолеты = new string[] { "Airbus A320", "Boeing 737", "SSJ-100", "Boeing 777" };
        public static bool продаватьТолькоЗапланированные = false;

        public static List<Рейс> рейсы = new List<Рейс>
        {
            new Рейс { Номер = "SU-101", Направление = "Москва — Санкт-Петербург", Дата = "26.12.2026", Время = "09:30", Самолет = "Airbus A320", Статус = "запланирован" },
            new Рейс { Номер = "SU-205", Направление = "Москва — Сочи", Дата = "26.12.2026", Время = "12:15", Самолет = "Boeing 737", Статус = "запланирован" },
            new Рейс { Номер = "SU-312", Направление = "Москва — Казань", Дата = "26.12.2026", Время = "15:40", Самолет = "SSJ-100", Статус = "в полёте" },
            new Рейс { Номер = "SU-408", Направление = "Москва — Владивосток", Дата = "25.12.2026", Время = "21:00", Самолет = "Boeing 777", Статус = "завершён" }
        };

        public static List<Сотрудник> сотрудники = new List<Сотрудник>
        {
            new Сотрудник { Фио = "Королёв Андрей Сергеевич", Должность = "Командир ВС", Телефон = "+7 916 100-11-22" },
            new Сотрудник { Фио = "Мельникова Анна Павловна", Должность = "Старший бортпроводник", Телефон = "+7 926 200-22-33" },
            new Сотрудник { Фио = "Тихонов Илья Викторович", Должность = "Диспетчер", Телефон = "+7 903 300-33-44" },
            new Сотрудник { Фио = "Зайцева Мария Игоревна", Должность = "Кассир", Телефон = "+7 905 400-44-55" }
        };

        public static List<Билет> билеты = new List<Билет>
        {
            new Билет { РейсНомер = "SU-101", Пассажир = "Соловьёв Пётр Иванович", Паспорт = "4511 112233", Телефон = "+7 910 123-45-67", Почта = "solov@mail.ru", Класс = "эконом", Место = "1A", Стоимость = 6000 },
            new Билет { РейсНомер = "SU-101", Пассажир = "Ершова Ольга Николаевна", Паспорт = "4514 445566", Телефон = "+7 925 765-43-21", Почта = "ershova@mail.ru", Класс = "бизнес", Место = "2C", Стоимость = 13200 }
        };
    }
}
