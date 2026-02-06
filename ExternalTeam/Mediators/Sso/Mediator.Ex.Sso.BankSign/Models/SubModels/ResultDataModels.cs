namespace Mediator.Ex.Sso.BankSign.Models.SubModels
{
    public class ResultDataModel
    {
        public string Guid { get; set; }

        public string RequestId { get; set; }

        public string SignedData { get; set; }

        public static ResultDataModel Set(Response response)
        {
            if(response == null) return null;

            return new ResultDataModel
            {
                Guid = response.Guid,
                RequestId = response.RequestId,
                SignedData = response.SignedData
            };
        }        
    }
}
