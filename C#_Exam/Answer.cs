using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Exam
{
    internal class Answer: ICloneable, IComparable< Answer>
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
            return $"{AnswerID} - {AnswerText}";
        }

        public object Clone()
        {
            return new Answer()
            {
                AnswerID = this.AnswerID,
                AnswerText = this.AnswerText
            };
        }

        public int CompareTo(Answer? other)
        {
            return this.AnswerID.CompareTo(other?.AnswerID);
        }
    }
}
