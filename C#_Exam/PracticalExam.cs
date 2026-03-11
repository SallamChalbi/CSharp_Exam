using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam
{
    internal class PracticalExam : Exam
    {
        public PracticalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {
        }
        public override void CreateListOfQuestion()
        {
            Questions = new Question[NumberOfQuestions];

            for (int i = 0; i < Questions.Length; i++)
            {
                Questions[i] = new MCQ();
                Questions[i].AddQuestion();
            }
        }

        public override void ShowExam()
        {
            foreach (var question in Questions)
            {
                Console.WriteLine(question);
                for (int i = 0; i < question.AnswerList.Length; i++)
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
                Console.Clear();
            }

            Console.WriteLine("Right Answers :");
            for (int i = 0; i < Questions.Length; i++)
                Console.WriteLine($"Correct Answer of Question {i + 1}: {Questions[i].CorrectAnswer.AnswerText}");
        }
    }
}
