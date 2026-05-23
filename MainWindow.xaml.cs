using System;
using System.Collections.Generic;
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
using System.IO;

namespace pr17_Pashkov
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int currentTast = 1;
        public MainWindow()
        {
            InitializeComponent();
            InputBox.Text = "Выберите задание, нажав на кнопку 'Задания'";
        }

        private void Task1_Click(object sender, RoutedEventArgs e) 
        {
            currentTast = 1;
            InputBox.Text = "Введите слово для подсчета";
            ResultBox.Text = "";
        }
        private void Task2_Click(object sender, RoutedEventArgs e)
        {
            currentTast = 2;
            InputBox.Text = "Введите массив через запятую(например: а,б,10,8,/е,/и)";
            ResultBox.Text = "";
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {

        }


        private void Task1_Execute() 
        {
            string words = InputBox.Text.Trim();

            if (string.IsNullOrEmpty(words)) 
            {
                ResultBox.Text = "Введите слово для подсчета";
                return;
            }

            string file = "file.txt";

            if (!File.Exists(file)) 
            {
                ResultBox.Text = "Файл не найде";
                return;
            }
            string text = File.ReadAllText(file);

            char[] separators = new char[] { ' ', '.',',','!','?',':',';' };

            int count = text.Split(separators, StringSplitOptions.RemoveEmptyEntries).Count(w =>w.Equals(words,StringComparison.OrdinalIgnoreCase));

            ResultBox.Text = $"Поиск по слову: {words}\n" +
                $"Кол-во слов: {count}\n" +
                $"Текс: {text}";
        }
        private void Task2_Execute() 
        {
            string mas = InputBox.Text;
            if (string.IsNullOrEmpty(mas)) 
            {
                ResultBox.Text = "Введите массив";
                return;
            }

            string[] array = mas.Split(',');

            ///A
            var a = array.SelectMany(s => s.Where(ch => char.IsDigit(ch))).ToList();
            string aInfo = $"Цифры: {string.Join(",", a)}(Кол-во: {a.Count})";
            ///Б
            var slesh = array.TakeWhile(s => !s.Contains("/")).ToList();
            string sleshInfo = $"Элементы до '/': {string.Join(",", slesh)}";
            ///В
            var posleSlash = array.SkipWhile(s=>!s.Contains("/")).Skip(1).ToList();
            var swap = posleSlash.Select(s => new string(s.Select(ch => char.IsLower(ch) ? char.ToUpper(ch) : char.ToLower(ch)).ToArray())).ToList();

            File.WriteAllLines("file2.txt",swap);
            string swapedInfo = $"Элементы после '/' с измененным регистром записаны в file2.txt {string.Join(",", swap)}";

            ResultBox.Text = $"{aInfo}\n {sleshInfo}\n {swapedInfo}";
        }
        private void Execute_Click(object sender, RoutedEventArgs e) 
        {
            switch (currentTast) 
            {
                case 1: Task1_Execute(); break;
                case 2: Task2_Execute(); break;
            }
        }

        
    }
}
