using Mediator.Harim.General.v2.Shares;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Harim.General.v2.Models
{
    public class InputRequest
    {
        public string CardNumber { get; set; }

        public string Amount { get; set; }

        public string TerminalTypeCode { get; set; }

        public string Action { get; set; }

        public string MerchantId { get; set; }

        public string MerchantName { get; set; }

        public string CardAcceptorUrl { get; set; }

        public string CardAcceptorEmail { get; set; }

        public string AcceptorTerminalId { get; set; }

        public string OtpRequesterId { get; set; }

        public string PayeeCard { get; set; }

        public string CardAcceptorName { get; set; }

        public string Acquire { get; set; }

        public bool SendSMS { get; set; } = true;

        public int? GetOtpType { get; set; }

        public string CardAcceptorTel { get; set; }

        public int? PinType { get; set; }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(CardNumber))
                throw new MediatorException("CardNumberNotEntered", (int)RsCodeType.CardNumberNotEntered);

            if (!double.TryParse(CardNumber, out _) || CardNumber.Length < 16 || CardNumber.Length > 19)
                throw new MediatorException("CardNumberNotValid", (int)RsCodeType.WrongInputParameters);

            if (!string.IsNullOrWhiteSpace(OtpRequesterId) && OtpRequesterId.Length > 8)
                throw new MediatorException("OtpRequesterIdNotValid", (int)RsCodeType.InvalidBase64Length);

            if (!string.IsNullOrWhiteSpace(AcceptorTerminalId) && AcceptorTerminalId.Length > 11)
                throw new MediatorException("AcceptorTerminalIdNotValid", (int)RsCodeType.InvalidBase64Length);

            if (Action == "31" && Amount.ToSafeInt() != 0)
                throw new MediatorException("Action=31&&Amount!=0", (int)RsCodeType.InvalidInputAmount);

            if (Action == "46" && string.IsNullOrEmpty(PayeeCard))
                throw new MediatorException("Action=46&&PayeeCardNull", (int)RsCodeType.WrongInputParameters);

            if (PinType != null && (PinType != 1 && PinType != 2))
                throw new MediatorException("InvalidPinType", (int)RsCodeType.InvalidPinType);
        }
    }
}
