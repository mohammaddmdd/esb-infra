
namespace Mediator.Ex.Sahab.File.CardRecognition.Models.SubModels
{
    public class ExpirationDateResponse
    {
        public string Value { get; set; }

        public double DetectionConfidence { get; set; }

        public double RecognitionConfidence { get; set; }

        public RectangleResponse Rectangle { get; set; }

        public string ImagePath { get; set; }

        public string Checksum { get; set; }

        public string Base64 { get; set; }
    }

    public class ExpirationDateResult
    {
        public string Value { get; set; }

        public double DetectionConfidence { get; set; }

        public double RecognitionConfidence { get; set; }

        public RectangleResult Rectangle { get; set; }

        public string ImagePath { get; set; }

        public string Checksum { get; set; }

        public string Base64 { get; set; }

        public static ExpirationDateResult Set(ExpirationDateResponse model)
        {
            if (model is null) return null;

            return new ExpirationDateResult
            {
                Base64=model.Base64,
                Checksum=model.Checksum,
                DetectionConfidence=model.DetectionConfidence,
                ImagePath=model.ImagePath,
                RecognitionConfidence=model.DetectionConfidence,
                Rectangle= RectangleResult.Set(model.Rectangle),
                Value=model.Value
            };
        }
    }
}
