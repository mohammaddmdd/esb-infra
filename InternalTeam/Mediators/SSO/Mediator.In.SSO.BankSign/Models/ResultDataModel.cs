namespace Mediator.In.SSO.BankSign.Models
{
    public class ResultDataModel
    {
        public string Guid { get; set; }
        public string DemandIdentifier { get; set; }
        public string SignedData { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                Guid = response.Guid,
                DemandIdentifier = response.DemandIdentifier,
                SignedData = response.SignedData
            };
        }
    }
}
