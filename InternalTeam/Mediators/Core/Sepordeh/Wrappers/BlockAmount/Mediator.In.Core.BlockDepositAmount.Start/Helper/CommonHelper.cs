using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Mediator.In.Core.BlockDepositAmount.Start.Models;

namespace Mediator.In.Core.BlockDepositAmount.Start.Helper
{
    public class CommonHelper
    {
        public static void ValidateRequest(InputRequestModel requestItem)
        {
            if (requestItem.BlockAmounts <= 0)
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "BlockAmounts" } });
        }
        public static void ValidatePassword(InputRequestModel requestItem)
        {
            if (requestItem.Haspassword && string.IsNullOrEmpty(requestItem.Password))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "Password" } });
        }
    }
}
