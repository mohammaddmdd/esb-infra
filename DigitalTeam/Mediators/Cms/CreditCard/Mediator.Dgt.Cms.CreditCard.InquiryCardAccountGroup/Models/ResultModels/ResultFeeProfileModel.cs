using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResultModels
{
    public class ResultFeeProfile
    {
        public string Name { get; set; }

        public bool? Enabled { get; set; }

        public string ApplyDate { get; set; }

        public string ExpirationDate { get; set; }

        public List<ResultFeeItem> FeeItem { get; set; }

        public long? OwnerType { get; set; }

        public long? Code { get; set; }

        public static ResultFeeProfile Create(ResponseFeeProfile data)
        {
            if (data is null)
                return null;

            return new ResultFeeProfile()
            {
                Code = data.Code,
                Name = data.Name,
                Enabled = data.Enabled,
                ApplyDate = data.ApplyDate,
                ExpirationDate = data.ExpirationDate,
                OwnerType = data.OwnerType,
                FeeItem = data.FeeItemValueObjects?.Select(ResultFeeItem.Create).ToList()
            };
        }
    }
}
