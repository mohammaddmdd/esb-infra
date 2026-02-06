using System.ComponentModel;
using System.Collections.Generic;
using Mediator.Ex.Bi.CardReports.Helpers;

namespace Mediator.Ex.Bi.CardReports.Models
{
    public class OutputRequest
    {
        [Description("تاریخ از")]
        public long DATE_FROM { get; set; }

        [Description("تاریخ تا")]
        public long DATE_TO { get; set; }

        [Description("زمان از")]
        public long? V_TIME_FROM { get; set; }

        [Description("زمان تا")]
        public long? V_TIME_TO { get; set; }

        [Description("شماره کارت")]
        public string V_CARD_NUMBER { get; set; }

        [Description("شماره پیگیری")]
        public string V_SRC_TRNSEQCNTR { get; set; }


        [Description("شماره ارجاع")]
        public string V_NETWORK_REF_ID { get; set; }

        [Description("مبدا نمایش خروجی")]
        public string V_OFFSET { get; set; }

        [Description("تعداد رکوردها از مبدا")]
        public string V_FETCH { get; set; }

        [Description("از مبلغ")]
        public long? V_AMOUNT_F { get; set; }

        [Description("تا مبلغ")]
        public long? V_AMOUNT_T { get; set; }

        internal static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            var outputDictionary = new Dictionary<string, string>
            {
                {nameof(DATE_TO),inputRequest.DateTo },
                {nameof(DATE_FROM),inputRequest.DateFrom },
                {nameof(V_CARD_NUMBER),inputRequest.CardNumber }
            };
            CommonHelpers.CheckNull(outputDictionary, nameof(V_NETWORK_REF_ID), inputRequest.ReferenceNumber);
            CommonHelpers.CheckNull(outputDictionary, nameof(V_SRC_TRNSEQCNTR), inputRequest.SeqCounter);
            CommonHelpers.CheckNull(outputDictionary, nameof(V_TIME_FROM), inputRequest.TimeFrom);
            CommonHelpers.CheckNull(outputDictionary, nameof(V_TIME_TO), inputRequest.TimeTo);
            CommonHelpers.CheckNull(outputDictionary, nameof(V_OFFSET), inputRequest.Offset);
            CommonHelpers.CheckNull(outputDictionary, nameof(V_FETCH), inputRequest.Fetch);
            CommonHelpers.CheckNull(outputDictionary, nameof(V_AMOUNT_F), inputRequest.FromAmount);
            CommonHelpers.CheckNull(outputDictionary, nameof(V_AMOUNT_T), inputRequest.ToAmount);
            return outputDictionary;
        }
    }
}
