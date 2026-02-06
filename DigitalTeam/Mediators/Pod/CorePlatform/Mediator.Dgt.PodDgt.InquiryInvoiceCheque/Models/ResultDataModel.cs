namespace Mediator.Dgt.PodDgt.InquiryInvoiceCheque.Models
{
    public class ResultData
    {
        public bool? Result { get; set; }

        public int? Count { get; set; }

        public string ReferenceNumber { get; set; }

        public string Ott { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = response.Result
            };
        }
    }
}