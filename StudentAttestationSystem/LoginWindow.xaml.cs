using System.Windows;

namespace StudentAttestationSystem
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем наш секретный пароль
            if (PbPassword.Password == "8356")
            {
                // Если верный — открываем главное окно
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close(); // Закрываем текущее окно авторизации
            }
            else
            {
                // Если неверный — выводим ошибку
                MessageBox.Show("Неверный секретный пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                PbPassword.Clear();
                PbPassword.Focus();
            }
        }
    }
}