
namespace Mediator.Ex.Sahab.File.CardRecognition.Models.SubModels
{
    public class LogoResponse
    {
        public string BankName { get; set; }

        public double DetectionConfidence { get; set; }

        public double RecognitionConfidence { get; set; }

        public RectangleResponse Rectangle { get; set; }

        public string ImagePath { get; set; }

        public string Checksum { get; set; }

        public string Base64 { get; set; }
    }

    public class LogoResult
    {
        public string BankName { get; set; }

        public double DetectionConfidence { get; set; }

        public double RecognitionConfidence { get; set; }

        public RectangleResult Rectangle { get; set; }

        public string ImagePath { get; set; }

        public string Checksum { get; set; }

        public string Base64 { get; set; }

        public static LogoResult Set(LogoResponse model)
        {
            if (model is null) return null;

            return new LogoResult
            {
                BankName = model.BankName,
                Base64 = model.Base64,
                Checksum = model.Checksum,
                DetectionConfidence = model.DetectionConfidence,
                ImagePath = model.ImagePath,
                RecognitionConfidence = model.RecognitionConfidence,
                Rectangle = RectangleResult.Set(model.Rectangle)
            };
        }
    }
}
