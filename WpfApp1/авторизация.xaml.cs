using System.Windows;

namespace WpfApp1
{
    public partial class авторизация : Window
    {
        public авторизация()
        {
            InitializeComponent();
        }

        private void Войти_Click(object sender, RoutedEventArgs e)
        {
            Аккаунт а = Пользователи.Войти(txtЛогин.Text.Trim(), txtПароль.Password);
            if (а == null)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Window окно = null;
            if (а.Роль == "админ")
            {
                окно = new админ();
            }
            else if (а.Роль == "кассир")
            {
                окно = new Кассир();
            }
            else if (а.Роль == "диспетчер")
            {
                окно = new диспетчер();
            }

            if (окно != null)
            {
                окно.Show();
                Close();
            }
        }
    }
}
