namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Business.Models
{
    public class OutputRequestBlockCredit
    {
        public string TransactionId { get; set; }

        public string HashCode { get; set; }

        public decimal Amount { get; set; }

        public string Currency { get; set; }

        public string PaymentTerminalType { get; set; }

        public string RedirectUrl { get; set; }

        public string Gateway { get; set; }

        public bool? NeedSendVerificationSms { get; set; }

        public bool? IsCreditBlockPocket { get; set; }

        public string DocumentDescription { get; set; }

        public bool? AutoVerify { get; set; }

        public string GroupType { get; set; }

        public static OutputRequestBlockCredit Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
            {
                return null;
            }

            return new OutputRequestBlockCredit
            {
                TransactionId = inputRequest.TransactionId,
                Amount = inputRequest.BlockAmount,
                Currency = inputRequest.Currency,
                AutoVerify = inputRequest.AutoVerify,
                DocumentDescription = inputRequest.Description,
                Gateway = inputRequest.GateWay,
                GroupType = inputRequest.GroupType,
                HashCode = inputRequest.HashCode,
                IsCreditBlockPocket = inputRequest.IsCreditBlockPocket,
                NeedSendVerificationSms = inputRequest.NeedSendVerificationSms,
                PaymentTerminalType = inputRequest.PaymentTerminalType,
                RedirectUrl = inputRequest.RedirectUrl
            };
        }
    }
}
