using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam
{
    internal abstract class Exam
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Question[] Questions { get; set; }

        //public Exam() { }
        public Exam(int time, int numberOfQuestions)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
        }

        public abstract void ShowExam();
        public abstract void CreateListOfQuestion();

        //override public string ToString()
        //{
        //    string questionList = string.Join("\n", Questions);
        //    return $"Time: {Time}, NumberOfQuestions: {NumberOfQuestions}, Questions:\n{questionList}";
        //}
    }
}
