
namespace Mediator.Ex.Sahab.File.CardRecognition.Models.SubModels
{
    public class Cvv2Response
    {
        public string Value { get; set; }

        public double DetectionConfidence { get; set; }

        public double RecognitionConfidence { get; set; }

        public RectangleResponse Rectangle { get; set; }

        public string ImagePath { get; set; }

        public string Checksum { get; set; }

        public string Base64 { get; set; }
    }

    public class Cvv2Result
    {
        public string Value { get; set; }

        public double DetectionConfidence { get; set; }

        public double RecognitionConfidence { get; set; }

        public RectangleResult Rectangle { get; set; }

        public string ImagePath { get; set; }

        public string Checksum { get; set; }

        public string Base64 { get; set; }

        public static Cvv2Result Set(Cvv2Response model)
        {
            if (model is null) return null;

            return new Cvv2Result
            {
                Base64 = model.Base64,
                DetectionConfidence = model.DetectionConfidence,
                Value = model.Value,
                RecognitionConfidence = model.RecognitionConfidence,
                Checksum = model.Checksum,
                ImagePath = model.ImagePath,
                Rectangle = RectangleResult.Set(model.Rectangle)
            };
        }
    }
}
