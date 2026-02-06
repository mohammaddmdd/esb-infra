
namespace Mediator.Ex.Sahab.File.NationalCardProcessing.Models.SubModels
{
    public class FaceResponse
    {
        public RectangleResponse Rectangle { get; set; }

        public decimal DetectionConfidence { get; set; }

        public string ImagePath { get; set; }

        public string Checksum { get; set; }

        public string Base64 { get; set; }
    }

    public class FaceResult
    {
        public RectangleResult Rectangle { get; set; }

        public decimal DetectionConfidence { get; set; }

        public string ImagePath { get; set; }

        public string Checksum { get; set; }

        public string Base64 { get; set; }

        public static FaceResult Set(FaceResponse model)
        {
            if (model is null) return null;

            return new FaceResult
            {
                Base64 = model.Base64,
                Checksum = model.Checksum,
                DetectionConfidence = model.DetectionConfidence,
                ImagePath = model.ImagePath,
                Rectangle = RectangleResult.Set(model.Rectangle)
            };
        }
    }
}
