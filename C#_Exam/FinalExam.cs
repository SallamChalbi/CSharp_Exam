using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam
{
    internal class FinalExam : Exam
    {
        public FinalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {
        }

        public override void CreateListOfQuestion()
        {
            Questions = new Question[NumberOfQuestions];

            for(int i = 0; i < Questions.Length; i++)
            {
                int choice = 0;
                do
                {
                    Console.Write("Enter Exam Type (1: MCQ , 2: True/False): ");
                } while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 2);

                if (choice == 1)
                    Questions[i] = new MCQ();
                else
                    Questions[i] = new TF();

                Questions[i].AddQuestion();
            }
        }

        public override void ShowExam()
        {
            int totalMarks = 0, grade = 0;
            foreach (var question in Questions)
            {
                Console.WriteLine(question);
                for(int i = 0; i < question.AnswerList.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {question.AnswerList[i]}");
                }
                Console.WriteLine("----------------------------------\n");

                int UserAnswer = 0;
                do
                {
                    Console.Write($"Your Answer (1 - {question.AnswerList.Length}): ");
                } while (!int.TryParse(Console.ReadLine(), out UserAnswer) || UserAnswer < 1 || UserAnswer > question.AnswerList.Length);

                question.UserAnswer = question.AnswerList[UserAnswer - 1];
                totalMarks += question.Mark;
                Console.Clear();
            }

            for(int i = 0; i < Questions.Length; i++)
            {
                //if (Questions[i].UserAnswer.AnswerID == Questions[i].CorrectAnswer.AnswerID)
                // or
                if (Questions[i].UserAnswer.CompareTo(Questions[i].CorrectAnswer) == 0)
                    grade += Questions[i].Mark;

                Console.WriteLine($"Question {i + 1}: {Questions[i].Body}");
                Console.WriteLine($"Your Answer: {Questions[i].UserAnswer.AnswerText}");
                Console.WriteLine($"Correct Answer: {Questions[i].CorrectAnswer.AnswerText}");
            }
            Console.WriteLine($"Your Grade is {grade}/{totalMarks}");
        }
    }
}
