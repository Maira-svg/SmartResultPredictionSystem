using System;
using System.Collections.Generic;
using System.Linq;
namespace SmartResultPredictionSystem
{
    public class Student : Person
    {
        public string StudentID { get; set; }
        public int MarksObtained { get; set; }
        public int TotalMarks { get; set; }
        public double Percentage { get; private set; }
        public string Grade { get; private set; }
        public static List<Student> AllStudents = new List<Student>();
        public Student(string name, int age, string studentID, int marksObtained, int totalMarks) 
            : base(name, age)
        {
            StudentID = studentID;
            MarksObtained = marksObtained;
            TotalMarks = totalMarks;
            CalculateResult();
        }
        public void CalculateResult()
        {
            if (TotalMarks <= 0)
                throw new DivideByZeroException("Total marks must be greater than zero");
            Percentage = (double)MarksObtained / TotalMarks * 100;
            if (Percentage >= 90)
                Grade = "A+";
            else if (Percentage >= 80)
                Grade = "A";
            else if (Percentage >= 70)
                Grade = "B";
            else if (Percentage >= 60)
                Grade = "C";
            else if (Percentage >= 50)
                Grade = "D";
            else
                Grade = "F (Fail)";
        }
        public override string GetInfo()
        {
            return base.GetInfo() + $", ID: {StudentID}, Percentage: {Percentage:F2}%, Grade: {Grade}";
        }
        public string GetResultSummary()
        {
            return $"Student: {Name} ({StudentID})\nMarks: {MarksObtained}/{TotalMarks}\nPercentage: {Percentage:F2}%\nGrade: {Grade}\nStatus: {(Percentage >= 50 ? "PASS" : "FAIL")}";
        }
    }
}
