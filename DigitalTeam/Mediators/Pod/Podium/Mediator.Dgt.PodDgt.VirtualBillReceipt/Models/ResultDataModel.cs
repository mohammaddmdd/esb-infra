namespace Mediator.Dgt.PodDgt.VirtualBillReceipt.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }
        public int? Count { get; set; }
        public string Ott { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null) return null;

            return new ResultData()
            {
                Ott = string.IsNullOrWhiteSpace(response.Ott) ? null : response.Ott,
                ReferenceNumber = string.IsNullOrWhiteSpace(response.ReferenceNumber) ? null : response.ReferenceNumber,
                Count = response.Count,
            };
        }
    }
}