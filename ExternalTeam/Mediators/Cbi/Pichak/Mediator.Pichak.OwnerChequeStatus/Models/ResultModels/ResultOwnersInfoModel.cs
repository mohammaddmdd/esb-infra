using System.Linq;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;
using Mediator.Pichak.OwnerChequeStatus.Models.ResponseModels;

namespace Mediator.Pichak.OwnerChequeStatus.Models.ResultModels
{
    public class ResultOwnersInfo
    {
        [Description("مجموع مبالغ چک های برگشت خورده مشتری")]
        public long? Bounced { get; set; }

        [Description("مجموع مبالغ چک های رفع سوء اثر شده مشتری")]
        public long? Cleared { get; set; }

        [Description("کد شناسایی دارنده چک")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        public int? IdType { get; set; }

        public static ResultOwnersInfo Set(ResponseOwnersInfo responseOwnersInfo)
        {
            if (responseOwnersInfo == null)
                return null;

            return new ResultOwnersInfo
            {
                Bounced = responseOwnersInfo.Bounced,
                Cleared = responseOwnersInfo.Cleared,
                IdCode = responseOwnersInfo.IdCode,
                IdType = responseOwnersInfo.IdType
            };
        }
    }
}
