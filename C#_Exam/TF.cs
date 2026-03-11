using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam
{
    internal class TF : Question
    {
        public override string Header { get { return "True/False Question"; } }

        //public TF(string body, int mark, List<Answer> answerList, Answer correctAnswer, Answer userAnswer) : base(body, mark, answerList, correctAnswer, userAnswer)
        //{
        //}

        public TF()
        {
            AnswerList = new Answer[2]
            {
                new Answer(1, "True"),
                new Answer(2, "False")
            };
        }

        public override void AddQuestion()
        {
            Console.WriteLine(Header);
            Console.WriteLine("Enter Question Body :");
            Body = Console.ReadLine();

            int mark = 0;
            do
            {
                Console.WriteLine("Enter Mark of Question (more than 0) :");
            } while (!int.TryParse(Console.ReadLine(), out mark) || mark < 1);
            Mark = mark;

            int correctAnswerId = 0;
            do
            {
                Console.WriteLine("Enter the Id of the correct answer (1: True, 2: False) :");
            } while (!int.TryParse(Console.ReadLine(), out correctAnswerId) || correctAnswerId < 1 || correctAnswerId > 2);
            CorrectAnswer = (Answer)AnswerList[correctAnswerId - 1].Clone();
            // or
            //CorrectAnswer.AnswerID = correctAnswerId;
            //CorrectAnswer.AnswerText = AnswerList[correctAnswerId - 1].AnswerText;
            Console.Clear();
        }

        //public override string ToString()
        //{
        //    string answerList = string.Join("\n", AnswerList);
        //    return $"{Header} \n{Body} ({Mark}):\n{answerList}";
        //}
    }
}
