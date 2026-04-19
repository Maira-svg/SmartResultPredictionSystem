using System;
using System.Drawing;
using System.Windows.Forms;
using System.Text;
using System.Linq;
namespace SmartResultPredictionSystem
{
    public class Form2 : Form
    {
        private TextBox txtDisplay;
        private Button btnClose;
        public Form2()
        {
            InitializeComponents();
            DisplayAllRecords();
        }
        private void InitializeComponents()
        {
            this.Text = "All Student Records";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            txtDisplay = new TextBox()
            {
                Location = new Point(20, 20),
                Size = new Size(540, 400),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 10),
                ReadOnly = true
            };
            btnClose = new Button()
            {
                Text = "CLOSE",
                Location = new Point(240, 430),
                Size = new Size(100, 30),
                BackColor = Color.Red,
                ForeColor = Color.White
            };
            btnClose.Click += new EventHandler(BtnClose_Click);
            Controls.Add(txtDisplay);
            Controls.Add(btnClose);
        }
        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void DisplayAllRecords()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=".PadRight(80, '='));
            sb.AppendLine("ALL STUDENT RECORDS");
            sb.AppendLine("=".PadRight(80, '='));
            sb.AppendLine();
            int count = 1;
            foreach (Student student in Student.AllStudents)
            {
                sb.AppendLine($"Record #{count}");
                sb.AppendLine($"Name: {student.Name}");
                sb.AppendLine($"Age: {student.Age}");
                sb.AppendLine($"Student ID: {student.StudentID}");
                sb.AppendLine($"Marks: {student.MarksObtained}/{student.TotalMarks}");
                sb.AppendLine($"Percentage: {student.Percentage:F2}%");
                sb.AppendLine($"Grade: {student.Grade}");
                sb.AppendLine($"Status: {(student.Percentage >= 50 ? "PASS" : "FAIL")}");
                sb.AppendLine("-".PadRight(80, '-'));
                sb.AppendLine();
                count++;
            }
            if (Student.AllStudents.Count > 0)
            {
                double avgPercentage = Student.AllStudents.Average(s => s.Percentage);
                int passCount = Student.AllStudents.Count(s => s.Percentage >= 50);
                int failCount = Student.AllStudents.Count - passCount;
                sb.AppendLine("=".PadRight(80, '='));
                sb.AppendLine("STATISTICS");
                sb.AppendLine($"Total Students: {Student.AllStudents.Count}");
                sb.AppendLine($"Average Percentage: {avgPercentage:F2}%");
                sb.AppendLine($"Passed: {passCount}");
                sb.AppendLine($"Failed: {failCount}");
                sb.AppendLine("=".PadRight(80, '='));
            }
            txtDisplay.Text = sb.ToString();
        }
    }
}
