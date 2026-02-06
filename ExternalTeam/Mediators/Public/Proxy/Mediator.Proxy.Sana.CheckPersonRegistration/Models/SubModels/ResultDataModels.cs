namespace Mediator.Proxy.Sana.CheckPersonRegisteration.Models.SubModels
{
    
    public class ResultData 
    {
        public bool? ResultInquiry { get; set; }

        public static ResultData Create(Response response)
        {
            if (response?.ResultData?.ResultInquiry is null)
                return null;

            return new ResultData()
            {
                ResultInquiry = response.ResultData.ResultInquiry
            };
        }
    }

    public class SanaResultData : ResultData 
    {
        public string ErrorCode { get; set; }

        public string ErrorMessage { get; set; }
    }    
}
