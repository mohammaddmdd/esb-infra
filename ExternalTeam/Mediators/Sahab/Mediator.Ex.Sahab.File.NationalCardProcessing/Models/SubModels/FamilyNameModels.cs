
namespace Mediator.Ex.Sahab.File.NationalCardProcessing.Models.SubModels
{
    public class FamilyNameResponse
    {
        public string Text { get; set; }
        
        public string RecognitionConfidence { get; set; }
        
        public RectangleResponse Rectangle { get; set; }
        
        public decimal DetectionConfidence { get; set; }
        
        public string ImagePath { get; set; }
        
        public string Checksum { get; set; }
        
        public string Base64 { get; set; }
    }

    public class FamilyNameResult
    {
        public string Text { get; set; }

        public string RecognitionConfidence { get; set; }

        public RectangleResult Rectangle { get; set; }

        public decimal DetectionConfidence { get; set; }

        public string ImagePath { get; set; }

        public string Checksum { get; set; }

        public string Base64 { get; set; }

        public static FamilyNameResult Set(FamilyNameResponse model)
        {
            if (model is null) return null;

            return new FamilyNameResult { 
                Base64= model.Base64,
                Checksum= model.Checksum,
                DetectionConfidence= model.DetectionConfidence,
                ImagePath= model.ImagePath,
                RecognitionConfidence= model.RecognitionConfidence,
                Rectangle= RectangleResult.Set(model.Rectangle),
                Text= model.Text
            };
        }
    }
}
