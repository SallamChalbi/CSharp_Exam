using System.Diagnostics;

namespace C__Exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new Subject(1, "Programming");
            subject.CreateExam();
            Console.Write("Do you want to start? Y/n: ");
            char answer;
            if (char.TryParse(Console.ReadLine(), out answer) && (answer == 'Y' || answer == 'y'))
            {
                Console.Clear();
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                subject.SubjectExam.ShowExam();
                Console.WriteLine($"Taken Time : {stopwatch.Elapsed}");
            }
            else
                Console.WriteLine("Next Time :)");
        }
    }
}
