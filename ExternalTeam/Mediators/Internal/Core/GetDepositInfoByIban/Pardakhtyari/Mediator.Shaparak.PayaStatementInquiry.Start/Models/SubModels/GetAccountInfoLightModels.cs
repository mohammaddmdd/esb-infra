

namespace Mediator.Shaparak.PayaStatementInquiry.Start.Models.SubModels
{
    public class GetAccountInfoLight
    {
        public string DepositNumberOrIBAN { get; set; }

        public static GetAccountInfoLight Create(string iban)
        {
            if (string.IsNullOrWhiteSpace(iban))
                return null;
            return new GetAccountInfoLight
            {
                DepositNumberOrIBAN = iban,
            };
        }
    }
}
