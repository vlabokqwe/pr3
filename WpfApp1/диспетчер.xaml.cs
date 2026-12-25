using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class диспетчер : Window
    {
        public диспетчер()
        {
            InitializeComponent();
            cbСамолет.ItemsSource = БазаРейсов.самолеты;
            cbСтатус.ItemsSource = БазаРейсов.статусы;
            if (БазаРейсов.самолеты.Length > 0)
            {
                cbСамолет.SelectedIndex = 0;
            }
            if (БазаРейсов.статусы.Length > 0)
            {
                cbСтатус.SelectedIndex = 0;
            }
            ОбновитьТаблицу();
        }

        private void ОбновитьТаблицу()
        {
            dgРейсы.ItemsSource = null;
            dgРейсы.ItemsSource = БазаРейсов.рейсы;
        }

        private void dgРейсы_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Рейс р = dgРейсы.SelectedItem as Рейс;
            if (р != null)
            {
                txtНомер.Text = р.Номер;
                txtНаправление.Text = р.Направление;
                txtДата.Text = р.Дата;
                txtВремя.Text = р.Время;
                cbСамолет.SelectedItem = р.Самолет;
                cbСтатус.SelectedItem = р.Статус;
            }
        }

        private void Добавить_Click(object sender, RoutedEventArgs e)
        {
            string номер = txtНомер.Text.Trim();
            string напр = txtНаправление.Text.Trim();
            string дата = txtДата.Text.Trim();
            string время = txtВремя.Text.Trim();
            string самолет = cbСамолет.SelectedItem as string;
            string статус = cbСтатус.SelectedItem as string;

            if (string.IsNullOrEmpty(номер) || string.IsNullOrEmpty(напр) || string.IsNullOrEmpty(дата) || string.IsNullOrEmpty(время))
            {
                MessageBox.Show("Заполните все поля рейса", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            БазаРейсов.рейсы.Add(new Рейс
            {
                Номер = номер,
                Направление = напр,
                Дата = дата,
                Время = время,
                Самолет = самолет,
                Статус = string.IsNullOrEmpty(статус) ? "запланирован" : статус
            });
            ОбновитьТаблицу();
        }

        private void Изменить_Click(object sender, RoutedEventArgs e)
        {
            Рейс р = dgРейсы.SelectedItem as Рейс;
            if (р == null)
            {
                MessageBox.Show("Выберите рейс для изменения", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            р.Номер = txtНомер.Text.Trim();
            р.Направление = txtНаправление.Text.Trim();
            р.Дата = txtДата.Text.Trim();
            р.Время = txtВремя.Text.Trim();
            р.Самолет = cbСамолет.SelectedItem as string;
            ОбновитьТаблицу();
        }

        private void Удалить_Click(object sender, RoutedEventArgs e)
        {
            Рейс р = dgРейсы.SelectedItem as Рейс;
            if (р == null)
            {
                MessageBox.Show("Выберите рейс для удаления", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            БазаРейсов.рейсы.Remove(р);
            ОбновитьТаблицу();
        }

        private void СменитьСтатус_Click(object sender, RoutedEventArgs e)
        {
            Рейс р = dgРейсы.SelectedItem as Рейс;
            string статус = cbСтатус.SelectedItem as string;
            if (р == null || string.IsNullOrEmpty(статус))
            {
                MessageBox.Show("Выберите рейс и статус", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            р.Статус = статус;
            ОбновитьТаблицу();
        }

        private void Выйти_Click(object sender, RoutedEventArgs e)
        {
            new авторизация().Show();
            Close();
        }
    }
}
