using ClassroomApp;
using System;
using System.Collections.Generic;

namespace ClassroomApp
{
    class Classroom
    {
        private static int counter = 1;
        public int Id { get; private set; }
        public string Name { get; set; }
        public ClassroomType Type { get; set; }
        public List<Student> Students { get; set; }

        public Classroom(string name, ClassroomType type)
        {
            Id = counter++;
            Name = name;
            Type = type;
            Students = new List<Student>();
        }

        public void AddStudent(Student student)
        {
            int limit = Type == ClassroomType.Backend ? 20 : 15;
            if (Students.Count >= limit)
            {
                Console.WriteLine("Limit dolub!");
                return;
            }
            Students.Add(student);
        }

        public void Delete(int id)
        {
            var s = Students.Find(x => x.Id == id);
            if (s == null)
                throw new StudentNotFoundException("Telebe tapılmadı.");
            Students.Remove(s);
        }

        public void ShowStudents()
        {
            Console.WriteLine($"\n[{Name}] sinifi telebeleri:");
            if (Students.Count == 0)
                Console.WriteLine("Telebe yoxdur.");
            else
                foreach (var s in Students)
                    Console.WriteLine($"{s.Id}. {s.Name} {s.Surname}");
        }
    }
}
