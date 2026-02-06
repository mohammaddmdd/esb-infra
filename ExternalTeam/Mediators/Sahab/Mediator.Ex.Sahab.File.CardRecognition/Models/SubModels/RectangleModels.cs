
namespace Mediator.Ex.Sahab.File.CardRecognition.Models.SubModels
{
    public class RectangleResponse
    {
        public double Left { get; set; }
       
        public double Top { get; set; }
        
        public double Width { get; set; }
        
        public double Height { get; set; }
    }

    public class RectangleResult
    {
        public double Left { get; set; }
        
        public double Top { get; set; }
        
        public double Width { get; set; }
        
        public double Height { get; set; }

        public static RectangleResult Set(RectangleResponse model)
        {
            if (model is null) return null;

            return new RectangleResult
            {
                Height= model.Height,
                Left = model.Left, 
                Width= model.Width,
                Top= model.Top
            };
        }
    }
}
