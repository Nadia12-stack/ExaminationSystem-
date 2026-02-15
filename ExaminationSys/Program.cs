using System;
using System.Collections.Generic;

namespace ExaminationSystem
{
    // ===== ANSWER CLASSES =====

    public class Answer
    {
        public string Value { get; set; }

        public Answer(string value)
        {
            Value = value;
        }

        public override bool Equals(object obj)
        {
            if (obj is Answer other)
                return Value == other.Value;
            return false;
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }
    }

    public class AnswerList : List<Answer>
    {
        public override bool Equals(object obj)
        {
            if (obj is AnswerList other)
            {
                if (Count != other.Count)
                    return false;
                for (int i = 0; i < Count; i++)
                {
                    if (!this[i].Equals(other[i]))
                        return false;
                }
                return true;
            }
            return false;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            foreach (var answer in this)
                hash = hash * 23 + answer.GetHashCode();
            return hash;
        }
    }

    // ===== QUESTION CLASSES =====

    public abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Marks { get; set; }
        public AnswerList CorrectAnswers { get; set; }

        public Question(string header, string body, int marks)
        {
            Header = header;
            Body = body;
            Marks = marks;
            CorrectAnswers = new AnswerList();
        }

        public abstract void DisplayQuestion();

        public virtual bool IsCorrect(AnswerList userAnswers)
        {
            return CorrectAnswers.Equals(userAnswers);
        }

        public override string ToString()
        {
            return $"[{Header}] {Body} (Marks: {Marks})";
        }

        public static void SetupSampleQuestions(PracticeExam practiceExam, FinalExam finalExam)
        {
            var tfQuestion1 = new TrueFalseQuestion(
                "OOP Concept",
                "C# is an object-oriented programming language.",
                5,
                true
            );

            var tfQuestion2 = new TrueFalseQuestion(
                "Data Types",
                "In C#, 'string' is a value type.",
                5,
                false
            );

            var chooseOneQuestion1 = new ChooseOneQuestion(
                "Access Modifiers",
                "Which access modifier makes a member accessible only within the same class?",
                10,
                new string[] { "public", "private", "protected", "internal" },
                1
            );

            var chooseOneQuestion2 = new ChooseOneQuestion(
                "Inheritance",
                "Which keyword is used to inherit from a class in C#?",
                10,
                new string[] { "extends", "implements", "inherits", ":" },
                3
            );

            var chooseAllQuestion1 = new ChooseAllQuestion(
                "C# Features",
                "Which of the following are features of C#? (Select all that apply)",
                15,
                new string[] {
                    "Garbage Collection",
                    "Multiple Inheritance of Classes",
                    "LINQ",
                    "Generics",
                    "Pointers (unsafe code)"
                },
                new int[] { 0, 2, 3, 4 }
            );

            practiceExam.Questions.Add(tfQuestion1);
            practiceExam.Questions.Add(chooseOneQuestion1);
            practiceExam.Questions.Add(chooseAllQuestion1);

            finalExam.Questions.Add(tfQuestion2);
            finalExam.Questions.Add(chooseOneQuestion2);
            finalExam.Questions.Add(chooseAllQuestion1);

            Console.WriteLine($"Sample questions have been loaded.");
        }
        // Doctor mode: add questions interactively
        public static void AddQuestionsFromUser(PracticeExam practiceExam, FinalExam finalExam)
        {
            Console.WriteLine("\n--- Doctor Mode: Add Questions ---");
            Console.WriteLine("How many questions do you want to add?");
            int numQuestions;
            while (!int.TryParse(Console.ReadLine(), out numQuestions) || numQuestions <= 0)
            {
                Console.Write("Please enter a valid positive number: ");
            }

            for (int i = 0; i < numQuestions; i++)
            {
                Console.WriteLine($"\nAdding Question {i + 1}:");
                Console.WriteLine("Select question type:");
                Console.WriteLine("1. True/False");
                Console.WriteLine("2. Choose One");
                Console.WriteLine("3. Choose All");
                Console.Write("Enter choice (1-3): ");
                string typeChoice = Console.ReadLine();

                Console.Write("Enter question header: ");
                string header = Console.ReadLine();
                Console.Write("Enter question body: ");
                string body = Console.ReadLine();
                Console.Write("Enter marks: ");
                int marks;
                while (!int.TryParse(Console.ReadLine(), out marks) || marks <= 0)
                {
                    Console.Write("Please enter a valid positive number for marks: ");
                }

                Question question = null;

                if (typeChoice == "1")
                {
                    Console.Write("Enter correct answer (true/false): ");
                    bool correct;
                    while (!bool.TryParse(Console.ReadLine(), out correct))
                    {
                        Console.Write("Please enter 'true' or 'false': ");
                    }
                    question = new TrueFalseQuestion(header, body, marks, correct);
                }
                else if (typeChoice == "2")
                {
                    Console.Write("How many options? ");
                    int optCount;
                    while (!int.TryParse(Console.ReadLine(), out optCount) || optCount < 2)
                    {
                        Console.Write("Please enter a valid number (at least 2): ");
                    }
                    string[] options = new string[optCount];
                    for (int j = 0; j < optCount; j++)
                    {
                        Console.Write($"Option {j + 1}: ");
                        options[j] = Console.ReadLine();
                    }
                    Console.Write("Enter correct option number (1-based): ");
                    int correctIndex;
                    while (!int.TryParse(Console.ReadLine(), out correctIndex) || correctIndex < 1 || correctIndex > optCount)
                    {
                        Console.Write($"Please enter a number between 1 and {optCount}: ");
                    }
                    question = new ChooseOneQuestion(header, body, marks, options, correctIndex - 1);
                }
                else if (typeChoice == "3")
                {
                    Console.Write("How many options? ");
                    int optCount;
                    while (!int.TryParse(Console.ReadLine(), out optCount) || optCount < 2)
                    {
                        Console.Write("Please enter a valid number (at least 2): ");
                    }
                    string[] options = new string[optCount];
                    for (int j = 0; j < optCount; j++)
                    {
                        Console.Write($"Option {j + 1}: ");
                        options[j] = Console.ReadLine();
                    }
                    Console.Write("Enter correct option numbers separated by comma (e.g. 1,3): ");
                    string[] correctIndicesStr = Console.ReadLine().Split(',');
                    List<int> correctIndices = new List<int>();
                    foreach (var str in correctIndicesStr)
                    {
                        int idx;
                        if (int.TryParse(str.Trim(), out idx) && idx >= 1 && idx <= optCount)
                        {
                            correctIndices.Add(idx - 1);
                        }
                        else
                        {
                            Console.WriteLine($"Invalid option number '{str}', skipping.");
                        }
                    }
                    question = new ChooseAllQuestion(header, body, marks, options, correctIndices.ToArray());
                }
                else
                {
                    Console.WriteLine("Invalid question type, skipping this question.");
                    continue;
                }

                // Add to both exams for demonstration, you can customize as needed
                practiceExam.Questions.Add(question);
                finalExam.Questions.Add(question);
            }

            Console.WriteLine("Questions added successfully.");
        }
    }

    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header, string body, int marks, bool correctAnswer)
            : base(header, body, marks)
        {
            CorrectAnswers.Add(new Answer(correctAnswer.ToString()));
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"\n--- TRUE/FALSE QUESTION ---");
            Console.WriteLine($"Header: {Header}");
            Console.WriteLine($"Question: {Body}");
            Console.WriteLine($"Marks: {Marks}");
            Console.WriteLine("Options: (T) True / (F) False");
        }
    }

    public class ChooseOneQuestion : Question
    {
        public string[] Options { get; set; }

        public ChooseOneQuestion(string header, string body, int marks, string[] options, int correctOptionIndex)
            : base(header, body, marks)
        {
            Options = options;
            CorrectAnswers.Add(new Answer(correctOptionIndex.ToString()));
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"\n--- CHOOSE ONE QUESTION ---");
            Console.WriteLine($"Header: {Header}");
            Console.WriteLine($"Question: {Body}");
            Console.WriteLine($"Marks: {Marks}");
            Console.WriteLine("Options:");
            for (int i = 0; i < Options.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {Options[i]}");
            }
        }
    }

    public class ChooseAllQuestion : Question
    {
        public string[] Options { get; set; }

        public ChooseAllQuestion(string header, string body, int marks, string[] options, int[] correctOptionIndices)
            : base(header, body, marks)
        {
            Options = options;
            foreach (int index in correctOptionIndices)
            {
                CorrectAnswers.Add(new Answer(index.ToString()));
            }
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"\n--- CHOOSE ALL QUESTION ---");
            Console.WriteLine($"Header: {Header}");
            Console.WriteLine($"Question: {Body}");
            Console.WriteLine($"Marks: {Marks}");
            Console.WriteLine("Options (Select all correct answers):");
            for (int i = 0; i < Options.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {Options[i]}");
            }
        }
    }

    // ===== QUESTION LIST CLASS =====

    public class QuestionList : List<Question>
    {
        public string ExamName { get; set; }
        public QuestionList(string examName)
        {
            ExamName = examName;
        }
    }

    // ===== SUBJECT CLASS =====

    public class Subject
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string Doctor { get; set; }
        public int CreditHours { get; set; }

        public Subject(string name, string code, string description, string doctor, int creditHours)
        {
            Name = name;
            Code = code;
            Description = description;
            Doctor = doctor;
            CreditHours = creditHours;
        }
    }

    // ===== EXAM CLASSES =====

    public abstract class Exam
    {
        public Subject Subject { get; set; }
        public int DurationMinutes { get; set; }
        public QuestionList Questions { get; set; }

        public Exam(Subject subject, int durationMinutes)
        {
            Subject = subject;
            DurationMinutes = durationMinutes;
            Questions = new QuestionList(subject.Name);
        }

        public abstract void ShowExam();
    }

    public class PracticeExam : Exam
    {
        public PracticeExam(Subject subject, int durationMinutes)
            : base(subject, durationMinutes)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine($"\n--- PRACTICE EXAM ---");
            Console.WriteLine($"Subject: {Subject.Name} ({Subject.Code})");
            Console.WriteLine($"Doctor: {Subject.Doctor}");
            Console.WriteLine($"Duration: {DurationMinutes} minutes");
            Console.WriteLine($"Questions:");

            int score = 0;
            foreach (var question in Questions)
            {
                question.DisplayQuestion();
                var userAnswers = GetUserAnswers(question);
                if (question.IsCorrect(userAnswers))
                {
                    Console.WriteLine("Correct!");
                    score += question.Marks;
                }
                else
                {
                    Console.WriteLine("Incorrect!");
                    Console.WriteLine("Correct Answer(s):");
                    foreach (var ans in question.CorrectAnswers)
                        Console.WriteLine(ans.Value);
                }
            }
            Console.WriteLine($"\nYour score: {score}");
        }

        private AnswerList GetUserAnswers(Question question)
        {
            var answers = new AnswerList();
            if (question is TrueFalseQuestion)
            {
                Console.Write("Enter your answer (true/false): ");
                string input = Console.ReadLine();
                answers.Add(new Answer(input.ToLower()));
            }
            else if (question is ChooseOneQuestion)
            {
                Console.Write("Enter option number: ");
                string input = Console.ReadLine();
                answers.Add(new Answer((int.Parse(input) - 1).ToString()));
            }
            else if (question is ChooseAllQuestion)
            {
                Console.Write("Enter option numbers separated by comma: ");
                string[] inputs = Console.ReadLine().Split(',');
                foreach (var inp in inputs)
                {
                    if (int.TryParse(inp.Trim(), out int idx))
                        answers.Add(new Answer((idx - 1).ToString()));
                }
            }
            return answers;
        }
    }

    public class FinalExam : Exam
    {
        public FinalExam(Subject subject, int durationMinutes)
            : base(subject, durationMinutes)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine($"\n--- FINAL EXAM ---");
            Console.WriteLine($"Subject: {Subject.Name} ({Subject.Code})");
            Console.WriteLine($"Doctor: {Subject.Doctor}");
            Console.WriteLine($"Duration: {DurationMinutes} minutes");
            Console.WriteLine($"Questions:");

            int score = 0;
            foreach (var question in Questions)
            {
                question.DisplayQuestion();
                var userAnswers = GetUserAnswers(question);
                if (question.IsCorrect(userAnswers))
                {
                    score += question.Marks;
                }
            }
            Console.WriteLine($"\nYour score: {score}");
            Console.WriteLine("Answers are not shown in Final Exam mode.");
        }

        private AnswerList GetUserAnswers(Question question)
        {
            var answers = new AnswerList();
            if (question is TrueFalseQuestion)
            {
                Console.Write("Enter your answer (true/false): ");
                string input = Console.ReadLine();
                answers.Add(new Answer(input.ToLower()));
            }
            else if (question is ChooseOneQuestion)
            {
                Console.Write("Enter option number: ");
                string input = Console.ReadLine();
                answers.Add(new Answer((int.Parse(input) - 1).ToString()));
            }
            else if (question is ChooseAllQuestion)
            {
                Console.Write("Enter option numbers separated by comma: ");
                string[] inputs = Console.ReadLine().Split(',');
                foreach (var inp in inputs)
                {
                    if (int.TryParse(inp.Trim(), out int idx))
                        answers.Add(new Answer((idx - 1).ToString()));
                }
            }
            return answers;
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("WELCOME TO THE EXAMINATION SYSTEM");
            Console.WriteLine("".PadRight(50, '='));

            // Mood selection
            Console.WriteLine("Please select the mode:");
            Console.WriteLine("1. Doctor mood (You create the questions)");
            Console.WriteLine("2. Student mood (System provides questions)");
            Console.Write("\nEnter your choice (1-2): ");
            string moodChoice = Console.ReadLine();

            Subject csharpSubject = new Subject(
                "C# Programming",
                "CS101",
                "Introduction to C# Programming Language",
                "Dr. Ahmed Hassan",
                4
            );

            PracticeExam practiceExam = new PracticeExam(csharpSubject, 30);
            FinalExam finalExam = new FinalExam(csharpSubject, 60);

            if (moodChoice == "1")
            {
                
                Question.AddQuestionsFromUser(practiceExam, finalExam);
            }
            else
            {
               
                Question.SetupSampleQuestions(practiceExam, finalExam);
            }

            while (true)
            {
                Console.WriteLine("\nPlease select the type of exam you want to take:");
                Console.WriteLine("1. Practice Exam (Shows answers after completion)");
                Console.WriteLine("2. Final Exam (No answers shown)");
                Console.WriteLine("3. Exit");
                Console.Write("\nEnter your choice (1-3): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\nStarting Practice Exam...");
                        practiceExam.ShowExam();
                        break;

                    case "2":
                        Console.WriteLine("\nStarting Final Exam...");
                        finalExam.ShowExam();
                        break;

                    case "3":
                        Console.WriteLine("\nThank you for using the Examination System!");
                        return;

                    default:
                        Console.WriteLine("\n Invalid choice! Please select 1, 2, or 3.");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
               
                Console.Clear();
            }
        }

       

    }
}