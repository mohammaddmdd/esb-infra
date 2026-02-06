using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResultModels
{
    public class ResultFeeItem
    {
        public string FeeItemDescription { get; set; }

        public long? FeeType { get; set; }

        public bool? Refundable { get; set; }

        public string CmsFormula { get; set; }

        public string FeeTypeDescription { get; set; }

        public List<ResultFeeItemTopic> FeeItemTopic { get; set; }

        public static ResultFeeItem Create(ResponseFeeItem data)
        {
            if (data is null)
                return null;

            return new ResultFeeItem()
            {
                FeeItemDescription = data.FeeItemDesc,
                FeeType = data.FeeType,
                Refundable = data.Refundable,
                CmsFormula = data.CmsFormula,
                FeeTypeDescription = data.FeeTypeDescription,
                FeeItemTopic = data.FeeItemTopicVos?.Select(ResultFeeItemTopic.Create).ToList()
            };
        }
    }
}
