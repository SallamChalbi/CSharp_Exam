using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam
{
    internal class PracticalExam : Exam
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

            for (int i = 0; i < count; i++)
            {
                Question question = new MCQ();
                question.AddQuestion();
                Questions.Add(question);
            }
        }

        public override void ShowExam()
        {
            foreach (var question in Questions)
            {
                Console.WriteLine($"Question: {question.Body} \nAnswer: {question.CorrectAnswer}\n");
            }
        }
    }
}
