using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam
{
    internal class MCQ : Question
    {
        public override string Header { get { return "MCQ Question"; } }

        //public MCQ(string body, int mark, List<Answer> answerList, Answer correctAnswer, Answer userAnswer) : base(body, mark, answerList, correctAnswer, userAnswer)
        //{
        //}

        public MCQ()
        {
            AnswerList = new Answer[3];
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

            Console.WriteLine("Enter Answers of the Question :");
            for (int i = 0; i < AnswerList.Length; i++)
            {
                // this
                AnswerList[i] = new Answer()
                {
                    AnswerID = i + 1,
                };
                Console.WriteLine($"Enter Answer {i + 1} :");
                AnswerList[i].AnswerText = Console.ReadLine();
                //// or this 
                //string answerText = Console.ReadLine();
                //Answer answer = new Answer(i+1,answerText);
                //AnswerList[i] = answer;
            }

            int correctAnswerId = 0;
            do
            {
                Console.WriteLine("Enter the Id of the correct answer (1-3) :");
            } while (!int.TryParse(Console.ReadLine(), out correctAnswerId) || correctAnswerId < 1 || correctAnswerId > 3);
            CorrectAnswer.AnswerID = correctAnswerId;
            CorrectAnswer.AnswerText = AnswerList[correctAnswerId - 1].AnswerText;
            // or
            //Answer correctAnswer = (Answer)AnswerList[correctAnswerId - 1].Clone();
            //CorrectAnswer = correctAnswer;
            Console.Clear();
        }

        //public override string ToString()
        //{
        //    string answerList = string.Join("\n", AnswerList);
        //    return $"{Header} \n{Body} ({Mark}):\n{answerList}";
        //}
    }
}
