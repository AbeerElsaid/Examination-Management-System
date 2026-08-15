using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace ExaminationManagementSystem
{
    internal class Program
    {
        private static AuthenticationService Auth = new AuthenticationService();
        private static List<Subject> Subjects = new List<Subject>();
        private static List<Exam> Exams = new List<Exam>();

        static void ShowMainMenu()
        {
            Console.WriteLine("============= Main Menu =============");
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");
            Console.Write("Choice: ");
        }
        // _________________________________________________________________________________________________

        static void RegisterUser()
        {
            Console.WriteLine("============= Register =============");
            Console.Write("Enter User ID: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            Console.Write("Enter Name: ");
            string name = Console.ReadLine()!;
            Console.Write("Enter Email: ");
            string email = Console.ReadLine()!;
            Console.Write("Enter Password: ");
            string password = Console.ReadLine()!;
            Console.WriteLine("1. Student\n2. Teacher");
            Console.Write("Choose Role: ");
            string role = Console.ReadLine()!;
            User? user = null;
            if (role == "1") { user = new Student(id, name, email, password); }
            else if (role == "2") { user = new Teacher(id, name, email, password); }
            else
            {
                Console.WriteLine("Invalid role.\n");
                return;
            }
            try
            {
                Console.WriteLine(Auth.Register(user) + "\n");
            }
            catch (AuthenticationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n");
            }
        }
        // _________________________________________________________________________________________________


        static User? LoginUser()
        {
            Console.WriteLine("============= Login ===============");
            Console.Write("Email: ");
            string email = Console.ReadLine()!;
            Console.Write("Password: ");
            string password = Console.ReadLine()!;
            try
            {
                User user = Auth.Login(email, password);
                Console.WriteLine($"Welcome, {user.Name}!");
                Console.WriteLine($"Role: {user.Role}\n");
                return user;
            }
            catch (AuthenticationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}\n");
                return null;
            }
        }

        // _________________________________________________________________________________________________

        static void TeacherMenu(Teacher teacher)
        {
            bool loggedIn = true;
            while (loggedIn)
            {
                Console.WriteLine($"===== Teacher Menu ({teacher.Name}) =====");
                Console.WriteLine("1. Create Subject");
                Console.WriteLine("2. Create Exam");
                Console.WriteLine("3. Add Question");
                Console.WriteLine("4. Start Exam");
                Console.WriteLine("5. End Exam");
                Console.WriteLine("6. Show All Subjects");
                Console.WriteLine("7. Show All Exams");
                Console.WriteLine("8. Show Exam Students");
                Console.WriteLine("9. Logout");
                Console.Write("Choice: ");
                string choice = Console.ReadLine()!;
                Console.WriteLine();
                switch (choice)
                {
                    case "1": CreateSubject(); break;
                    case "2": CreateExam(teacher); break;
                    case "3": AddQuestionToExam(teacher); break;
                    case "4": StartExam(teacher); break;
                    case "5": EndExam(teacher); break;
                    case "6": ShowAllSubjects(); break;
                    case "7": ShowAllExams(); break;
                    case "8": ShowExamStudents(); break;
                    case "9":
                        loggedIn = false;
                        Console.WriteLine("Logged out.\n");
                        break;
                    default:
                        Console.WriteLine("Invalid choice.\n");
                        break;
                }
            }
        }

        // _________________________________________________________________________________________________

        static void StudentMenu(Student student)
        {
            bool loggedIn = true;
            while (loggedIn)
            {
                Console.WriteLine($"===== Student Menu ({student.Name}) =====");
                Console.WriteLine("1. Register in Subject");
                Console.WriteLine("2. View My Subjects");
                Console.WriteLine("3. View Available Exams");
                Console.WriteLine("4. Take Exam");
                Console.WriteLine("5. View Notifications");
                Console.WriteLine("6. View Results");
                Console.WriteLine("7. Logout");
                Console.Write("Choice: ");
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();
                switch (choice)
                {
                    case "1": RegisterStudentInSubject(student); break;
                    case "2": ShowStudentSubjects(student); break;
                    case "3": ShowAvailableExams(student); break;
                    case "4": TakeExam(student); break;
                    case "5": Console.WriteLine(student.ShowNotifications()); break;
                    case "6": Console.WriteLine(student.ViewResults()); break;
                    case "7":
                        loggedIn = false;
                        Console.WriteLine("Logged out.\n");
                        break;
                    default:
                        Console.WriteLine("Invalid choice.\n");
                        break;
                }
            }
        }

        // _________________________________________________________________________________________________

        static void CreateSubject()  // in Teacher Menu
        {
            Console.WriteLine("========== Create Subject ==========");
            int id;
            Console.Write("Enter Subject ID: ");
            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            Console.Write("Subject Name: ");
            string name = Console.ReadLine()!;
            for (int i = 0; i < Subjects.Count; i++)
            {
                if (Subjects[i].Id == id)
                {
                    Console.WriteLine("Subject ID already exists.\n");
                    return;
                }
            }
            Subject subject = new Subject(id, name);
            Subjects.Add(subject);
            Console.WriteLine("Subject created successfully.\n");
        }

        // _________________________________________________________________________________________________

        static void CreateExam(Teacher teacher)  // in Teacher Menu
        {
            Console.WriteLine("========== Create Exam ==========");
            if (Subjects.Count == 0)
            {
                Console.WriteLine("No subjects available.\n");
                return;
            }
            ShowAllSubjects();
            int subjectId;
            Console.Write("Enter Subject ID: ");
            while (!int.TryParse(Console.ReadLine(), out subjectId))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            Subject? subject = FindSubject(subjectId);
            if (subject == null)
            {
                Console.WriteLine("Subject not found.\n");
                return;
            }
            if (subject.Exam != null && subject.Exam.Mode != ExamMode.Finished)
            {
                Console.WriteLine("This subject already has an active exam.\n");
                return;
            }
            int examId;
            Console.Write("Enter Exam ID: ");
            while (!int.TryParse(Console.ReadLine(), out examId))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            for (int i = 0; i < Exams.Count; i++)
            {
                if (Exams[i].Id == examId)
                {
                    Console.WriteLine("Exam ID already exists.\n");
                    return;
                }
            }
            Console.Write("Exam Name: ");
            string examName = Console.ReadLine()!;
            int minutes;
            Console.Write("Exam Duration (minutes): ");
            while (!int.TryParse(Console.ReadLine(), out minutes))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            if (minutes <= 0)
            {
                Console.WriteLine("Duration must be greater than 0.\n");
                return;
            }
            int numberOfQuestions;
            Console.Write("Number of Questions: ");
            while (!int.TryParse(Console.ReadLine(), out numberOfQuestions))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            if (numberOfQuestions <= 0)
            {
                Console.WriteLine("Number of questions must be greater than 0.\n");
                return;
            }
            Console.WriteLine("\n1. Practice Exam\n2. Final Exam");
            int type;
            Console.Write("Exam Type: ");
            while (!int.TryParse(Console.ReadLine(), out type))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            if (type != 1 && type != 2)
            {
                Console.WriteLine("Invalid exam type.\n");
                return;
            }
            double totalMarks;
            Console.Write("Total Marks: ");
            while (!double.TryParse(Console.ReadLine(), out totalMarks))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            if (totalMarks <= 0)
            {
                Console.WriteLine("Total marks must be greater than 0.\n");
                return;
            }
            ExamType examType = (type == 1) ? ExamType.Practice : ExamType.Final;
            Exam exam = teacher.CreateExam(examId, examName, DateTime.Now, TimeSpan.FromMinutes(minutes), numberOfQuestions, totalMarks, examType, subject);
            Exams.Add(exam);
            subject.Exam = exam;
            Console.WriteLine("\nExam created successfully!\n");
        }

        // _________________________________________________________________________________________________

        static void AddQuestionToExam(Teacher teacher) // in Teacher Menu
        {
            Console.WriteLine("========== Add Question ==========");
            if (Exams.Count == 0)
            {
                Console.WriteLine("No exams available.\n");
                return;
            }
            ShowAllExams();
            int examId;
            Console.Write("Enter Exam ID: ");
            while (!int.TryParse(Console.ReadLine(), out examId))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            Exam? exam = FindExam(examId);
            if (exam == null)
            {
                Console.WriteLine("Exam not found.\n");
                return;
            }
            if (exam.Mode != ExamMode.Queued)
            {
                Console.WriteLine("You cannot add questions after the exam starts.\n");
                return;
            }
            if (exam.Questions.Count >= exam.NumberOfQuestions)
            {
                Console.WriteLine("This exam already has all required questions.\n");
                return;
            }
            int questionId = exam.Questions.Count + 1;
            Console.WriteLine("\n1. True / False\n2. Choose One\n3. Choose All");
            int type;
            Console.Write("Question Type: ");
            while (!int.TryParse(Console.ReadLine(), out type))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            if (type < 1 || type > 3)
            {
                Console.WriteLine("Invalid question type.\n");
                return;
            }
            Console.Write("Header: ");
            string header = Console.ReadLine()!;
            Console.Write("Body: ");
            string body = Console.ReadLine()!;
            double marks;
            Console.Write("Marks: ");
            while (!double.TryParse(Console.ReadLine(), out marks))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            if (marks <= 0)
            {
                Console.WriteLine("Marks must be greater than 0.\n");
                return;
            }
            QuestionType questionType;
            if (type == 1) { questionType = QuestionType.TrueFalse; }
            else if (type == 2) { questionType = QuestionType.ChooseOne; }
            else { questionType = QuestionType.ChooseAll; }
            Question question = new Question(questionId, header, body, marks, questionType);

            if (questionType == QuestionType.TrueFalse)
            {
                Console.WriteLine("1. True\n2. False");
                int correctId;
                Console.Write("Enter Correct Answer ID: ");
                while (!int.TryParse(Console.ReadLine(), out correctId) || (correctId != 1 && correctId != 2))
                {
                    Console.WriteLine("Please enter a valid number.");
                }
                question.Answers.Add(new Answer(1, "True", correctId == 1));
                question.Answers.Add(new Answer(2, "False", correctId == 2));
            }
            else if (questionType == QuestionType.ChooseOne)
            {
                int numberOfAnswers;
                Console.Write("How many choices: ");
                while (!int.TryParse(Console.ReadLine(), out numberOfAnswers) || numberOfAnswers < 2 || numberOfAnswers > 5)
                {
                    Console.WriteLine("Please enter a valid number (To 2 From 5).");
                }
                for (int i = 0; i < numberOfAnswers; i++)
                {
                    int answerId = i + 1;
                    Console.Write($"Choice {i + 1}: ");
                    string text = Console.ReadLine()!;
                    question.Answers.Add(new Answer(answerId, text, false));
                }
                int correctId;
                Console.Write("Enter Correct Choice ID: ");
                while (!int.TryParse(Console.ReadLine(), out correctId))
                {
                    Console.WriteLine("Please enter a valid number.");
                }
                Answer? correct = question.GetAnswerById(correctId);
                if (correct == null)
                {
                    Console.WriteLine("Invalid correct choice ID.\n");
                    return;
                }
                correct.IsCorrect = true;
            }
            else
            {
                int numberOfAnswers;
                Console.Write("How many choices: ");
                while (!int.TryParse(Console.ReadLine(), out numberOfAnswers) || numberOfAnswers < 2 || numberOfAnswers > 6)
                {
                    Console.WriteLine("Please enter a valid number (To 2 From 6).");
                }
                for (int i = 0; i < numberOfAnswers; i++)
                {
                    int answerId = i + 1;
                    Console.Write($"Choice {i + 1}: ");
                    string text = Console.ReadLine()!;
                    question.Answers.Add(new Answer(answerId, text, false));
                }
                Console.WriteLine("Enter all correct IDs separated by comma.");
                Console.Write("Correct IDs: ");
                string correctIds = Console.ReadLine()!;
                string[] ids = correctIds.Split(',');
                bool foundCorrect = false;
                for (int i = 0; i < ids.Length; i++)
                {
                    if (int.TryParse(ids[i].Trim(), out int id))
                    {
                        Answer? correct = question.GetAnswerById(id);
                        if (correct != null)
                        {
                            correct.IsCorrect = true;
                            foundCorrect = true;
                        }
                    }
                }
                if (!foundCorrect)
                {
                    Console.WriteLine("No valid correct answer selected.\n");
                    return;
                }
            }
            Console.WriteLine(teacher.AddQuestion(exam, question));
            LogQuestion(exam, question);
            Console.WriteLine();
        }

        // _________________________________________________________________________________________________

        static void LogQuestion(Exam exam, Question question)  // in an AddQuestionToExam
        {
            string filePath = $"Exam_{exam.Id}_Questions.txt";
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath, true))
                {
                    writer.WriteLine("==========================================");
                    writer.WriteLine($"Question ID: {question.Id}");
                    writer.WriteLine($"Header: {question.Header}");
                    writer.WriteLine($"Body: {question.Body}");
                    writer.WriteLine($"Marks: {question.Marks}");
                    writer.WriteLine($"Type: {question.Type}");
                    writer.WriteLine("Choices:");
                    for (int i = 0; i < question.Answers.Count; i++)
                    {
                        writer.WriteLine($"   - {question.Answers[i]}");
                    }
                    writer.WriteLine("Correct Answers:");
                    writer.WriteLine(question.DisplayCorrectAnswers());
                    writer.WriteLine($"Logged At: {DateTime.Now}");
                    writer.WriteLine();
                }
            }
            catch
            {
                Console.WriteLine("Warning: Question could not be saved to file.");
            }
        }

        // _________________________________________________________________________________________________

        static void StartExam(Teacher teacher) // in Teacher Menu
        {
            Console.WriteLine("========== Start Exam ==========");
            if (Exams.Count == 0)
            {
                Console.WriteLine("No exams available.\n");
                return;
            }
            ShowAllExams();
            int examId;
            Console.Write("Enter Exam ID: ");
            while (!int.TryParse(Console.ReadLine(), out examId))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            Exam? exam = FindExam(examId);
            if (exam == null)
            {
                Console.WriteLine("Exam not found.\n");
                return;
            }
            string result = teacher.StartExam(exam);
            Console.WriteLine(result);
            if (exam.Mode == ExamMode.Starting) { NotifyStudents(exam); }
            Console.WriteLine();
        }

        // _________________________________________________________________________________________________

        static void NotifyStudents(Exam exam) // in a StartExam
        {
            if (exam.Subject.RegisteredStudents.Count == 0)
            {
                Console.WriteLine("No students are registered in this subject.");
                return;
            }
            for (int i = 0; i < exam.Subject.RegisteredStudents.Count; i++)
            {
                Student student = exam.Subject.RegisteredStudents[i];
                student.AddNotification($"Exam '{exam.Name}' for subject '{exam.Subject.Name}' has started.");
            }
            Console.WriteLine("Registered students were notified.");
        }

        // _________________________________________________________________________________________________


        static void EndExam(Teacher teacher)  // in Teacher Menu
        {
            Console.WriteLine("========== End Exam ==========");
            if (Exams.Count == 0)
            {
                Console.WriteLine("No exams available.\n");
                return;
            }
            ShowAllExams();
            int examId;
            Console.Write("Enter Exam ID: ");
            while (!int.TryParse(Console.ReadLine(), out examId))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            Exam? exam = FindExam(examId);
            if (exam == null)
            {
                Console.WriteLine("Exam not found.\n");
                return;
            }
            string result = teacher.EndExam(exam);
            Console.WriteLine(result);
            if (exam.Mode == ExamMode.Finished)
            {
                for (int i = 0; i < exam.Subject.RegisteredStudents.Count; i++)
                {
                    Student student = exam.Subject.RegisteredStudents[i];
                    student.RemoveNotificationsForExam(exam);
                    ExamResult? examResult = student.GetExamResult(exam);
                    if (examResult == null)
                    {
                        student.AddExamResult(exam, ExamResultStatus.NotTaken, 0);
                        student.AddNotification($"Exam '{exam.Name}' for '{exam.Subject.Name}' has ended and you did not take the exam.");
                    }
                }
            }
            Console.WriteLine();
        }

        // _________________________________________________________________________________________________

        static void ShowAllExams()   // in Teacher Menu
        {
            Console.WriteLine("========== Exams ==========");
            if (Exams.Count == 0)
            {
                Console.WriteLine("No exams available.\n");
                return;
            }
            for (int i = 0; i < Exams.Count; i++)
            {
                Exam exam = Exams[i];
                Console.WriteLine($"Exam ID: {exam.Id}");
                Console.WriteLine($"Name: {exam.Name}");
                Console.WriteLine($"Subject: {exam.Subject.Name}");
                Console.WriteLine($"Type: {exam.Type}");
                Console.WriteLine($"Duration: {exam.Duration}");
                Console.WriteLine($"Questions: {exam.Questions.Count}/{exam.NumberOfQuestions}");
                Console.WriteLine($"Total Marks: {exam.TotalMarks}");
                Console.WriteLine($"Registered Students: {exam.Subject.RegisteredStudents.Count}");
                Console.WriteLine($"Mode: {exam.Mode}");
                Console.WriteLine("------------------------------------------");
            }
            Console.WriteLine();
        }

        // _________________________________________________________________________________________________


        static void ShowExamStudents()  // in Teacher Menu
        {
            Console.WriteLine("========== Exam Students ==========");
            if (Exams.Count == 0)
            {
                Console.WriteLine("No exams available.\n");
                return;
            }
            ShowAllExams();
            int examId;
            Console.Write("Enter Exam ID: ");
            while (!int.TryParse(Console.ReadLine(), out examId))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            Exam? exam = FindExam(examId);
            if (exam == null)
            {
                Console.WriteLine("Exam not found.\n");
                return;
            }
            if (exam.Subject.RegisteredStudents.Count == 0)
            {
                Console.WriteLine("No students registered.\n");
                return;
            }
            for (int i = 0; i < exam.Subject.RegisteredStudents.Count; i++)
            {
                Student student = exam.Subject.RegisteredStudents[i];
                ExamResult? result = student.GetExamResult(exam);
                Console.WriteLine($"Student: {student.Name}");
                if (result == null) { Console.WriteLine("Status: Not Taken Yet"); }
                else
                {
                    Console.WriteLine($"Status: {result.Status}");
                    Console.WriteLine($"Score: {result.Score}/{exam.TotalMarks}");
                }
                Console.WriteLine("------------------------------------------");
            }
            Console.WriteLine();
        }

        // _________________________________________________________________________________________________

        static void RegisterStudentInSubject(Student student) // in Student Menu
        {
            Console.WriteLine("========== Register in Subject ==========");
            if (Subjects.Count == 0)
            {
                Console.WriteLine("No subjects available.\n");
                return;
            }
            ShowAllSubjects();
            int subjectId;
            Console.Write("Enter Subject ID: ");
            while (!int.TryParse(Console.ReadLine(), out subjectId))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            Subject? subject = FindSubject(subjectId);
            if (subject == null)
            {
                Console.WriteLine("Subject not found.\n");
                return;
            }
            if (student.IsEnrolledIn(subject))
            {
                Console.WriteLine("You are already registered.\n");
                return;
            }
            Console.WriteLine(student.RegisterSubject(subject));
            if (subject.Exam != null)
            {
                if (subject.Exam.Mode == ExamMode.Starting)
                {
                    student.AddNotification($"Exam '{subject.Exam.Name}' for '{subject.Name}' is already started.");
                }
                else if (subject.Exam.Mode == ExamMode.Finished)
                {
                    student.AddNotification($"Exam '{subject.Exam.Name}' for '{subject.Name}' has already ended.");
                }
            }
            Console.WriteLine();
        }

        // _________________________________________________________________________________________________

        static void ShowStudentSubjects(Student student)  // in Student Menu
        {
            Console.WriteLine("========== My Subjects ==========");
            if (student.Subjects.Count == 0)
            {
                Console.WriteLine("You are not registered in any subject.\n");
                return;
            }
            for (int i = 0; i < student.Subjects.Count; i++)
            {
                Subject subject = student.Subjects[i];
                Console.WriteLine($"ID: {subject.Id} - {subject.Name}");
                if (subject.Exam == null) { Console.WriteLine("Exam: No exam created yet."); }
                else
                {
                    Console.WriteLine($"Exam: {subject.Exam.Name}");
                    Console.WriteLine($"Mode: {subject.Exam.Mode}");
                }
                Console.WriteLine();
            }
        }

        // _________________________________________________________________________________________________

        static void ShowAvailableExams(Student student)  // in Student Menu
        {
            Console.WriteLine("========== Available Exams ==========");
            bool found = false;
            for (int i = 0; i < student.Subjects.Count; i++)
            {
                Subject subject = student.Subjects[i];
                if (subject.Exam != null)
                {
                    Exam exam = subject.Exam;
                    Console.WriteLine($"Exam ID: {exam.Id}");
                    Console.WriteLine($"Exam: {exam.Name}");
                    Console.WriteLine($"Subject: {subject.Name}");
                    Console.WriteLine($"Type: {exam.Type}");
                    Console.WriteLine($"Mode: {exam.Mode}");
                    Console.WriteLine($"Duration: {exam.Duration}");
                    Console.WriteLine($"Questions: {exam.Questions.Count}/{exam.NumberOfQuestions}");
                    Console.WriteLine("------------------------------------------");
                    found = true;
                }
            }
            if (!found) { Console.WriteLine("No exams available."); }
            Console.WriteLine();
        }

        // _________________________________________________________________________________________________

        static void TakeExam(Student student)  // in Student Menu
        {
            Console.WriteLine("========== Take Exam ==========");
            List<Exam> availableExams = new List<Exam>();
            for (int i = 0; i < student.Subjects.Count; i++)
            {
                Subject subject = student.Subjects[i];
                if (subject.Exam != null && subject.Exam.Mode == ExamMode.Starting && student.GetExamResult(subject.Exam) == null)
                {
                    availableExams.Add(subject.Exam);
                }
            }
            if (availableExams.Count == 0)
            {
                Console.WriteLine("No started exams available.\n");
                return;
            }
            for (int i = 0; i < availableExams.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableExams[i].Name} - {availableExams[i].Subject.Name}");
            }
            int number;
            Console.Write("Enter Exam Number: ");
            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            if (number <= 0 || number > availableExams.Count)
            {
                Console.WriteLine("Invalid exam number.\n");
                return;
            }
            Exam exam = availableExams[number - 1];
            if (!student.CanTakeExam(exam))
            {
                Console.WriteLine("You cannot take this exam.\n");
                return;
            }
            student.RemoveNotificationsForExam(exam);
            Console.WriteLine($"You are starting: {exam.Name}");
            Console.WriteLine($"Time Allowed: {exam.Duration}");
            Console.WriteLine("The timer starts NOW.\n");
            DateTime startTime = DateTime.Now;
            bool timeExpired;
            double score = SolveExam(exam, startTime, out timeExpired);
            student.TakenExams.Add(exam);
            student.AddExamResult(exam, ExamResultStatus.Examined, score);
            if (timeExpired)
            {
                Console.WriteLine("\n==========================================");
                Console.WriteLine("TIME IS OVER!");
                Console.WriteLine("Your exam was submitted automatically.");
                Console.WriteLine("==========================================");
            }
            else
            {
                Console.WriteLine("\nExam submitted successfully!");
            }
            Console.WriteLine($"Your Score: {score}/{exam.TotalMarks}");
            Console.WriteLine();
        }

        // _________________________________________________________________________________________________

        static double SolveExam(Exam exam, DateTime startTime, out bool timeExpired)  // in a TakeExam
        {
            double score = 0;
            timeExpired = false;
            for (int i = 0; i < exam.Questions.Count; i++)
            {
                TimeSpan remaining = exam.Duration - (DateTime.Now - startTime);
                if (remaining <= TimeSpan.Zero)
                {
                    timeExpired = true;
                    break;
                }
                Question question = exam.Questions[i];
                Console.WriteLine("==========================================");
                Console.WriteLine($"Question {i + 1} of {exam.Questions.Count}");
                Console.WriteLine();
                Console.WriteLine(question.Display());
                string? input = ReadTimedAnswer("Your Answer: ", startTime, exam.Duration);
                if (input == null)
                {
                    timeExpired = true;
                    break;
                }
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Answer cannot be empty.");
                    i--;
                    continue;
                }
                bool correct = CheckAnswer(question, input);
                if (correct)
                {
                    score += question.Marks;
                    Console.WriteLine("Correct!");
                    Console.WriteLine($"+{question.Marks} Marks");
                }
                else
                {
                    Console.WriteLine("Wrong answer.");
                }
                Console.WriteLine();
            }
            return score;
        }

        // _________________________________________________________________________________________________

        static string? ReadTimedAnswer(string prompt, DateTime startTime, TimeSpan duration)
        {
            TimeSpan remaining = duration - (DateTime.Now - startTime);

            if (remaining <= TimeSpan.Zero)
            {
                Console.WriteLine("Time is over!");
                return null;
            }

            Console.Write($"Time Remaining: {remaining:mm\\:ss} | {prompt}");

            string input = Console.ReadLine()!;

            remaining = duration - (DateTime.Now - startTime);

            if (remaining <= TimeSpan.Zero)
            {
                Console.WriteLine("Time is over!");
                return null;
            }

            return input.Trim();
        }

        // _________________________________________________________________________________________________

        static bool CheckAnswer(Question question, string input)
        {
            if (question.Type == QuestionType.TrueFalse)
            {
                if (!int.TryParse(input, out int id)) return false;
                Answer? answer = question.GetAnswerById(id);
                return answer != null && answer.IsCorrect;
            }
            if (question.Type == QuestionType.ChooseOne)
            {
                if (!int.TryParse(input, out int id)) return false;
                Answer? answer = question.GetAnswerById(id);
                return answer != null && answer.IsCorrect;
            }
            string[] values = input.Split(',');
            List<int> selectedIds = new List<int>();
            for (int i = 0; i < values.Length; i++)
            {
                if (!int.TryParse(values[i].Trim(), out int id)) return false;
                if (!selectedIds.Contains(id)) selectedIds.Add(id);
            }
            List<int> correctIds = new List<int>();
            for (int i = 0; i < question.Answers.Count; i++)
            {
                if (question.Answers[i].IsCorrect) correctIds.Add(question.Answers[i].Id);
            }
            if (selectedIds.Count != correctIds.Count) return false;
            for (int i = 0; i < correctIds.Count; i++)
            {
                if (!selectedIds.Contains(correctIds[i])) return false;
            }
            return true;
        }
        // _________________________________________________________________________________________________

        static void ShowAllSubjects()
        {
            Console.WriteLine("\n========== Subjects ==========");
            if (Subjects.Count == 0)
            {
                Console.WriteLine("No subjects available.\n");
                return;
            }
            for (int i = 0; i < Subjects.Count; i++)
            {
                Console.WriteLine($"ID: {Subjects[i].Id} - {Subjects[i].Name}");
            }
            Console.WriteLine();
        }


        static Subject? FindSubject(int id)
        {
            for (int i = 0; i < Subjects.Count; i++)
            {
                if (Subjects[i].Id == id) return Subjects[i];
            }
            return null;
        }
        // _________________________________________________________________________________________________

        static Exam? FindExam(int id)
        {
            for (int i = 0; i < Exams.Count; i++)
            {
                if (Exams[i].Id == id) return Exams[i];
            }
            return null;
        }
        // _________________________________________________________________________________________________

        static void Main(string[] args)
        {
            Console.WriteLine("============================================");
            Console.WriteLine("       Examination Management System");
            Console.WriteLine("============================================");
            bool running = true;
            while (running)
            {
                ShowMainMenu();
                string choice = Console.ReadLine()!;
                Console.WriteLine();
                if (choice == "1") { RegisterUser(); }
                else if (choice == "2")
                {
                    User? user = LoginUser();
                    if (user is Teacher) { TeacherMenu((Teacher)user); }
                    else if (user is Student)
                    {
                        Student student = (Student)user;
                        Console.WriteLine(student.ShowNotifications());
                        StudentMenu(student);
                    }
                }
                else if (choice == "3")
                {
                    running = false;
                    Console.WriteLine("Goodbye!");
                }
                else
                {
                    Console.WriteLine("Invalid choice.\n");
                }
            }
        }
    }
}