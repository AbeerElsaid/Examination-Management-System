using System.Collections.Generic;

namespace ExaminationManagementSystem
{
    public class Subject
    {
        public int Id { get; init; }
        public string Name { get; set; }
        public List<Student> RegisteredStudents { get; set; }
        public Exam? Exam { get; set; }
        public Subject(int id, string name)
        {
            Id = id;
            Name = name;
            RegisteredStudents = new List<Student>();
            Exam = null;
        }
        public string RegisterStudent(Student student)
        {
            if (RegisteredStudents.Contains(student))
            {
                return "Student is already registered in this subject.";
            }
            RegisteredStudents.Add(student);
            return $"Student {student.Name} registered successfully.";
        }
        public override string ToString()
        {
            return $"ID: {Id} - {Name}";
        }
    }
}