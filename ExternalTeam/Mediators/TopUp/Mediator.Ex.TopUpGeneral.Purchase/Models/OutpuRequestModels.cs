using Mediator.Ex.TopUpGeneral.Purchase.Models.SubModels;
using Mediator.Ex.TopUpGeneral.Purchase.Shares;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.TopUpGeneral.Purchase.Models
{
    #region Ebtekar
    public class EbtekarOutputRequest
    {
        /// <summary>
        /// شماره همراه مشتری
        /// </summary>        
        public string PhoneNumber { get; set; }

        /// <summary>
        /// مبلغ مورد نظر برای شارژ
        /// </summary>        
        public long Amount { get; set; }

        /// <summary>
        /// شماره خرید که برای رهگیری فرآیند شارژ مستقیم مورد استفاده قرار میگیرد
        /// </summary>        
        public string ExtSaleID { get; set; }

        /// <summary>
        /// شرح خرید که از سوی اپراتور
        /// </summary>                
        public string SaleDescription { get; set; }

        /// <summary>
        /// اپراتور 
        /// </summary>        
        public string Operator { get; set; }

        /// <summary>
        /// کد مدرک شناسایی
        /// </summary>                
        public string CardNo { get; set; }

        /// <summary>
        /// نوع مدرک شناسایی
        /// </summary>        
        public string CardType { get; set; }

        /// <summary>
        /// نوع درگاه فروش
        /// </summary>       
        public string ChannelID { get; set; }
    }

    public class EbtekarChargeDataOutputRequest : EbtekarOutputRequest
    {
        /// <summary>
        /// نوع شارژ درخواستی
        /// </summary>        
        public string ChargeType { get; set; }

        public static EbtekarChargeDataOutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest is null || inputRequest.Ebtekar is null) return null;

            return new EbtekarChargeDataOutputRequest
            {
                PhoneNumber = inputRequest.MobileNumber,
                Amount = inputRequest.Amount,
                ExtSaleID = inputRequest.Ebtekar.ExtSaleID,
                SaleDescription = inputRequest.Ebtekar.SaleDescription,
                Operator = inputRequest.Ebtekar.Operator,
                ChargeType = inputRequest.ProductId,
                CardNo = inputRequest.Ebtekar.CardNo,
                CardType = inputRequest.Ebtekar.CardType,
                ChannelID = inputRequest.Ebtekar.ChannelID,
            };
        }
    }

    public class EbtekarInternetPackDataOutputRequest : EbtekarOutputRequest
    {
        /// <summary>
        /// نوع شارژ درخواستی
        /// </summary>        
        public string PackType { get; set; }

        public static EbtekarInternetPackDataOutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest is null || inputRequest.Ebtekar is null) return null;

            return new EbtekarInternetPackDataOutputRequest
            {
                PhoneNumber = inputRequest.MobileNumber,
                Amount = inputRequest.Amount,
                ExtSaleID = inputRequest.Ebtekar.ExtSaleID,
                SaleDescription = inputRequest.Ebtekar.SaleDescription,
                Operator = inputRequest.Ebtekar.Operator,
                PackType = inputRequest.ProductId,
                CardNo = inputRequest.Ebtekar.CardNo,
                CardType = inputRequest.Ebtekar.CardType,
                ChannelID = inputRequest.Ebtekar.ChannelID,
            };
        }
    }

    #endregion

    #region ParsianTopup

    public class ParsianOutputRequest
    {        
        public string MobileNoSender { get; set; }

        public string MobileNumber { get; set; }
       
        public long Amount { get; set; }
                
        public long ReferenceId { get; set; }

        public string ProductName { get; set; }

        public string OptionalMerchantData { get; set; }

        public string CardNumber { get; set; }

        public int TerminalNo { get; set; }

        public TerminalType TerminalType { get; set; }

        public OperatorType OperatorName { get; set; }

        public static ParsianOutputRequest Set(InputRequest inputRequest, string parsianTopupTerminalNo)
        {
            if (inputRequest is null || inputRequest.ParsianTopup is null) return null;
            
            return new ParsianOutputRequest
            {
                MobileNoSender = inputRequest.ParsianTopup.MobileNoSender,
                MobileNumber = inputRequest.MobileNumber,
                OptionalMerchantData = inputRequest.ParsianTopup.OptionalMerchantData,
                CardNumber = inputRequest.ParsianTopup.CardNumber,
                TerminalNo = parsianTopupTerminalNo.ToSafeInt(),
                TerminalType = (TerminalType)Enum.Parse(typeof(TerminalType),inputRequest.ParsianTopup.TerminalType),
                OperatorName = (OperatorType)Enum.Parse(typeof(OperatorType), inputRequest.ParsianTopup.OperatorName),
                ProductName = inputRequest.ProductId,
                Amount = inputRequest.Amount,
                ReferenceId = inputRequest.ReferenceId.ToSafeLong()                
            };
        }

    }
    #endregion

   
}
