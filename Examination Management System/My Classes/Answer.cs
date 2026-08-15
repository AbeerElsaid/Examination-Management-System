namespace ExaminationManagementSystem
{
    public class Answer
    {
        public int Id { get; init; }
        public string Text { get; set; }
        public bool IsCorrect { get; set; }

        public Answer(int id, string text, bool isCorrect)
        {
            Id = id;
            Text = text;
            IsCorrect = isCorrect;
        }

        public override string ToString()
        {
            return $"[{Id}] {Text}";
        }
    }
}