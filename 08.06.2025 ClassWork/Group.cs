using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08._06._2025_ClassWork
{
    internal class Group
    {
        public string Name { get; set; }
        public int GroupLimit { get; set; }
        Student[] _students = new Student[0];
        public Student[] Students
        {
            get { return _students; }
            set { _students = value; }
        }
        public void AddStudent(Student student)
        {
            Array.Resize(ref _students, Students.Length + 1);
            Students[Students.Length - 1] = student;
        }
        public void ShowStudents()
        {
            for (int i = 0; i < Students.Length; i++)
            {
                Students[i].PrintInfo();
            }
        }
        public void RemoveName(Student student)
        {
            int rmname = Array.IndexOf(_students, student);
            if (rmname == -1)
            {
                Console.WriteLine("Student not founded");
                return;
            }
            else
            {
                Student[] newStudents = new Student[_students.Length - 1];
                int j = 0;
                for (int i = 0; i < _students.Length; i++)
                {
                    if (i == rmname) continue;
                    newStudents[j++] = _students[i];
                }
                _students = newStudents;
            }
        }
        public void StudentExistsName(string Name)
        {

            for (int i = 0; i < _students.Length; i++)
            {
                if (_students[i].Name == Name)
                {
                    Console.WriteLine("Student founded");
                    _students[i].PrintInfo();
                    return;
                }
            }
            Console.WriteLine("Student not founded");
        }
    }
}

    

