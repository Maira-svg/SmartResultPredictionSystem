using Microsoft.ML.Data;
namespace SmartResultPredictionSystem.ML
{
    // Training data model
    public class StudentData
    {
        [LoadColumn(0)]
        public float MarksObtained { get; set; }
        [LoadColumn(1)]
        public float TotalMarks { get; set; }
        [LoadColumn(2)]
        public float Attendance { get; set; }
        [LoadColumn(3)]
        public float PreviousPercentage { get; set; }
        [LoadColumn(4)]
        public string Label { get; set; }  // "Pass" or "Fail"
    }
    // Prediction output
    public class StudentPrediction
    {
        [ColumnName("PredictedLabel")]
        public string Prediction { get; set; }
        public float Probability { get; set; }
        public float Score { get; set; }
    }
    // Input for prediction
    public class StudentInput
    {
        public float MarksObtained { get; set; }
        public float TotalMarks { get; set; }
        public float Attendance { get; set; }
        public float PreviousPercentage { get; set; }
        public float GetPercentage()
        {
            return (MarksObtained / TotalMarks) * 100;
        }
    }
}
