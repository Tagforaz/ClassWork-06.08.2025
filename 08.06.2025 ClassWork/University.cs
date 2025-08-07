using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace _08._06._2025_ClassWork
{
    internal class University
    {
        public string Name {  get; set; }
       
       
        Group[] _groups = new Group[0];
        public Group[] Groups
        {
            get { return _groups; }
            set { _groups = value; }
        }
        
      
       
     
        //ShowAllStudents()
        public void AddGroup(Group group)
        {
            Array.Resize(ref _groups, Groups.Length + 1);
            Groups[Groups.Length - 1] = group;
        }
        public void ShowGroups()
        {
            for (int i = 0; i < _groups.Length; i++)
            {
                Console.WriteLine($"Groups Name: {_groups[i].Name}");
            }
        }
        public void GroupExistsName(string Name)
        {

            for (int i = 0; i < _groups.Length; i++)
            {
                if (_groups[i].Name == Name)
                {
                    Console.WriteLine("Group founded");
                    Console.WriteLine(_groups[i].Name); 
                    return;
                }
            }
            Console.WriteLine("Group not founded");
        }
        public void RemoveGroup(Group group)
        {
            int rmgroup = Array.IndexOf(_groups, group);
            if (rmgroup == -1)
            {
                Console.WriteLine("Group not founded");
                return;
            }
            else
            {
                Group[] newGroups = new Group[_groups.Length - 1];
                int j = 0;
                for (int i = 0; i < _groups.Length; i++)
                {
                    if (i == rmgroup) continue;
                    newGroups[j++] = _groups[i];
                }
                _groups = newGroups;

            }
        }
        public void ShowAllStudents()
        {
            for(int i = 0; i < _groups.Length; i++)
            {
                _groups[i].ShowStudents();
            }
        }

    }
}
