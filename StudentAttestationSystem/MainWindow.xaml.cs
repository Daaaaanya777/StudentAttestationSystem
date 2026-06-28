using System;
using System.Linq;
using System.Windows;
using System.Data.Entity;

namespace StudentAttestationSystem
{
    public partial class MainWindow : Window
    {
        // Создаем подключение к нашей базе данных
        private TestBackupDb_BelovEntities _db = new TestBackupDb_BelovEntities();

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        // Метод, который вытягивает данные из БД и выводит их в таблицу
        private void LoadData()
        {
            try
            {
                // Загружаем аттестации вместе со связанными данными студентов
                _db.Attestations.Include(a => a.Students).Load();

                // Передаем этот список в нашу таблицу на экране
                DgAttestations.ItemsSource = _db.Attestations.Local.ToBindingList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Кнопка сохранения изменений обратно в базу данных SQL Server
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _db.SaveChanges(); // Сохраняем все выставленные галочки
                MessageBox.Show("Данные успешно сохранены в базу данных!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}