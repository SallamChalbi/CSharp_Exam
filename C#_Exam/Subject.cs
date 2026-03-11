using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam
{
    internal class Subject
    {
        public int SubjectID { get; set; }
        public string SubjectName { get; set; }
        public Exam SubjectExam { get; set; } 

        public Subject(int subjectId, string subjectName)
        {
            SubjectID = subjectId;
            SubjectName = subjectName;
        }

        public void CreateExam()
        {
            int choice, time, numberOfQuestion;
            do
            {
                Console.Write("Enter Exam Type (1: Final , 2: Practical): ");
            } while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 2);
            do
            {
                Console.Write("Enter Time of Exam (30 to 100 min): ");
            } while (!int.TryParse(Console.ReadLine(), out time) || time < 30 || time > 100);
            do
            {
                Console.Write("Enter Number of Questions: ");
            } while (!int.TryParse(Console.ReadLine(), out numberOfQuestion) || numberOfQuestion < 1);

            if (choice == 1)
                SubjectExam = new FinalExam(time, numberOfQuestion);
            else
                SubjectExam = new PracticalExam(time, numberOfQuestion);

            Console.Clear();
            SubjectExam.CreateListOfQuestion();
        }

        //override public string ToString()
        //{
        //    return $"SubjectID: {SubjectID}, SubjectName: {SubjectName}, SubjectExam: {SubjectExam}";
        //}
    }
}
