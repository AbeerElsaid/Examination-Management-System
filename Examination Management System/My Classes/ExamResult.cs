
namespace ExaminationManagementSystem
{
    public class ExamResult
    {
        public Exam Exam { get; set; }
        public ExamResultStatus Status { get; set; }
        public double Score { get; set; }

        public ExamResult(Exam exam, ExamResultStatus status, double score)
        {
            Exam = exam;
            Status = status;
            Score = score;
        }
    }
}