using Mediator.In.Core.AddSignatureFormulaToDeposit.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.AddSignatureFormulaToDeposit.Helpers
{
    public class CommonHelper
    {
        public static List<ErrorItem> ValidateInputRequest(InputRequestModel inputRequest)
        {
            var errorList = new List<ErrorItem>();
            if (inputRequest.IdentificationDocs.Any())
            {
                for (int i = 0; i < inputRequest.IdentificationDocs.Count; i++)
                {
                    if (string.IsNullOrEmpty(inputRequest.IdentificationDocs[i]))
                    {
                        errorList.Add(new ErrorItem { Code = 2941, ParamName = $"IdentificationDocs", ParamPath = $"IdentificationDocs[{i}]" });
                    }
                    else if (inputRequest.IdentificationDocs[i].Any(ch => !char.IsDigit(ch)))
                    {
                        errorList.Add(new ErrorItem { Code = 1038, ParamName = $"IdentificationDocs", ParamPath = $"IdentificationDocs[{i}]" });
                    }
                }
            }
            else
                errorList.Add(new ErrorItem { Code = 2941, ParamName = $"IdentificationDocs", ParamPath = $"IdentificationDocs" });

            return errorList;
        }
    }
}
