
namespace Mediator.Ex.Sahab.File.CardRecognition.Models.SubModels
{
    public class CardNumberResponse
    {
        public string Value { get; set; }
        
        public double DetectionConfidence { get; set; }
        
        public double RecognitionConfidence { get; set; }
        
        public bool Validity { get; set; }
        
        public RectangleResponse Rectangle { get; set; }
        
        public string ImagePath { get; set; }
        
        public string Checksum { get; set; }
        
        public string Base64 { get; set; }
    }

    public class CardNumberResult
    {
        public string Value { get; set; }

        public double DetectionConfidence { get; set; }

        public double RecognitionConfidence { get; set; }

        public bool Validity { get; set; }

        public RectangleResult Rectangle { get; set; }

        public string ImagePath { get; set; }

        public string Checksum { get; set; }

        public string Base64 { get; set; }

        public static CardNumberResult Set(CardNumberResponse model)
        {
            if (model is null) return null;

            return new CardNumberResult
            {
                Base64= model.Base64,
                Checksum= model.Checksum,
                DetectionConfidence= model.DetectionConfidence,
                ImagePath= model.ImagePath,
                RecognitionConfidence= model.RecognitionConfidence,
                Rectangle= RectangleResult.Set(model.Rectangle),
                Validity= model.Validity,
                Value= model.Value
            };
        }
    }
}
