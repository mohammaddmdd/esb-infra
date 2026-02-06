
namespace Mediator.Ex.Sahab.File.NationalCardProcessing.Models.SubModels
{
    public class BirthdayResponse
    {
        public string Text { get; set; }
        
        public string RecognitionConfidence { get; set; }
        
        public RectangleResponse Rectangle { get; set; }
        
        public double DetectionConfidence { get; set; }
        
        public string ImagePath { get; set; }
        
        public string Checksum { get; set; }
        
        public string Base64 { get; set; }
    }

    public class BirthdayResult
    {
        public string Text { get; set; }

        public string RecognitionConfidence { get; set; }

        public RectangleResult Rectangle { get; set; }

        public double DetectionConfidence { get; set; }

        public string ImagePath { get; set; }

        public string Checksum { get; set; }

        public string Base64 { get; set; }

        public static BirthdayResult Set(BirthdayResponse model)
        {
            if (model is null) return null;

            return new BirthdayResult
            {
                Base64= model.Base64,
                Checksum= model.Checksum,
                DetectionConfidence= model.DetectionConfidence,
                RecognitionConfidence= model.RecognitionConfidence,
                ImagePath= model.ImagePath,
                Rectangle= RectangleResult.Set(model.Rectangle),
                Text= model.Text
            };
        }
    }
}
