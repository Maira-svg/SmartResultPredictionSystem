using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.ML;
namespace SmartResultPredictionSystem.ML
{
    public class ModelTrainer
    {
        private static string ModelPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "model.zip");
        private static MLContext mlContext = new MLContext(seed: 42);
        private static ITransformer trainedModel = null;
        // Generate sample training data
        public static List<StudentData> GenerateTrainingData()
        {
            var data = new List<StudentData>();
            var random = new Random();
            for (int i = 0; i < 500; i++)
            {
                float marks = random.Next(0, 101);
                float total = 100;
                float attendance = random.Next(40, 101);
                float previous = random.Next(30, 101);
                float percentage = (marks / total) * 100;
                // Realistic logic: Pass if percentage >= 50 AND attendance >= 60
                string label = (percentage >= 50 && attendance >= 60) ? "Pass" : "Fail";
                data.Add(new StudentData
                {
                    MarksObtained = marks,
                    TotalMarks = total,
                    Attendance = attendance,
                    PreviousPercentage = previous,
                    Label = label
                });
            }
            return data;
        }
        // Train the model
        public static void TrainAndSaveModel()
        {
            Console.WriteLine("Training ML Model...");
            var trainingData = GenerateTrainingData();
            var dataView = mlContext.Data.LoadFromEnumerable(trainingData);
            // Data transformation pipeline
            var pipeline = mlContext.Transforms.Conversion.MapValueToKey("Label")
                .Append(mlContext.Transforms.Concatenate("Features", 
                    "MarksObtained", "TotalMarks", "Attendance", "PreviousPercentage"))
                .Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy())
                .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));
            // Train
            trainedModel = pipeline.Fit(dataView);
            // Evaluate
            var predictions = trainedModel.Transform(dataView);
            var metrics = mlContext.MulticlassClassification.Evaluate(predictions);
            Console.WriteLine($"Model Accuracy: {metrics.MacroAccuracy:P2}");
            Console.WriteLine($"Log Loss: {metrics.LogLoss:F4}");
            // Save model
            mlContext.Model.Save(trainedModel, dataView.Schema, ModelPath);
            Console.WriteLine($"Model saved to: {ModelPath}");
        }
        // Load model
        public static void LoadModel()
        {
            if (File.Exists(ModelPath))
            {
                trainedModel = mlContext.Model.Load(ModelPath, out _);
                Console.WriteLine("Model loaded successfully!");
            }
            else
            {
                TrainAndSaveModel();
            }
        }
        // Predict
        public static StudentPrediction Predict(StudentInput input)
        {
            if (trainedModel == null)
            {
                LoadModel();
            }
            var predictionEngine = mlContext.Model.CreatePredictionEngine<StudentData, StudentPrediction>(trainedModel);
            var studentData = new StudentData
            {
                MarksObtained = input.MarksObtained,
                TotalMarks = input.TotalMarks,
                Attendance = input.Attendance,
                PreviousPercentage = input.PreviousPercentage,
                Label = ""
            };
            var prediction = predictionEngine.Predict(studentData);
            return prediction;
        }
    }
}
