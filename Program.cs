using ClassroomApp;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace ClassroomApp
{
    class Program
    {
        static List<Classroom> classrooms = new List<Classroom>();
        static string filePath = "data.json";

        static void Main()
        {
            LoadData();

            while (true)
            {
                Console.WriteLine("\n1. Classroom yarat");
                Console.WriteLine("2. Student yarat");
                Console.WriteLine("3. Butun telebeleri ekrana cıxart");
                Console.WriteLine("4. Secilmis sinifdeki telebeleri ekrana cıxart");
                Console.WriteLine("5. Telebe sil");
                Console.WriteLine("0. Cıxıs");

                Console.Write("Seçiminiz: ");
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1": CreateClassroom(); break;
                        case "2": CreateStudent(); break;
                        case "3": ShowAllStudents(); break;
                        case "4": ShowClassroomStudents(); break;
                        case "5": DeleteStudent(); break;
                        case "0": SaveData(); return;
                        default: Console.WriteLine("Yanlıs secim."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Xeta: {ex.Message}");
                }
            }
        }

        static void CreateClassroom()
        {
            Console.Write("Sinif adı (meselen: BE101): ");
            string name = Console.ReadLine();

            while (!name.IsValidClassName())
            {
                Console.Write("Yanlıs format. Yeniden daxil edin: ");
                name = Console.ReadLine();
            }

            Console.Write("Tip (1 - Backend, 2 - Frontend): ");
            string typeChoice = Console.ReadLine();
            ClassroomType type = typeChoice == "1" ? ClassroomType.Backend : ClassroomType.Frontend;

            classrooms.Add(new Classroom(name, type));
            SaveData();
            Console.WriteLine("Sinif yaradıldı!");
        }

        static void CreateStudent()
        {
            if (classrooms.Count == 0)
                throw new ClassroomNotFoundException("Hec bir sinif movcud deyil.");

            Console.Write("Telebenin adı: ");
            string name = Console.ReadLine();
            while (!name.IsValidName())
            {
                Console.Write("Yanlıs format. Yeniden daxil edin: ");
                name = Console.ReadLine();
            }

            Console.Write("Telebenin soyadı: ");
            string surname = Console.ReadLine();
            while (!surname.IsValidName())
            {
                Console.Write("Yanlıs format. Yeniden daxil edin: ");
                surname = Console.ReadLine();
            }

            Console.WriteLine("Sinif secin:");
            for (int i = 0; i < classrooms.Count; i++)
                Console.WriteLine($"{i + 1}. {classrooms[i].Name} ({classrooms[i].Type})");

            int index = int.Parse(Console.ReadLine()) - 1;
            classrooms[index].AddStudent(new Student(name, surname));

            SaveData();
            Console.WriteLine("Telebe elave olundu!");
        }

        static void ShowAllStudents()
        {
            foreach (var c in classrooms)
                c.ShowStudents();
        }

        static void ShowClassroomStudents()
        {
            Console.Write("Sinif adı: ");
            string name = Console.ReadLine();
            var classroom = classrooms.Find(c => c.Name == name);
            if (classroom == null)
                throw new ClassroomNotFoundException("Sinif tapılmadı.");
            classroom.ShowStudents();
        }

        static void DeleteStudent()
        {
            Console.Write("Silinecek telebenin ID-si: ");
            int id = int.Parse(Console.ReadLine());

            foreach (var c in classrooms)
            {
                try
                {
                    c.Delete(id);
                    SaveData();
                    Console.WriteLine("Telebe silindi!");
                    return;
                }
                catch (StudentNotFoundException) { }
            }

            throw new StudentNotFoundException("Telebe tapılmadı.");
        }

        static void SaveData()
        {
            File.WriteAllText(filePath, JsonConvert.SerializeObject(classrooms, Formatting.Indented));
        }

        static void LoadData()
        {
            if (File.Exists(filePath))
                classrooms = JsonConvert.DeserializeObject<List<Classroom>>(File.ReadAllText(filePath)) ?? new List<Classroom>();
        }
    }
}
