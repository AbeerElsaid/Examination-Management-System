using System;
using System.Collections.Generic;

namespace ExaminationManagementSystem
{
    public class Exam
    {
        public int Id { get; init; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public TimeSpan Duration { get; set; }
        public int NumberOfQuestions { get; set; }
        public double TotalMarks { get; set; }
        public ExamType Type { get; set; }
        public ExamMode Mode { get; set; }
        public Subject Subject { get; set; }
        public List<Question> Questions { get; set; }

        public Exam(int id, string name, DateTime createdAt, TimeSpan duration, int numberOfQuestions, double totalMarks, ExamType type, Subject subject)
        {
            Id = id;
            Name = name;
            CreatedAt = createdAt;
            Duration = duration;
            NumberOfQuestions = numberOfQuestions;
            TotalMarks = totalMarks;
            Type = type;
            Subject = subject;
            Mode = ExamMode.Queued;
            Questions = new List<Question>();
        }

        public string Start()
        {
            if (Mode != ExamMode.Queued)
            {
                return "This exam cannot be started.";
            }

            if (Questions.Count != NumberOfQuestions)
            {
                return $"You need {NumberOfQuestions} questions. Currently you have {Questions.Count}.";
            }
            double marks = GetQuestionsMarks();
            if (Math.Abs(marks - TotalMarks) > 0.001)
            {
                return $"Question marks total = {marks}, but exam total marks = {TotalMarks}.";
            }
            Mode = ExamMode.Starting;
            return $"Exam '{Name}' has started!";
        }
        public string Finish()
        {
            if (Mode != ExamMode.Starting)
            {
                return "Only a started exam can be finished.";
            }
            Mode = ExamMode.Finished;
            return $"Exam '{Name}' has ended.";
        }

        public double GetQuestionsMarks()
        {
            double total = 0;

            for (int i = 0; i < Questions.Count; i++)
            {
                total += Questions[i].Marks;
            }
            return total;
        }

        public override string ToString()
        {
            return $"ID: {Id}\nName: {Name}\nSubject: {Subject.Name}\nType: {Type}\nDuration: {Duration}\nQuestions: {Questions.Count}/{NumberOfQuestions}\nTotal Marks: {TotalMarks}\nMode: {Mode}";
        }
    }
}