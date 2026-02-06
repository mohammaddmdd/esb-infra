
namespace Mediator.IpgApi.GeneralReverse.Models.SubModels
{
    public class ResultDataModel
    {
        public long? RefNumber { get; set; }

        public string TransDate { get; set; }

        public int? SeqNumber { get; set; }

        public string TransactionId { get; set; }

        public static ResultDataModel Set(Response response, string trxId)
        {           
            return new ResultDataModel
            {
                RefNumber = response?.RefNumber,
                SeqNumber = response?.SeqNumber,
                TransDate = response?.TransDate,
                TransactionId = trxId
            };
        }
    }
}
