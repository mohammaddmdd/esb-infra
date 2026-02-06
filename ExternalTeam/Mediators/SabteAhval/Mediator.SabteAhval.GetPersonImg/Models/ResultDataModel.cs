
namespace Mediator.SabteAhval.GetPersonImg.Models
{
    public class ResultData
    {
        public string Image { get; set; }

        internal static ResultData Set(string img)
        {
            if (string.IsNullOrEmpty(img))
                return null;

            return new ResultData
            {
                Image = img
            };
        }
    }
}
