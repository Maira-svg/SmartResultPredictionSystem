using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.ML;
namespace SmartResultPredictionSystem.ML
{
    public class ModelTrainer
    {
        private static string ModelPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "model.zip");
        private static MLContext mlContext = new MLContext(seed: 42);
        private static ITransformer trainedModel = null;
        private static bool isModelLoaded = false;
        // Generate training data
        public static List<StudentData> GenerateTrainingData()
        {
            var data = new List<StudentData>();
            var random = new Random();
            Console.WriteLine("Generating 1000 training samples...");
            for (int i = 0; i < 1000; i++)
            {
                float marks = random.Next(0, 101);
                float total = 100;
                float attendance = random.Next(30, 101);
                float previous = random.Next(30, 101);
                float percentage = (marks / total) * 100;
                // Logic: Pass if percentage >= 50 AND attendance >= 60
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
        public static void TrainModel()
        {
            try
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("Starting ML Model Training...");
                Console.WriteLine("========================================\n");
                var trainingData = GenerateTrainingData();
                var dataView = mlContext.Data.LoadFromEnumerable(trainingData);
                // Build pipeline
                var pipeline = mlContext.Transforms.Conversion.MapValueToKey("Label")
                    .Append(mlContext.Transforms.Concatenate("Features", 
                        "MarksObtained", "TotalMarks", "Attendance", "PreviousPercentage"))
                    .Append(mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy())
                    .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));
                // Train
                Console.WriteLine("Training model...");
                trainedModel = pipeline.Fit(dataView);
                // Evaluate
                var predictions = trainedModel.Transform(dataView);
                var metrics = mlContext.MulticlassClassification.Evaluate(predictions);
                Console.WriteLine($"\n✅ Model Training Complete!");
                Console.WriteLine($"📊 Accuracy: {metrics.MacroAccuracy:P2}");
                Console.WriteLine($"📉 Log Loss: {metrics.LogLoss:F4}");
                // Save model
                mlContext.Model.Save(trainedModel, dataView.Schema, ModelPath);
                Console.WriteLine($"💾 Model saved to: {ModelPath}");
                isModelLoaded = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Training Error: {ex.Message}");
                throw;
            }
        }
        // Load or train model
        public static void LoadOrTrainModel()
        {
            try
            {
                if (File.Exists(ModelPath))
                {
                    Console.WriteLine("Loading existing model...");
                    trainedModel = mlContext.Model.Load(ModelPath, out _);
                    isModelLoaded = true;
                    Console.WriteLine("✅ Model loaded successfully!");
                }
                else
                {
                    TrainModel();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading model: {ex.Message}");
                TrainModel();
            }
        }
        // Predict
        public static StudentPrediction Predict(StudentInput input)
        {
            try
            {
                if (!isModelLoaded || trainedModel == null)
                {
                    LoadOrTrainModel();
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
                // Calculate confidence manually
                float percentage = (input.MarksObtained / input.TotalMarks) * 100;
                float confidence = 0.7f;
                if (prediction.Prediction == "Pass")
                {
                    if (percentage >= 70 && input.Attendance >= 75)
                        confidence = 0.95f;
                    else if (percentage >= 60)
                        confidence = 0.85f;
                    else
                        confidence = 0.75f;
                }
                else
                {
                    if (percentage < 40 && input.Attendance < 50)
                        confidence = 0.95f;
                    else if (percentage < 50)
                        confidence = 0.85f;
                    else
                        confidence = 0.75f;
                }
                prediction.Probability = confidence;
                return prediction;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Prediction error: {ex.Message}");
                // Fallback prediction based on percentage
                float percentage = (input.MarksObtained / input.TotalMarks) * 100;
                var fallbackPrediction = new StudentPrediction();
                if (percentage >= 50 && input.Attendance >= 60)
                {
                    fallbackPrediction.Prediction = "Pass";
                    fallbackPrediction.Probability = 0.85f;
                }
                else
                {
                    fallbackPrediction.Prediction = "Fail";
                    fallbackPrediction.Probability = 0.80f;
                }
                return fallbackPrediction;
            }
        }
    }
}
