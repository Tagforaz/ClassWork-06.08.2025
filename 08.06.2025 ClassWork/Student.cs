using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08._06._2025_ClassWork
{
    internal class Student
    {
        private string _name;
        private string _surname;
        private int _age;
        public Student(string name,string surname,int age)
        {
            Name = name;
            Surname = surname;
            Age = age;
        }
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                if (IsValidName(value))
                {
                    _name = Capitalize(value);
                }
            }
        }
        public string Surname
        {
            get
            {
                return _surname;
            }
            set
            {
           
                if (IsValidName(value))
                {
                    _surname = Capitalize(value);
                }
            }
        }
        public int Age
        {
            get
            {
                return _age;
            }
            set
            {
                if (value > 0)
                {
                    _age = value;
                }
            }
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Name: {_name}, Surname: {_surname},Age: {_age}");
        }
        public bool IsValidName(string name)
        {
            if (name.Length < 3)
            {
                return false;
            }
                for (int i = 0; i < name.Length; i++)
                {
                    if (!char.IsLetter(name[i]))
                    {
                        return false;
                    }
                }
            return true;
        }
          
            
        
        public string Capitalize(string name)
        {
            name = name.Trim(); 
            string firstLetter = char.ToUpper(name[0]).ToString();
            string other = name.Substring(1).ToLower();
            return firstLetter + other;
        }
    }
}
