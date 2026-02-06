using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using Mediator.Core.GetBailInfo.Models;

namespace Mediator.Core.GetBailInfo.Helper
{
    internal class Validators
    {
        public static void BadRequest(InputRequestModel requestModel)
        {
            if (string.IsNullOrEmpty(requestModel.GuaranteeNo) &&
                   string.IsNullOrEmpty(requestModel.NationalCode) &&
                   string.IsNullOrEmpty(requestModel.CentralBankCode))
            {
                throw new MediatorException("اطلاعات ورودي اشتباه مي باشد.", 1038);
            }
        }
    }
}
