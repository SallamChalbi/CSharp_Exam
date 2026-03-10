using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam
{
    internal class Answer: ICloneable
    {
        public int AnswerID { get; set; }
        public string AnswerText { get; set; }

        public Answer()
        {
        }
        public Answer(int answerID, string answerText)
        {
            AnswerID = answerID;
            AnswerText = answerText;
        }

        public override string ToString()
        {
            return $"AnswerID: {AnswerID}, AnswerText: {AnswerText}";
        }

        public object Clone()
        {
            return new Answer()
            {
                AnswerID = this.AnswerID,
                AnswerText = this.AnswerText
            };
        }
    }
}
