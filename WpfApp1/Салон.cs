using System;
using System.Collections.Generic;

namespace WpfApp1
{
    public static class Салон
    {
        public static int количествоРядов = 6;
        public static string[] буквыМест = new string[] { "A", "B", "C", "D" };
        public static string[] классы = new string[] { "эконом", "бизнес", "первый" };
        public static double базоваяЦена = 6000;
        public static double коэфЭконом = 1.0;
        public static double коэфБизнес = 2.2;
        public static double коэфПервый = 3.5;

        public static double РассчитатьЦену(string классБилета)
        {
            if (классБилета == "бизнес")
            {
                return Math.Round(базоваяЦена * коэфБизнес, 2);
            }
            if (классБилета == "первый")
            {
                return Math.Round(базоваяЦена * коэфПервый, 2);
            }
            return Math.Round(базоваяЦена * коэфЭконом, 2);
        }

        public static List<string> ПолучитьВсеМеста()
        {
            List<string> места = new List<string>();
            for (int ряд = 1; ряд <= количествоРядов; ряд++)
            {
                foreach (string буква in буквыМест)
                {
                    места.Add(ряд + буква);
                }
            }
            return места;
        }
    }
}
