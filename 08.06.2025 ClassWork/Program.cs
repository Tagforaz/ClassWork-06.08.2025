using System.Threading.Tasks.Dataflow;

namespace _08._06._2025_ClassWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student("Heyder", "Zeynalov", 29);
            Student student2 = new Student("Ferid", "Abbasov", 28);
         
            //student.PrintInfo();
            Group group = new Group {Name="pb306"};
            Group group2 = new Group { Name = "pb502" };
            University university = new University { Name =  "Adnsu" };
            group.AddStudent(student);
            group2.AddStudent(student2);
            //group.ShowStudents();
            //group.RemoveName(student);
            //group.ShowStudents();
            //group.AddStudent(student);
            //group.StudentExistsName("Heyder");
            university.AddGroup(group);
            university.AddGroup(group2);
            //university.ShowGroups();
            //university.GroupExistsName("pb306");
            //university.RemoveGroup(group);
            //university.ShowGroups();
            university.ShowAllStudents();

            
        }
    }
}
