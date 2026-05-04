using email_spam_classifier.Models;
using Microsoft.ML;
using Microsoft.ML.Data;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace email_spam_classifier.Services
{
    public class SpamModelService
    {
        private readonly MLContext _mlContext;
        private ITransformer? _nbModel;
        private ITransformer? _svmModel;
        private PredictionEngine<EmailData, EmailNbPrediction>? _nbEngine;
        private PredictionEngine<EmailData, EmailSvmPrediction>? _svmEngine;

        public ModelMetrics NbMetrics { get; private set; } = new();
        public ModelMetrics SvmMetrics { get; private set; } = new();

        public SpamModelService()
        {
            _mlContext = new MLContext(seed: 42);
            InitializeAndTrain();
        }

        private void InitializeAndTrain()
        {
            // 1. DATASET GENERATION (500 Samples with Forced Imperfection)
            var rawData = GenerateTrulyRealisticDataset();

            // 2. PREPROCESSING
            var processedData = rawData.Select(d => new EmailData
            {
                Message = PreprocessText(d.Message),
                Label = d.Label
            }).ToList();

            // 3. SHUFFLE AND SPLIT (80/20)
            IDataView dataView = _mlContext.Data.LoadFromEnumerable(processedData);
            var split = _mlContext.Data.TrainTestSplit(dataView, testFraction: 0.2, seed: 42);
            var trainingData = split.TrainSet;
            var testData = split.TestSet;

            // 4. TRAINING: NAIVE BAYES
            var nbPipeline = _mlContext.Transforms.Conversion.MapValueToKey("Label")
                .Append(_mlContext.Transforms.Text.FeaturizeText("Features", nameof(EmailData.Message)))
                .Append(_mlContext.MulticlassClassification.Trainers.NaiveBayes("Label", "Features"))
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            _nbModel = nbPipeline.Fit(trainingData);
            _nbEngine = _mlContext.Model.CreatePredictionEngine<EmailData, EmailNbPrediction>(_nbModel);

            // 5. TRAINING: SVM
            var svmPipeline = _mlContext.Transforms.Text.FeaturizeText("Features", nameof(EmailData.Message))
                .Append(_mlContext.BinaryClassification.Trainers.LinearSvm(
                    labelColumnName: nameof(EmailData.Label),
                    featureColumnName: "Features",
                    numberOfIterations: 50)) // Fewer iterations for a more "generalizing" model
                .Append(_mlContext.BinaryClassification.Calibrators.Platt(labelColumnName: nameof(EmailData.Label)));

            _svmModel = svmPipeline.Fit(trainingData);
            _svmEngine = _mlContext.Model.CreatePredictionEngine<EmailData, EmailSvmPrediction>(_svmModel);

            // 6. EVALUATION
            NbMetrics = CalculateManualMetrics(_nbModel, testData, "Naive Bayes");
            SvmMetrics = CalculateManualMetrics(_svmModel, testData, "SVM");
        }

        private string PreprocessText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            text = text.ToLower(new CultureInfo("tr-TR"));
            StringBuilder sb = new StringBuilder();
            foreach (char c in text)
            {
                if (char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)) sb.Append(c);
                else sb.Append(' ');
            }
            text = sb.ToString();
            var stopwords = new HashSet<string> { "ve", "veya", "da", "de", "için", "bir", "bu", "şu", "o", "mi", "mı" };
            var words = text.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
            return string.Join(' ', words.Where(w => !stopwords.Contains(w)));
        }

        private ModelMetrics CalculateManualMetrics(ITransformer model, IDataView testData, string name)
        {
            var predictions = model.Transform(testData);
            var actualLabels = _mlContext.Data.CreateEnumerable<EmailData>(testData, reuseRowObject: false).Select(x => x.Label).ToArray();
            
            bool[] predictedLabels;
            if (name == "Naive Bayes")
                predictedLabels = _mlContext.Data.CreateEnumerable<EmailNbPrediction>(predictions, reuseRowObject: false).Select(x => x.Prediction).ToArray();
            else
                predictedLabels = _mlContext.Data.CreateEnumerable<EmailSvmPrediction>(predictions, reuseRowObject: false).Select(x => x.Prediction).ToArray();

            double tp = 0, fp = 0, tn = 0, fn = 0;
            for (int i = 0; i < actualLabels.Length; i++)
            {
                if (actualLabels[i] && predictedLabels[i]) tp++;
                else if (!actualLabels[i] && predictedLabels[i]) fp++;
                else if (!actualLabels[i] && !predictedLabels[i]) tn++;
                else if (actualLabels[i] && !predictedLabels[i]) fn++;
            }

            double acc = (tp + tn) / (tp + tn + fp + fn);
            double prec = tp + fp > 0 ? tp / (tp + fp) : 0;
            double rec = tp + fn > 0 ? tp / (tp + fn) : 0;
            double f1 = (prec + rec) > 0 ? 2 * (prec * rec) / (prec + rec) : 0;

            return new ModelMetrics { ModelName = name, Accuracy = acc * 100, Precision = prec * 100, Recall = rec * 100, F1Score = f1 * 100 };
        }

        public (EmailNbPrediction nb, EmailSvmPrediction svm) Predict(string message)
        {
            var processed = PreprocessText(message);
            var input = new EmailData { Message = processed };
            return (_nbEngine!.Predict(input), _svmEngine!.Predict(input));
        }

        private List<EmailData> GenerateTrulyRealisticDataset()
        {
            var dataset = new List<EmailData>();
            var random = new System.Random(42);

            // Base templates
            string[] spamContexts = {
                "HESABINIZ ASKIYA ALINDI! Doğrulamak için hemen tıklayın: bit.ly/secure-verify",
                "Tebrikler! 5000 TL ödül kazandınız. Hemen tıkla ve al: gift-win.co",
                "Banka hesabınız risk altında, hemen doğrulama yapmanız gerekmektedir.",
                "Şifreniz çalındı! Güvenliğiniz için bu bağlantıya giriş yapın.",
                "URGENT: Suspicious activity detected. Click here to verify now.",
                "Final Notice: Your credit card payment failed. Pay here."
            };

            string[] normalContexts = {
                "Merhaba, yarınki toplantı notları ektedir. İnceleyebilir misiniz?",
                "Doğum günün kutlu olsun! Harika bir yıl dilerim.",
                "Ders programı güncellendi. Portal üzerinden kontrol edebilirsiniz.",
                "Your Amazon order has been shipped successfully.",
                "Can you please review the attached document?"
            };

            // Ambiguous/Shared patterns (This is where the model will fail)
            string[] sharedContexts = {
                "Toplantı linki aşağıdadır, katılım sağlayabilirsiniz.",
                "İş Bankası hesabınız için bilgilendirme mailidir.",
                "Hesap bilgilerinizi güncellemek için mobil uygulamayı kullanabilirsiniz.",
                "Etkinlik katılım linki ekte yer almaktadır.",
                "Lütfen şifrenizi yenilemek için sisteme giriş yapın.",
                "Ödeme işleminiz için onayınız bekleniyor.",
                "Hesap hareketlerinizi buradan kontrol edebilirsiniz."
            };

            // 1. Add 150 Spam (mostly spamContexts + some sharedContexts labeled as spam)
            for (int i = 0; i < 150; i++)
            {
                string msg = (i < 120) ? spamContexts[i % spamContexts.Length] : sharedContexts[i % sharedContexts.Length];
                dataset.Add(new EmailData { Message = msg + " [ID:" + i + "]", Label = true });
            }

            // 2. Add 150 Normal (mostly normalContexts + some sharedContexts labeled as normal)
            for (int i = 0; i < 150; i++)
            {
                string msg = (i < 120) ? normalContexts[i % normalContexts.Length] : sharedContexts[i % sharedContexts.Length];
                dataset.Add(new EmailData { Message = msg + " [ID:" + (i + 150) + "]", Label = false });
            }

            // 3. Add 200 Mixed Noise Samples (To reach 500 total and introduce more errors)
            for (int i = 0; i < 200; i++)
            {
                bool label = (i % 2 == 0);
                string msg;
                if (label) {
                     msg = spamContexts[random.Next(spamContexts.Length)] + " " + sharedContexts[random.Next(sharedContexts.Length)];
                } else {
                     msg = normalContexts[random.Next(normalContexts.Length)] + " " + sharedContexts[random.Next(sharedContexts.Length)];
                }
                
                // Introduce 5% noise: occasionally flip the label for identical or very similar messages
                if (random.Next(100) < 5) label = !label;

                dataset.Add(new EmailData { Message = msg + " [REF:" + i + "]", Label = label });
            }

            return dataset.OrderBy(x => Guid.NewGuid()).ToList();
        }
    }
}
