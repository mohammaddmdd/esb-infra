namespace Mediator.In.Charging.ReserveTransaction.Models
{
    public class ResultDataModel
    {
        public string ClientGuid { get; set; }
        public string ProductItems { get; set; }
        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                ClientGuid = response.Guid,
                ProductItems = response.ProductItems
            };
        }
    }

   
}
