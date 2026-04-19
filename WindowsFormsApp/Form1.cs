using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Threading.Tasks;
using SmartResultPredictionSystem.ML;
namespace SmartResultPredictionSystem
{
    public class MainForm : Form
    {
        private Label lblTitle, lblName, lblAge, lblID, lblMarks, lblTotal, lblResult;
        private TextBox txtName, txtAge, txtID, txtMarks, txtTotal;
        private Button btnAddStudent, btnViewAll, btnPredictML;
        private Label lblPrediction, lblMLStatus;
        private TextBox txtAttendance, txtPrevious;
        private Label lblAttendance, lblPrevious;
        public MainForm()
        {
            InitializeComponents();
            InitializeMLModel();
        }
        private async void InitializeMLModel()
        {
            lblMLStatus.Text = "🔄 Loading ML Model...";
            lblMLStatus.ForeColor = Color.Blue;
            await Task.Run(() => {
                try
                {
                    ModelTrainer.LoadOrTrainModel();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ML Init Error: {ex.Message}");
                }
            });
            lblMLStatus.Text = "✅ ML Model Ready!";
            lblMLStatus.ForeColor = Color.Green;
            await Task.Delay(2000);
            lblMLStatus.Text = "";
        }
        private void InitializeComponents()
        {
            this.Text = "Smart Student Result Prediction System with ML";
            this.Size = new Size(580, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightGray;
            lblTitle = new Label()
            {
                Text = "STUDENT RESULT MANAGEMENT (ML ENABLED)",
                Font = new Font("Arial", 14, FontStyle.Bold),
                Location = new Point(80, 20),
                Size = new Size(450, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.DarkBlue
            };
            // Student Basic Info
            lblName = new Label() { Text = "Name:", Location = new Point(50, 80), Size = new Size(100, 25), Font = new Font("Arial", 10) };
            txtName = new TextBox() { Location = new Point(180, 80), Size = new Size(250, 25) };
            lblAge = new Label() { Text = "Age:", Location = new Point(50, 120), Size = new Size(100, 25), Font = new Font("Arial", 10) };
            txtAge = new TextBox() { Location = new Point(180, 120), Size = new Size(250, 25) };
            lblID = new Label() { Text = "Student ID:", Location = new Point(50, 160), Size = new Size(100, 25), Font = new Font("Arial", 10) };
            txtID = new TextBox() { Location = new Point(180, 160), Size = new Size(250, 25) };
            lblMarks = new Label() { Text = "Marks Obtained:", Location = new Point(50, 200), Size = new Size(100, 25), Font = new Font("Arial", 10) };
            txtMarks = new TextBox() { Location = new Point(180, 200), Size = new Size(250, 25) };
            lblTotal = new Label() { Text = "Total Marks:", Location = new Point(50, 240), Size = new Size(100, 25), Font = new Font("Arial", 10) };
            txtTotal = new TextBox() { Location = new Point(180, 240), Size = new Size(250, 25), Text = "100" };
            // ML Specific Fields
            lblAttendance = new Label() { Text = "Attendance (%):", Location = new Point(50, 280), Size = new Size(100, 25), Font = new Font("Arial", 10), ForeColor = Color.DarkGreen };
            txtAttendance = new TextBox() { Location = new Point(180, 280), Size = new Size(250, 25), Text = "75" };
            lblPrevious = new Label() { Text = "Previous Year %:", Location = new Point(50, 320), Size = new Size(100, 25), Font = new Font("Arial", 10), ForeColor = Color.DarkGreen };
            txtPrevious = new TextBox() { Location = new Point(180, 320), Size = new Size(250, 25), Text = "65" };
            // ML Status
            lblMLStatus = new Label()
            {
                Location = new Point(180, 355),
                Size = new Size(250, 20),
                Font = new Font("Arial", 8, FontStyle.Italic),
                ForeColor = Color.Blue
            };
            // Buttons
            btnAddStudent = new Button()
            {
                Text = "ADD STUDENT",
                Location = new Point(80, 390),
                Size = new Size(130, 40),
                BackColor = Color.Green,
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnAddStudent.Click += BtnAddStudent_Click;
            btnViewAll = new Button()
            {
                Text = "VIEW ALL",
                Location = new Point(230, 390),
                Size = new Size(130, 40),
                BackColor = Color.Blue,
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnViewAll.Click += BtnViewAll_Click;
            btnPredictML = new Button()
            {
                Text = "🔮 ML PREDICTION",
                Location = new Point(155, 450),
                Size = new Size(180, 45),
                BackColor = Color.Orange,
                ForeColor = Color.White,
                Font = new Font("Arial", 11, FontStyle.Bold)
            };
            btnPredictML.Click += BtnPredictML_Click;
            // Result Display
            lblResult = new Label()
            {
                Location = new Point(30, 510),
                Size = new Size(500, 100),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 10)
            };
            lblPrediction = new Label()
            {
                Location = new Point(30, 620),
                Size = new Size(500, 30),
                Font = new Font("Arial", 11, FontStyle.Bold),
                ForeColor = Color.DarkRed,
                TextAlign = ContentAlignment.MiddleCenter
            };
            // Add all controls
            Controls.Add(lblTitle);
            Controls.Add(lblName); Controls.Add(txtName);
            Controls.Add(lblAge); Controls.Add(txtAge);
            Controls.Add(lblID); Controls.Add(txtID);
            Controls.Add(lblMarks); Controls.Add(txtMarks);
            Controls.Add(lblTotal); Controls.Add(txtTotal);
            Controls.Add(lblAttendance); Controls.Add(txtAttendance);
            Controls.Add(lblPrevious); Controls.Add(txtPrevious);
            Controls.Add(lblMLStatus);
            Controls.Add(btnAddStudent);
            Controls.Add(btnViewAll);
            Controls.Add(btnPredictML);
            Controls.Add(lblResult);
            Controls.Add(lblPrediction);
        }
        private void BtnAddStudent_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                    throw new Exception("Name cannot be empty");
                if (!int.TryParse(txtAge.Text, out int age) || age < 0 || age > 120)
                    throw new Exception("Invalid age (0-120)");
                if (string.IsNullOrWhiteSpace(txtID.Text))
                    throw new Exception("Student ID cannot be empty");
                if (!int.TryParse(txtMarks.Text, out int marks) || marks < 0)
                    throw new Exception("Invalid marks");
                if (!int.TryParse(txtTotal.Text, out int total) || total <= 0)
                    throw new Exception("Total marks must be greater than zero");
                if (marks > total)
                    throw new Exception("Marks obtained cannot exceed total marks");
                Student student = new Student(txtName.Text, age, txtID.Text, marks, total);
                Student.AllStudents.Add(student);
                lblResult.Text = student.GetResultSummary();
                txtName.Clear(); txtAge.Clear(); txtID.Clear(); txtMarks.Clear(); txtTotal.Clear();
                MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnViewAll_Click(object sender, EventArgs e)
        {
            if (Student.AllStudents.Count == 0)
            {
                MessageBox.Show("No students added yet!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Form2 viewForm = new Form2();
            viewForm.ShowDialog();
        }
        private async void BtnPredictML_Click(object sender, EventArgs e)
        {
            try
            {
                if (!float.TryParse(txtMarks.Text, out float marks) || marks < 0)
                {
                    MessageBox.Show("Please enter valid marks", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!float.TryParse(txtTotal.Text, out float total) || total <= 0)
                {
                    MessageBox.Show("Please enter valid total marks", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (marks > total)
                {
                    MessageBox.Show("Marks cannot exceed total marks", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                float attendance = 75;
                float previous = 65;
                if (!string.IsNullOrWhiteSpace(txtAttendance.Text))
                    float.TryParse(txtAttendance.Text, out attendance);
                if (!string.IsNullOrWhiteSpace(txtPrevious.Text))
                    float.TryParse(txtPrevious.Text, out previous);
                btnPredictML.Text = "⏳ Predicting...";
                btnPredictML.Enabled = false;
                lblPrediction.Text = "Processing ML prediction...";
                lblPrediction.ForeColor = Color.Blue;
                await Task.Delay(500);
                var input = new StudentInput
                {
                    MarksObtained = marks,
                    TotalMarks = total,
                    Attendance = attendance,
                    PreviousPercentage = previous
                };
                var prediction = await Task.Run(() => ModelTrainer.Predict(input));
                float percentage = (marks / total) * 100;
                string actualStatus = percentage >= 50 ? "Pass" : "Fail";
                string mlResult = prediction.Prediction;
                float confidence = prediction.Probability;
                lblPrediction.Text = $"🤖 ML Prediction: {mlResult} | Confidence: {confidence:P2} | Actual: {actualStatus}";
                if (mlResult == "Pass")
                    lblPrediction.ForeColor = Color.Green;
                else
                    lblPrediction.ForeColor = Color.Red;
                MessageBox.Show($"ML Prediction Complete!\n\n📊 Prediction: {mlResult}\n🎯 Confidence: {confidence:P2}\n📈 Actual: {actualStatus}\n\nBased on:\n• Marks: {marks}/{total} ({percentage:F1}%)\n• Attendance: {attendance}%\n• Previous: {previous}%", 
                    "ML Prediction Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ML Prediction Error: {ex.Message}\n\nPlease restart the application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblPrediction.Text = "❌ ML Prediction failed. Please restart.";
                lblPrediction.ForeColor = Color.Red;
            }
            finally
            {
                btnPredictML.Text = "🔮 ML PREDICTION";
                btnPredictML.Enabled = true;
            }
        }
    }
}
