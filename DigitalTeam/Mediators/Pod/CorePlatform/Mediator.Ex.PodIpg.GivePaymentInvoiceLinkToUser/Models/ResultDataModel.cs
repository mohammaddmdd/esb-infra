
namespace Mediator.Ex.PodIpg.GivePaymentInvoiceLinkToUser.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }
        public int Count { get; set; }
        public string Ott { get; set; }

        public static ResultData Set(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                Count = response.Count,
                Ott = string.IsNullOrWhiteSpace(response.Ott) ? null: response.Ott,
                ReferenceNumber = string.IsNullOrWhiteSpace(response.ReferenceNumber) ? null : response.ReferenceNumber ,
            };
        }
    }
}
