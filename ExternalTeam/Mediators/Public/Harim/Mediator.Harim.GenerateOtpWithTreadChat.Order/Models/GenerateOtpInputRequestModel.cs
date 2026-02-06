namespace Mediator.Harim.GenerateOtpWithTreadChat.Order.Models
{
    public class GenerateOtpInputRequest
    {
        public string CardNumber { get; set; }

        public string Amount { get; set; }

        public string TerminalTypeCode { get; set; }

        public string Action { get; set; }

        public string CardAcceptorUrl { get; set; }

        public string CardAcceptorEmail { get; set; }

        public string AcceptorTerminalId { get; set; }

        public string OtpRequesterId { get; set; }

        public string PayeeCard { get; set; }

        public string CardAcceptorName { get; set; }

        public int GetOtpType { get; set; }

        public string Acquire { get; set; }

        public static GenerateOtpInputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new GenerateOtpInputRequest
            {
                AcceptorTerminalId = inputRequest.AcceptorTerminalId,
                Action = inputRequest.Action,
                Amount = inputRequest.Amount.ToString(),
                CardAcceptorEmail = inputRequest.CardAcceptorEmail,
                CardAcceptorName = inputRequest.CardAcceptorName,
                CardAcceptorUrl = inputRequest.CardAcceptorUrl,
                CardNumber = inputRequest.CardNumber,
                OtpRequesterId = inputRequest.OtpRequesterId,
                PayeeCard = inputRequest.PayeeCard,
                TerminalTypeCode = inputRequest.TerminalTypeCode.ToString(),
                GetOtpType = inputRequest.GetOtpType,
                Acquire = inputRequest.Acquire
            };
        }
    }
}
