using Mediator.Cms.ExtendCardExpireDate.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Cms.ExtendCardExpireDate.Helper
{
    public static class MediatorExtensions
    {
        public static void AddIfNotNull(this Dictionary<string, string> query, string keyName, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                query.Add(keyName, value);
            }
        }

        public static bool IsBadRequest(InputRequestModel model, string appliedFeeAmount)
        {
            if (!string.IsNullOrEmpty(model.ExpireDate))
            {
                try
                {
                    var expireDate = model.ExpireDate.ToGregorianDate();
                }
                catch
                {
                    return true;
                }
            }
            return
                (model.FeePayType != 2 && model.FeePayType != 4) ||
                (model.ApplyFeeDiscount && appliedFeeAmount == null) || //model.AppliedFeeAmount == 0) ||
                (model.ApplyFeeDiscount && (model.DiscountCause < 1 || model.DiscountCause > 8));
        }
    }
}
