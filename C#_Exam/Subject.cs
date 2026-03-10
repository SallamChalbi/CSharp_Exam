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
            int choice = 0;
            bool validInput = false;
            do
            {
                Console.Write("Enter Exam Type (1: Final , 2: Practical): ");
                validInput = int.TryParse(Console.ReadLine(), out choice);
            } while (choice < 1 || choice > 2 || !validInput);

            if (choice == 1)
                SubjectExam = new FinalExam();
            else if (choice == 2)
                SubjectExam = new PracticalExam();

            SubjectExam.CreateListOfQuestion();                           ()
        }

        override public string ToString()
        {
            return $"SubjectID: {SubjectID}, SubjectName: {SubjectName}, SubjectExam: {SubjectExam}";
        }
    }
}
