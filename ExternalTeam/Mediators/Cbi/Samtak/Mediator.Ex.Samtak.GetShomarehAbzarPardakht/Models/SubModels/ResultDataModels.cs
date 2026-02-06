
namespace Mediator.Ex.Samtak.GetShomarehAbzarPardakht.Models.SubModels
{
    public class ResultData
    {
        public string GetShomarehAbzarPardakht { get; set; }

        internal static ResultData Create(Response response)
        {             
            if(string.IsNullOrWhiteSpace(response?.ReturnContent)) return null;

            return new ResultData
            {
                GetShomarehAbzarPardakht = response.ReturnContent
            };
        }
    }
}
