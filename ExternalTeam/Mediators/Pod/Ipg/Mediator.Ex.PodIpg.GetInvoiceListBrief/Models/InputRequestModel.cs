using System.Linq;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models
{
    public class InputRequest
    {
        [Description("شناسه فاکتور")]
        public string Id { get; set; }

        [Description("شماره قبض")]
        public string BillNumber { get; set; }

        [Description("شماره کد شده ی قبض")]
        public string UniqueNumber { get; set; }

        public string TrackerId { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public bool? IsCanceled { get; set; }

        public bool? IsPayed { get; set; }

        public bool? IsClosed { get; set; }

        public bool? IsWaiting { get; set; }

        [Description("کد صنف")]
        public string GuildCode { get; set; }

        [Description("شماره ارجاع")]
        public string ReferenceNumber { get; set; }

        [Description("شناسه کاربری مشتری")]
        public string BusinessId { get; set; }

        [Description("شماره ترمینال کسب و کار")]
        public string TerminalNumber { get; set; }

        [Description("شناسه کاربری مشتری")]
        public string UserId { get; set; }

        [Description("کد ملی مشتری")]
        public string NationalCode { get; set; }

        [Description("شماره موبایل مشتری")]
        public string CellphoneNumber { get; set; }

        [Description("ایمیل مشتری")]
        public string Email { get; set; }

        [Description("شماره کارت مشتری")]
        public string DebitCardNumber { get; set; }

        [Description("عبارت برای جستجو")]
        public string Query { get; set; }

        public string FirstId { get; set; }

        public string LastId { get; set; }

        [Description("لیست شماره محصولات")]
        public List<string> ProductIdList { get; set; }

        [Description("مبلغ پرداخت شده از")]
        public string PayableAmountFrom { get; set; }

        [Description("مبلغ پرداخت شده تا")]
        public string PayableAmountTo { get; set; }

        [Description("روش پرداخت")]
        public string PaymentGateway { get; set; }

        [Description("وضعیت تسویه")]
        public string BillSettled { get; set; }

        [Description("وضعیت قابل برداشت")]
        public string Withdrawable { get; set; }

        public string Rrn { get; set; }

        public int? Offset { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Size { get; set; }


        internal void Validate()
        {
            var errorList = new List<ErrorItem>();

            if (!string.IsNullOrWhiteSpace(FromDate) && (!Regex.IsMatch(FromDate, @"^(\d{4})/(\d{2})/(\d{2}) (\d{2}):(\d{2}):(\d{2})$") || !PersianDateTimeHelper.TryParse(FromDate + ".000", out _)))
                errorList.Add(new ErrorItemWithValue { Code = 1207, ParamName = "FromDate", ParamPath = "FromDate", Values = new List<object> { FromDate } });

            if (!string.IsNullOrWhiteSpace(ToDate) && (!Regex.IsMatch(ToDate, @"^(\d{4})/(\d{2})/(\d{2}) (\d{2}):(\d{2}):(\d{2})$") || !PersianDateTimeHelper.TryParse(ToDate + ".000", out _)))
                errorList.Add(new ErrorItemWithValue { Code = 1207, ParamName = "ToDate", ParamPath = "ToDate", Values = new List<object> { ToDate } });

            if (errorList.Any())
                throw new MediatorException("InvalidDate", 1038, errorList);

            if (string.IsNullOrWhiteSpace(FirstId) && string.IsNullOrWhiteSpace(LastId) && Offset == null)
            {

                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.RequiredFieldsAreNotEnough,
                     new List<ErrorItem>
                     {
                         new ErrorItemWithValue(){ Code = (int)RsCodeType.FieldHasNoValue, ParamName = nameof(FirstId), ParamPath = nameof(FirstId), Values = null },
                         new ErrorItemWithValue(){ Code = (int)RsCodeType.FieldHasNoValue, ParamName = nameof(LastId), ParamPath = nameof(LastId), Values = null },
                         new ErrorItemWithValue(){ Code = (int)RsCodeType.FieldHasNoValue, ParamName = nameof(Offset), ParamPath = nameof(Offset), Values = null },
                     });
            }
        }
    }
}
