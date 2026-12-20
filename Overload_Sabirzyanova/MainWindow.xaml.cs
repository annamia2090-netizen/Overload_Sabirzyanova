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

namespace Overload_Sabirzyanova
{
    public partial class MainWindow : Window
    {
        public Classes.StudentsRepo Repo = new Classes.StudentsRepo();

        public MainWindow()
        {
            InitializeComponent();
            UpdateUI();
        }
        public void UpdateUI()
        {
            Students.Items.Clear();
            List<string> names = Repo.GetNames();
            foreach (string name in names)
            {
                Students.Items.Add(name);
            }
            Count.Content = "Список студентов (" + Repo.Count + "):";
        }
        private void AddStudent(object sender, RoutedEventArgs e)
        {
            string fio = Fio.Text.Trim();
            if (fio == "")
            {
                MessageBox.Show("Введите ФИО студента!");
                return;
            }
            foreach (string student in Repo.GetNames())
            {
                if (student == fio)
                {
                    MessageBox.Show("Такой студент уже есть в списке!");
                    return;
                }
            }
            Repo.AddName(fio);
            Fio.Text = "";
            UpdateUI();
        }
        private void RemoveStudent(object sender, RoutedEventArgs e)
        {
            if (Students.SelectedItem != null)
            {
                string selected = Students.SelectedItem.ToString();
                Repo.RemoveName(selected);
                UpdateUI();
            }
        }
        private void ClearStudents(object sender, RoutedEventArgs e)
        {
            Repo.Clear();
            UpdateUI();
            Result.Text = "";
            Method.Content = "";
        }
        private void SelectSeparator(object sender, SelectionChangedEventArgs e)
        {
            ComboBoxItem item = SeparatorList.SelectedItem as ComboBoxItem;
            if (item != null)
            {
                string text = item.Content.ToString();
                if (text == "Пробел")
                    Separator.Text = " ";
                else if (text == "Перенос строки")
                    Separator.Text = "\n";
                else
                    Separator.Text = text;
            }
        }
        private void PrintList(object sender, RoutedEventArgs e)
        {
            string sep = Separator.Text;
            if (MaxCount.Text != "")
            {
                int max = Convert.ToInt32(MaxCount.Text);
                Result.Text = Repo.PrintNames(sep, max);
                Method.Content = "Вызван метод PrintNames(string separator, int maxCount)";
                return;
            }
            if (Sort.IsChecked == true && Reverse.IsChecked == true)
            {
                Result.Text = Repo.PrintNames(sep, true, true);
                Method.Content = "Вызван метод PrintNames(string separator, bool sort, bool reverse)";
            }
            else if (Sort.IsChecked == true)
            {
                Result.Text = Repo.PrintNames(sep, true);
                Method.Content = "Вызван метод PrintNames(string separator, bool sort)";
            }
            else if (Reverse.IsChecked == true)
            {
                Result.Text = Repo.PrintNames(sep, false, true);
                Method.Content = "Вызван метод PrintNames(string separator, bool sort, bool reverse)";
            }
            else
            {
                if (sep == "")
                {
                    Result.Text = Repo.PrintNames();
                    Method.Content = "Вызван метод PrintNames()";
                }
                else if (sep.Length == 1)
                {
                    Result.Text = Repo.PrintNames(sep[0]);
                    Method.Content = "Вызван метод PrintNames(char separator)";
                }
                else
                {
                    Result.Text = Repo.PrintNames(sep);
                    Method.Content = "Вызван метод PrintNames(string separator)";
                }
            }
        }
    }
}
