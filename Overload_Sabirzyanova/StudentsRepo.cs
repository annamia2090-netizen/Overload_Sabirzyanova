using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Overload_Sabirzyanova.Classes
{
    public class StudentsRepo
    {
        private List<string> students = new List<string>();
        public int Count
        {
            get { return students.Count; }
        }
        public StudentsRepo()
        {
            students.Add("Матлыгин Евгений Олегович");
            students.Add("Галинин Роман Владимирович");
            students.Add("Коротаева Алёна Александровна");
            students.Add("Максимова Полина Олеговна");
            students.Add("Веприкова Мария Владимировна");
        }
        public void AddName(string name)
        {
            students.Add(name.Trim());
        }
        public void RemoveName(string name)
        {
            students.Remove(name);
        }
        public void Clear()
        {
            students.Clear();
        }
        public List<string> GetNames()
        {
            return students;
        }
        public string PrintNames()
        {
            return PrintNames(",");
        }
        public string PrintNames(string separator)
        {
            return PrintNames(separator, false, false);
        }
        public string PrintNames(char separator)
        {
            return PrintNames(separator.ToString(), false, false);
        }
        public string PrintNames(string separator, bool sort)
        {
            return PrintNames(separator, sort, false);
        }
        public string PrintNames(string separator, bool sort, bool reverse)
        {
            if (students.Count == 0)
                return "Список студентов пуст";
            if (separator == "")
                separator = ",";
            List<string> temp = new List<string>();
            for (int i = 0; i < students.Count; i++)
            {
                temp.Add(students[i].Trim());
            }
            if (sort)
                temp.Sort();
            if (reverse)
                temp.Reverse();
            return string.Join(separator, temp);
        }
        public string PrintNames(string separator, int maxCount)
        {
            if (students.Count == 0)
                return "Список студентов пуст";
            if (separator == "")
                separator = ",";
            List<string> temp = new List<string>();
            for (int i = 0; i < maxCount; i++)
            {
                if (i < students.Count)
                    temp.Add(students[i].Trim());
            }
            return string.Join(separator, temp);
        }
    }
}