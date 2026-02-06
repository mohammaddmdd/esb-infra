
namespace Mediator.Ex.Sana.CheckPersonRegisteration.Models.SubModels
{
    public class ResultData
    {
        public bool? ResultInquiry { get; set; }

        public static ResultData Set(Response response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                ResultInquiry = response.ResultValue
            };
        }
    }
}
