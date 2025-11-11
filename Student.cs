namespace ClassroomApp
{
    class Student
    {
        private static int counter = 1;
        public int Id { get; private set; }
        public string Name { get; set; }
        public string Surname { get; set; }

        public Student(string name, string surname)
        {
            Id = counter++;
            Name = name;
            Surname = surname;
        }
    }
}
