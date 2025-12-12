using C_Project.Complete;
using C_Project.Exam;
using C_Project.questions;
using System;

namespace C_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject math = new Subject(153,"Mathematics");

            // 2️⃣ نجهز شوية أسئلة (Dummy Data)
            var qList = new QuestionList<Question>("exam_log.txt");

            // سؤال True/False
            var q1 = new TrueFalseQuestion("2 + 2 = 4 ?", "Math Basics",2,true);
            //q1.Answers.Add(new Answer("True", true));
            //q1.Answers.Add(new Answer("False", false));
            qList.Add(q1);

            // سؤال Choose One
            var q2 = new ChooseOneQuestion("What is 5 * 3 ?", "Multiplication", 3);
            q2.Answers.Add(new Answer("15", true));
            q2.Answers.Add(new Answer("10", false));
            q2.Answers.Add(new Answer("20", false));
            qList.Add(q2);

            // سؤال Choose All
            var q3 = new ChooseAllQuestion("Which are prime numbers?", "Prime Check", 5);
            q3.Answers.Add(new Answer("2", true));
            q3.Answers.Add(new Answer("3", true));
            q3.Answers.Add(new Answer("4", false));
            q3.Answers.Add(new Answer("5", true));
            qList.Add(q3);

            // 3️⃣ نطلب من اليوزر يختار نوع الامتحان
            Console.WriteLine("Select Exam Type:");
            Console.WriteLine("1 - Practice Exam");
            Console.WriteLine("2 - Final Exam");
            Console.Write("Enter choice: ");
            string choice = Console.ReadLine();

            Exam<Question> exam;

            if (choice == "1")
            {
                exam = new PracticeExam<Question>(TimeSpan.FromMinutes(30), math, qList);
            }
            else
            {
                exam = new FinalExam<Question>(TimeSpan.FromMinutes(60), math, qList);
            }

            // 4️⃣ نعرض الامتحان
            exam.ShowExam();

            Console.WriteLine("\n🎉 Exam Finished!");
        }
    }
}
