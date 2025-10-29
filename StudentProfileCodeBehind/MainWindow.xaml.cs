using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace StudentProfileCodeBehind
{
    public partial class MainWindow : Window
    {

        private Student _currentStudent;
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;  // Это связывает привязки с MainWindow (где есть CurrentStudent)
            // Инициализация студента
            CurrentStudent = new Student();
        }
        public Student CurrentStudent
        {
            get { return _currentStudent; }
            set
            {
                _currentStudent = value;
                OnPropertyChanged(nameof(CurrentStudent));
            }
        }
        public List<string> Courses { get; set; }
        public List<string> Specialization { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(CurrentStudent.FirstName) ||
                string.IsNullOrEmpty(CurrentStudent.LastName))
            {
                MessageBox.Show("Заполните обязательные поля: Имя и Фамилия!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (CurrentStudent.Age < 16 || CurrentStudent.Age > 100)
            {
                MessageBox.Show("Возраст должен быть от 16 до 100 лет!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            // сохранение данных
            string message = $"Данные успешно сохранены!\n\n{CurrentStudent}";
            MessageBox.Show(message, "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            //здесь можно добавить сохранение в БД или файл
            SaveStudentToFile();
        }

        private void BtrClear_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите очистить все данные?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                CurrentStudent.Clear();
            }
        }

        private void BtrExport_Click(object sender, RoutedEventArgs e) 
        { 
            if (string.IsNullOrEmpty(CurrentStudent.FirstName) || string.IsNullOrEmpty(CurrentStudent.LastName))
            {
                MessageBox.Show("Нет данных для экспорта!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string exportData = $"ЭКСПОРТ ДАННЫХ СТУДЕНТА\n" +
                                $"=======================\n" +
                                $"{CurrentStudent}\n" +
                                $"=======================\n" +
                                $"ДАТА ЭКСПОРТА: {DateTime.Now:dd.MM.yyyy HH:mm}\n";
            Clipboard.SetText(exportData);
            MessageBox.Show("Данные скопированы в буфер обмена!", "Экспорт",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnLoadPhoto_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.jpg, *.png, *.jpeg)|*.jpg;*.png; *.jpeg|All files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == true)
            {
                try {
                    CurrentStudent.PhotoPath = openFileDialog.FileName;
                }
                catch (Exception ex) {
                    MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SaveStudentToFile()
        {
            try
            {   
                // пример сохранения в файл
                string fileName = $"{CurrentStudent.LastName}_{CurrentStudent.FirstName}.txt";
                // System.IO.File.WriteAllText(fileName, CurrentStudent.ToString());
                // Раскоментировать для реального сохранения
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // валидация ввода возраста
        //private void AgeTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        //{
        //    if (!char.IsDigit(e.Text, 0)) 
        //    { 
        //        e.Handled = true;
        //    }
        //}

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            double grade = e.NewValue; // Получаем новое значение Slider (оценка в баллах)
            // Обновляем отображение в TextBlock 
            if (txtGradeDisplay != null)
            {
                txtGradeDisplay.Text = $"{grade:F0} баллов"; // F0 для целого числа
            }
        }
    }
}
