using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp1
{
    public partial class Кассир : Window
    {
        private string выбранноеМесто = "";

        public Кассир()
        {
            InitializeComponent();
            cbРейс.ItemsSource = БазаРейсов.рейсы;
            cbКласс.ItemsSource = Салон.классы;
            if (БазаРейсов.рейсы.Count > 0)
            {
                cbРейс.SelectedIndex = 0;
            }
            if (Салон.классы.Length > 0)
            {
                cbКласс.SelectedIndex = 0;
            }
            ОбновитьЦену();
            ОбновитьСхему();
            ОбновитьБилеты();
        }

        private void ОбновитьЦену()
        {
            string класс = cbКласс.SelectedItem as string;
            lblЦена.Text = Салон.РассчитатьЦену(класс) + " руб.";
        }

        private void ОбновитьБилеты()
        {
            dgБилеты.ItemsSource = null;
            dgБилеты.ItemsSource = БазаРейсов.билеты;
        }

        private void ОбновитьСхему()
        {
            if (ugМеста == null)
            {
                return;
            }
            ugМеста.Children.Clear();
            ugМеста.Columns = Салон.буквыМест.Length;

            Рейс рейс = cbРейс.SelectedItem as Рейс;
            List<string> занятые = new List<string>();
            if (рейс != null)
            {
                занятые = БазаРейсов.билеты
                    .Where(b => b.РейсНомер == рейс.Номер)
                    .Select(b => b.Место)
                    .ToList();
            }

            if (занятые.Contains(выбранноеМесто))
            {
                выбранноеМесто = "";
            }
            lblМесто.Text = string.IsNullOrEmpty(выбранноеМесто) ? "не выбрано" : выбранноеМесто;

            foreach (string место in Салон.ПолучитьВсеМеста())
            {
                bool занято = занятые.Contains(место);
                Button btn = new Button();
                btn.Content = место;
                btn.Width = 58;
                btn.Height = 36;
                btn.Margin = new Thickness(4);
                btn.Tag = место;
                btn.Style = (Style)FindResource("КнопкаМесто");
                btn.Cursor = занято ? System.Windows.Input.Cursors.Arrow : System.Windows.Input.Cursors.Hand;

                if (занято)
                {
                    btn.IsEnabled = false;
                    btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D5D9E0"));
                    btn.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#777777"));
                    btn.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B5BCC7"));
                }
                else if (место == выбранноеМесто)
                {
                    btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00256C"));
                    btn.Foreground = Brushes.White;
                    btn.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00256C"));
                }
                else
                {
                    btn.Background = Brushes.White;
                    btn.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00256C"));
                    btn.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00256C"));
                }

                btn.Click += Место_Click;
                ugМеста.Children.Add(btn);
            }
        }

        private void Место_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && btn.Tag != null)
            {
                выбранноеМесто = btn.Tag.ToString();
                ОбновитьСхему();
            }
        }

        private void cbРейс_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            выбранноеМесто = "";
            ОбновитьСхему();
        }

        private void cbКласс_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ОбновитьЦену();
        }

        private void Продать_Click(object sender, RoutedEventArgs e)
        {
            Рейс рейс = cbРейс.SelectedItem as Рейс;
            if (рейс == null)
            {
                MessageBox.Show("Выберите рейс", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (БазаРейсов.продаватьТолькоЗапланированные && рейс.Статус != "запланирован")
            {
                MessageBox.Show("Продажа доступна только на запланированные рейсы", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string фио = txtФио.Text.Trim();
            string паспорт = txtПаспорт.Text.Trim();
            string тел = txtТелефон.Text.Trim();
            string почта = txtПочта.Text.Trim();
            string класс = cbКласс.SelectedItem as string;

            if (string.IsNullOrEmpty(фио) || string.IsNullOrEmpty(паспорт) || string.IsNullOrEmpty(тел) || string.IsNullOrEmpty(почта))
            {
                MessageBox.Show("Заполните данные пассажира", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(выбранноеМесто))
            {
                выбранноеМесто = "авто";
            }

            double цена = Салон.РассчитатьЦену(класс);
            БазаРейсов.билеты.Add(new Билет
            {
                РейсНомер = рейс.Номер,
                Пассажир = фио,
                Паспорт = паспорт,
                Телефон = тел,
                Почта = почта,
                Класс = класс,
                Место = выбранноеМесто,
                Стоимость = цена
            });

            txtФио.Text = "";
            txtПаспорт.Text = "";
            txtТелефон.Text = "";
            txtПочта.Text = "";
            выбранноеМесто = "";
            ОбновитьБилеты();
            ОбновитьСхему();
            MessageBox.Show("Билет продан. Стоимость: " + цена + " руб.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Выйти_Click(object sender, RoutedEventArgs e)
        {
            new авторизация().Show();
            Close();
        }
    }
}
