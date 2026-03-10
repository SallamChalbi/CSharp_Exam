using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam
{
    internal class TF : Question
    {
        public override string Header { get { return "Tre or False"; } }

        //public TF(string body, int mark, List<Answer> answerList, Answer correctAnswer, Answer userAnswer) : base(body, mark, answerList, correctAnswer, userAnswer)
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

            int answerIndex = 0;
            do
            {
                Console.WriteLine("Enter Answer 1 (True) / 2 (False) :");
                validInput = int.TryParse(Console.ReadLine(), out answerIndex);

            } while (!validInput || answerIndex < 1 || answerIndex > 2);

            Answer answer = new Answer(answerIndex, answerIndex == 1 ? "True" : "False");
            CorrectAnswer = answer;
        }

        public override string ToString()
        {
            string answerList = string.Join("\n", AnswerList);
            return $"{Header} \n{Body} ({Mark}):\n{answerList}";
        }
    }
}
