using System.Collections.Generic;

namespace ExaminationManagementSystem
{
    public class Question
    {
        public int Id { get; init; }
        public string Header { get; set; }
        public string Body { get; set; }
        public double Marks { get; set; }
        public QuestionType Type { get; set; }
        public List<Answer> Answers { get; set; }

        public Question(int id, string header, string body, double marks, QuestionType type)
        {
            Id = id;
            Header = header;
            Body = body;
            Marks = marks;
            Type = type;
            Answers = new List<Answer>();
        }

        public string Display()
        {
            string result = $"Question ID: {Id}\n[{Type}] {Header}\nQ: {Body} ({Marks} Marks)\n";

            for (int i = 0; i < Answers.Count; i++)
            {
                result += $"   {Answers[i].Id}- {Answers[i].Text}\n";
            }
            return result;
        }

        public string DisplayCorrectAnswers()
        {
            string result = "";
            for (int i = 0; i < Answers.Count; i++)
            {
                if (Answers[i].IsCorrect)
                {
                    result += $"   -> {Answers[i].Id}- {Answers[i].Text}\n";
                }
            }
            return result;
        }

        public Answer? GetAnswerById(int id)
        {
            for (int i = 0; i < Answers.Count; i++)
            {
                if (Answers[i].Id == id)
                {
                    return Answers[i];
                }
            }
            return null;
        }
    }
}