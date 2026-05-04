using Microsoft.ML.Data;

namespace email_spam_classifier.Models
{
    // Basic email data structure
    public class EmailData
    {
        [LoadColumn(0)]
        public string Message { get; set; } = string.Empty;

        [LoadColumn(1)]
        public bool Label { get; set; } // True for Spam, False for Normal
    }

    // Generic prediction result structure for simple usage
    public class EmailPrediction
    {
        [ColumnName("PredictedLabel")]
        public bool Prediction { get; set; }
        public float Probability { get; set; }
        public float Score { get; set; }
    }

    // Specific prediction result for Naive Bayes (Multiclass outputs vector)
    public class EmailNbPrediction
    {
        [ColumnName("PredictedLabel")]
        public bool Prediction { get; set; }
        public float[]? Score { get; set; }
    }

    // Specific prediction result for SVM (Binary outputs float)
    public class EmailSvmPrediction
    {
        [ColumnName("PredictedLabel")]
        public bool Prediction { get; set; }
        public float Score { get; set; }
        public float Probability { get; set; }
    }

    // Model performance metrics structure
    public class ModelMetrics
    {
        public string ModelName { get; set; } = string.Empty;
        public double Accuracy { get; set; }
        public double Precision { get; set; }
        public double Recall { get; set; }
        public double F1Score { get; set; }
    }
}
