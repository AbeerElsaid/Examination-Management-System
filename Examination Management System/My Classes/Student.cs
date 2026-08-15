using System.Collections.Generic;

namespace ExaminationManagementSystem
{
    public class Student : User
    {
        public List<Subject> Subjects { get; set; }
        public List<Exam> TakenExams { get; set; }
        public List<ExamResult> Results { get; set; }

        public List<string> Notifications { get; set; }

        public Student(int id, string name, string email, string password) : base(id, name, email, password, UserRole.Student)
        {
            Subjects = new List<Subject>();
            TakenExams = new List<Exam>();
            Results = new List<ExamResult>();
            Notifications = new List<string>();
        }

        public string RegisterSubject(Subject subject)
        {
            if (Subjects.Contains(subject))
            {
                return "You are already registered in this subject.";
            }
            Subjects.Add(subject);
            return subject.RegisterStudent(this);
        }
        public bool IsEnrolledIn(Subject subject)
        {
            return Subjects.Contains(subject);
        }
        public void AddNotification(string message)
        {
            Notifications.Add(message);
        }
        public void RemoveNotificationsForExam(Exam exam)
        {
            for (int i = Notifications.Count - 1; i >= 0; i--)
            {
                if (Notifications[i].Contains(exam.Name))
                {
                    Notifications.RemoveAt(i);
                }
            }
        }
        public string ShowNotifications()
        {
            string result = "\n========== Notifications ==========\n";
            if (Notifications.Count == 0)
            {
                result += "No notifications.\n";
                return result;
            }
            for (int i = 0; i < Notifications.Count; i++)
            {
                result += $"{i + 1}. {Notifications[i]}\n";
            }
            return result;
        }

        public ExamResult? GetExamResult(Exam exam)
        {
            for (int i = 0; i < Results.Count; i++)
            {
                if (Results[i].Exam == exam)
                {
                    return Results[i];
                }
            }
            return null;
        }
        public void AddExamResult(Exam exam, ExamResultStatus status, double score)
        {
            ExamResult? existing = GetExamResult(exam);

            if (existing != null)
            {
                existing.Status = status;
                existing.Score = score;
                return;
            }
            Results.Add(new ExamResult(exam, status, score));
        }
        public bool CanTakeExam(Exam exam)
        {
            if (!IsEnrolledIn(exam.Subject))
            {
                return false;
            }
            if (exam.Mode != ExamMode.Starting)
            {
                return false;
            }
            if (GetExamResult(exam) != null)
            {
                return false;
            }
            return true;
        }
        public string ViewResults()
        {
            string result = $"\n========== Results for {Name} ==========\n";
            if (Results.Count == 0)
            {
                result += "No exam results yet.\n";
                return result;
            }
            for (int i = 0; i < Results.Count; i++)
            {
                ExamResult examResult = Results[i];

                result += $"Exam: {examResult.Exam.Name}\nSubject: {examResult.Exam.Subject.Name}\nStatus: {examResult.Status}\nScore: {examResult.Score}/{examResult.Exam.TotalMarks}\n------------------------------------------\n";
            }
            return result;
        }
    }
}