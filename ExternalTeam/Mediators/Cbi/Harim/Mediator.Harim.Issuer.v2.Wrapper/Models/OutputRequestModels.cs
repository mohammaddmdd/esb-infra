using Mediator.Harim.Issuer.v2.Wrapper.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.ComponentModel;

namespace Mediator.Harim.Issuer.v2.Wrapper.Models
{
    public class OutputRequest
    {
        [Description("کد پیگیری ارسال")]        
        public string Trace { get; set; }

        [Description("شناسه ارتباطی")]        
        public string CorrelationId { get; set; }

        [Description("اطلاعات کارت به صورت رمزنگاری شده")]        
        public InputOtpRequestData OtpRequestData { get; set; }

        [Description("مبلغ تراکنش")]        
        public string Amount { get; set; }

        [Description("شماره پذیرنده کارت")]        
        public string Acquire { get; set; }

        [Description("کد نوع پایانه")]        
        public string TerminalTypeCode { get; set; }

        [Description("کد پردازش تراکنش")]        
        public string PrCode { get; set; }

        [Description("کد نوع کسب و کار پذیرنده کارت")]        
        public string Mcc { get; set; }
        
        public string CardAcceptorId { get; set; }

        public string CardAcceptorName { get; set; }

        public string CardAcceptorUrl { get; set; }

        public string CardAcceptorEmail { get; set; }

        public string CardAcceptorTel { get; set; }

        public string AcceptorTerminalId { get; set; }

        public string OtpRequesterId { get; set; }

        public static OutputRequest Set(InputRequest requestItem, InputOtpRequestData inputOtpRequestData)
        {
            if (requestItem == null)
                return null;

            return new OutputRequest
            {
                Trace = requestItem.Trace,
                CorrelationId = requestItem.CorrelationId,
                OtpRequestData = inputOtpRequestData,
                Amount = requestItem.Amount,
                Acquire = requestItem.Acquire,
                TerminalTypeCode = requestItem.TerminalTypeCode,
                PrCode = requestItem.PrCode,
                Mcc = requestItem.Mcc,
                CardAcceptorId = requestItem.CardAcceptorId,
                CardAcceptorName = requestItem.CardAcceptorName.ToSafeString(),
                CardAcceptorUrl = requestItem.CardAcceptorUrl.ToSafeString(),
                CardAcceptorEmail = requestItem.CardAcceptorEmail.ToSafeString(),
                CardAcceptorTel = requestItem.CardAcceptorTel.ToSafeString(),
                OtpRequesterId = requestItem.OtpRequesterId,
                AcceptorTerminalId = requestItem.AcceptorTerminalId
            };
        }
    }
}
