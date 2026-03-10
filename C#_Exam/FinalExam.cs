using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam
{
    internal class FinalExam : Exam
    {
        public override void CreateListOfQuestion()
        {
            int count = 0;
            bool validInput = false;
            do
            {
                Console.Write("Enter Time of Questions (more than 0): ");
                validInput = int.TryParse(Console.ReadLine(), out count);
            } while (count < 1 || !validInput);
            Time = count;

            do
            {
                Console.Write("Enter number of Questions (more than 0): ");
                validInput = int.TryParse(Console.ReadLine(), out count);
            } while (count < 1 || !validInput);
            NumberOfQuestions = count;
            Questions = new List<Question>(count);

            int choice = 0;
            for(int i = 0; i < count; i++)
            {
                do
                {
                    Console.Write("Enter Exam Type (1: MCQ , 2: True/False): ");
                    validInput = int.TryParse(Console.ReadLine(), out choice);
                } while (choice < 1 || choice > 2 || !validInput);

                Question question;
                if (choice == 1)
                    question = new MCQ();
                else
                    question = new TF();

                question.AddQuestion();
                Questions.Add(question);
            }
        }

        public override void ShowExam()
        {
            foreach (var question in Questions)
            {
                string answerList = string.Join("\n", question);
                Console.WriteLine($"Question: {question.Body} \nAnswers: {answerList}\nGrade: {question.Mark}\n");
            }
        }
    }
}
