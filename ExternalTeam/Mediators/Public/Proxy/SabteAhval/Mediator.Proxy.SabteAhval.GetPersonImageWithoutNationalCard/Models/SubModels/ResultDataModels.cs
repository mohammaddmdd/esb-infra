namespace Mediator.Proxy.SabteAhval.GetPersonImageWithoutNationalCard.Models.SubModels
{
    public class ResultData
    {        
        public string Image { get; set; }

        public static ResultData Set(string image)
        {
            if (string.IsNullOrWhiteSpace(image))
                return null;

            return new ResultData
            {
                Image = image                
            };
        }
    }
}
