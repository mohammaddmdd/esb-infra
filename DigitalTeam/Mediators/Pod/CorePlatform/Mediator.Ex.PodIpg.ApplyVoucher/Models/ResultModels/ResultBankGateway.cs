using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultBankGateway
    {
        public long? Id { get; set; }

        public string Type { get; set; }

        public string MerchantCode { get; set; }

        public string TerminalCode { get; set; }

        public static ResultBankGateway Create(ResponseBankGatewaySrv data)
        {
            if (data == null)
                return null;

            return new ResultBankGateway()
            {
                Id = data.Id,
                Type = data.Type,
                MerchantCode = data.MerchantCode,
                TerminalCode = data.TerminalCode,
            };
        }
    }
}
