using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam
{
    internal abstract class Question
    {
        public abstract string Header { get; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] AnswerList { get; set; }
        public Answer CorrectAnswer { get; set; }
        public Answer UserAnswer { get; set; }

        public Question()
        {
            CorrectAnswer = new Answer();
            UserAnswer = new Answer();
        }

        //protected Question(string body, int mark, List<Answer> answerList, Answer correctAnswer, Answer userAnswer)
        //{
        //    Body = body;
        //    Mark = mark;
        //    AnswerList = answerList;
        //    CorrectAnswer = correctAnswer;
        //    UserAnswer = userAnswer;
        //}

        public abstract void AddQuestion();

        override public string ToString()
        {
            return $"{Header} \t Marks: {Mark} \n------------------------------------\n{Body}";
        }
    }
}
