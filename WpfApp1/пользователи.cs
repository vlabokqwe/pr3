using System;
using System.Collections.Generic;

namespace WpfApp1
{
    public class Аккаунт
    {
        public string Логин { get; set; }
        public string Пароль { get; set; }
        public string Роль { get; set; }
    }

    public static class Пользователи
    {
        public static bool учитыватьРегистр = false;

        public static List<Аккаунт> список = new List<Аккаунт>
        {
            new Аккаунт { Логин = "admin", Пароль = "777", Роль = "админ" },
            new Аккаунт { Логин = "kass", Пароль = "888", Роль = "кассир" },
            new Аккаунт { Логин = "disp", Пароль = "999", Роль = "диспетчер" }
        };

        public static Аккаунт Войти(string логин, string пароль)
        {
            StringComparison режим = учитыватьРегистр ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            foreach (Аккаунт а in список)
            {
                if (string.Equals(а.Логин, логин, режим) && а.Пароль == пароль)
                {
                    return а;
                }
            }
            return null;
        }
    }
}
