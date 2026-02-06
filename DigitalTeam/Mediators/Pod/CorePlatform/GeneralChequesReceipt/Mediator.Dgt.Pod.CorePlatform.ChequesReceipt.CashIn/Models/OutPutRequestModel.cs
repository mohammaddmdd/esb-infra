using Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.CashIn.Models.OutPutRequestModels;

namespace Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.CashIn.Models
{
    public class OutPutRequestModel
    {

        public long Amount { get; set; }

        public string DestinationIban { get; set; }

        public string SourceIban { get; set; }

        public string SayadId { get; set; }

        public OutPutExtraInfoRequest ExtraInfo { get; set; }

        public string TransactionId { get; set; }

        public static OutPutRequestModel Create(InputRequest data,string extraInfo)
        {
            if (data == null)
                return null;

            return new OutPutRequestModel()
            {
               Amount = data.Amount,
               DestinationIban = data.DestinationIban,
               SayadId = data.SayadId,
               SourceIban = data.SourceIban ,
               TransactionId = data.TransactionId ,
               ExtraInfo = OutPutExtraInfoRequest.Create(extraInfo)
            };
        }

    }
}
