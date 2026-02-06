using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ard.GetToken
{
    public class GetTokenRequest
    {
        [Description("مبلغ")]
        public long Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("زمان ارسال درخواست")]
        public string ClientTimeStamp { get; set; }


        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("آدرس بازگشت از درگاه")]
        public string RedirectAddress { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شماره حساب مبدا")]
        public string SrcAccNo { get; set; }

        //[JsonProperty(Required = Required.Always)]
        //[Description("لیست حساب‌های مقصد")]
        public List<DestinationAccountInformation> DestAccList { get; set; }

        [Description("شماره حساب واسط")]
        public string EscrowAccNo { get; set; }

        [Description("شناسه پرداخت (از مبدا به واسط)")]
        public string PaymentId { get; set; }

        [Description("شناسه پرداخت (از واسط به مقصد)")]
        public string SecondPaymentId { get; set; }

        public int Version => DocumentItemList != null && DocumentItemList.Any() ? 2 : 1;


        public void ValidateRequest()
        {
            if (Version == 2)
            {
                if (DocumentItemList.Any(a => a.Amount <= 0) || Amount <= 0)
                    throw new MediatorException("Invalid InputAmount v2.", 1685);

                if (DocumentItemList.Sum(a => a.Amount) != Amount)
                    throw new MediatorException("TotalAmount and destination amount does not match v2.", 1686);

                if (DocumentItemList.Any(a => string.IsNullOrWhiteSpace(a.DestinationAccountNumber)))
                    throw new MediatorException("Invalid input Data. DestinationAccountNumber", 1038);

                if (DocumentItemList.Any(a => string.IsNullOrWhiteSpace(a.EscrowAccountNumber)) &&
                    DocumentItemList.Any(a => !string.IsNullOrWhiteSpace(a.EscrowAccountNumber)))
                    throw new MediatorException("Invalid input Data. EscrowAccountNumber", 1038);
            }
            else
            {
                if (DestAccList == null || !DestAccList.Any())
                    throw new MediatorException("Invalid Input value of DestAccList", 1038);

                if (Amount <= 0 || DestAccList.Any(d => d.Amount <= 0))
                    throw new MediatorException("Invalid InputAmount v1.", 1685);

                if (DestAccList.Sum(d => d.Amount) != Amount)
                    throw new MediatorException("TotalAmount and destination amount does not match v1.", 1686);
            }
        }


        public string SourceComment { get; set; }
        public string EscrowComment { get; set; }
        public List<ArdPaymentDocumentItem> DocumentItemList { get; set; }
    }

    public class DestinationAccountInformation
    {
        [Description("شماره حساب مقصد")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string AccountNumber { get; set; }

        [Description("مبلغ")]
        public long Amount { get; set; }

        [Description("شرح")]
        public string DestinationComment { get; set; }



    }


}
