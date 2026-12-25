using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class админ : Window
    {
        public админ()
        {
            InitializeComponent();
            Обновить("");
        }

        private void Обновить(string поиск)
        {
            string q = (поиск ?? "").Trim().ToLower();
            if (string.IsNullOrEmpty(q))
            {
                dgРейсы.ItemsSource = null;
                dgРейсы.ItemsSource = БазаРейсов.рейсы;
                dgСотрудники.ItemsSource = null;
                dgСотрудники.ItemsSource = БазаРейсов.сотрудники;
                return;
            }
            dgРейсы.ItemsSource = БазаРейсов.рейсы
                .Where(r => r.Номер.ToLower().Contains(q) || r.Направление.ToLower().Contains(q) || r.Самолет.ToLower().Contains(q))
                .ToList();
            dgСотрудники.ItemsSource = БазаРейсов.сотрудники
                .Where(s => s.Фио.ToLower().Contains(q) || s.Должность.ToLower().Contains(q))
                .ToList();
        }

        private void txtПоиск_TextChanged(object sender, TextChangedEventArgs e)
        {
            Обновить(txtПоиск.Text);
        }

        private void Выйти_Click(object sender, RoutedEventArgs e)
        {
            new авторизация().Show();
            Close();
        }
    }
}
