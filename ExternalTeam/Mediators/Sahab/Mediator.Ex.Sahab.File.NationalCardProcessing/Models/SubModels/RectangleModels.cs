
namespace Mediator.Ex.Sahab.File.NationalCardProcessing.Models.SubModels
{
    public class RectangleResponse
    {
        public decimal Left { get; set; }

        public decimal Top { get; set; }

        public decimal Width { get; set; }

        public decimal Height { get; set; }
    }

    public class RectangleResult
    {
        public decimal Left { get; set; }

        public decimal Top { get; set; }

        public decimal Width { get; set; }

        public decimal Height { get; set; }

        public static RectangleResult Set(RectangleResponse model)
        {
            if (model is null) return null;

            return new RectangleResult { Left = model.Left, Height = model.Height, Top = model.Top, Width = model.Width };
        }
    }
}
