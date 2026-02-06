namespace Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.CashOut.Models.OutPutRequestModels
{
    public class OutPutExtraInfoRequest
    {
        public string ItemTrxType { get; set; }

        public static OutPutExtraInfoRequest Create(string extraInfo)
        {
            if (string.IsNullOrWhiteSpace(extraInfo))
                return null;

            return new OutPutExtraInfoRequest()
            {
                ItemTrxType = extraInfo
            };
        }
    }
}