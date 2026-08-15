using System;

namespace ExaminationManagementSystem
{
    public class Teacher : User
    {
        public Teacher(int id, string name, string email, string password) : base(id, name, email, password, UserRole.Teacher) {}

        public Exam CreateExam(int id, string name, DateTime createdAt, TimeSpan duration, int numberOfQuestions, double totalMarks, ExamType type, Subject subject)
        {
            return new Exam(id, name, createdAt, duration, numberOfQuestions, totalMarks, type, subject);
        }
        public string AddQuestion(Exam exam, Question question)
        {
            if (exam.Mode != ExamMode.Queued)
            {
                return "You cannot add questions after the exam has started.";
            }
            if (exam.Questions.Count >= exam.NumberOfQuestions)
            {
                return "This exam already has all required questions.";
            }
            exam.Questions.Add(question);
            return $"Question added successfully. Questions: {exam.Questions.Count}/{exam.NumberOfQuestions}";
        }
        public string StartExam(Exam exam)
        {
            return exam.Start();
        }
        public string EndExam(Exam exam)
        {
            return exam.Finish();
        }
    }
}