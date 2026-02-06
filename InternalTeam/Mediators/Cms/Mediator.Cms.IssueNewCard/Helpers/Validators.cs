using Mediator.Cms.IssueNewCard.Models;
using Microsoft.IdentityModel.Tokens;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Cms.IssueNewCard.Helper
{
    internal class Validators
    {
        public static async Task RequestValidation(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequestModel model)
        {
            if (!string.IsNullOrEmpty(model.TransactionId))
            {
                var (success, rsCode) = await requestManager.CheckTransactionIdFormat(model.TransactionId, dispatcherMessage.Client);
                if (!success)
                    throw new MediatorException("InvalidTrxFormat", rsCode);
            }

            var errorItems = new List<ErrorItem>();

            if (!string.IsNullOrEmpty(model.ExpireDate))
            {
                try
                {
                    var expireDate = model.ExpireDate.ToGregorianDate();
                }
                catch
                {
                    errorItems.Add(new ErrorItem { Code = 1038, ParamName = "ExpireDate" });
                }
            }

            var applyFeeDiscount = model.ApplyFeeDiscount;

            if (applyFeeDiscount)
            {
                if (!string.IsNullOrEmpty(model.DiscountCause.ToString()))
                {
                    if ((int)model.DiscountCause == 8)
                    {
                        if (string.IsNullOrEmpty(model.DiscountDescription))
                        {
                            errorItems.Add(new ErrorItem { Code = 2941, ParamName = "DiscountDescription" });
                        }
                    }
                }
                if (string.IsNullOrEmpty(model.DiscountCause.ToString()))
                {
                    errorItems.Add(new ErrorItem { Code = 2941, ParamName = "DiscountCause" });
                }

            }

            if (errorItems.Any())
            {
                throw new MediatorException("RequestModelValidation", 1038, errorItems);
            }
        }
    }
}
