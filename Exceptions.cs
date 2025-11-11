using System;

namespace ClassroomApp
{
    class StudentNotFoundException : Exception
    {
        public StudentNotFoundException(string msg) : base(msg) { }
    }

    class ClassroomNotFoundException : Exception
    {
        public ClassroomNotFoundException(string msg) : base(msg) { }
    }
}
