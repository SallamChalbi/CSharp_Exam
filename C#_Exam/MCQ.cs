using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam
{
    internal class MCQ : Question
    {
        public override string Header { get { return "Choose one answer"; } }

        //public MCQ(string body, int mark, List<Answer> answerList, Answer correctAnswer, Answer userAnswer) : base(body, mark, answerList, correctAnswer, userAnswer)
        //{
        //}

        public override void AddQuestion()
        {
            Console.WriteLine("Enter Question Body :");
            Body = Console.ReadLine();

            bool validInput = false;
            do
            {
                Console.WriteLine("Enter Mark of Question (more than 0) :");
                validInput = int.TryParse(Console.ReadLine(), out int mark);
                if (mark > 0)
                {
                    Mark = mark;
                }
            } while (!validInput || Mark <= 0);

            for (int i = 0; i < 4; i++)
            {
                Console.WriteLine($"Enter Answer {i + 1} :");
                string answerText = Console.ReadLine();
                Answer answer = new Answer(i+1,answerText);
                AnswerList.Add(answer);
            }

            int correctAnswerIndex = 0;
            do
            {
                Console.WriteLine("Enter the number of the correct answer (1-4) :");
                validInput = int.TryParse(Console.ReadLine(), out correctAnswerIndex);
            } while (!validInput || correctAnswerIndex < 1 || correctAnswerIndex > 4);

            Answer correctAnswer = (Answer)AnswerList[correctAnswerIndex - 1].Clone();
            CorrectAnswer = correctAnswer;
        }

        public override string ToString()
        {
            string answerList = string.Join("\n", AnswerList);
            return $"{Header} \n{Body} ({Mark}):\n{answerList}";
        }
    }
}
