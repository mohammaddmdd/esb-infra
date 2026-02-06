using Mediator.In.Core.AddToIssueGuaranteeFile.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.AddToIssueGuaranteeFile.Helpers
{
    public class Validations
    {
        public static void ValidateRequest( InputRequestModel request)
        {
            string paramName;
            var errorList = new List<ErrorItem>();
            if (IsBadRequest(request, out paramName))
            {
                errorList.Add(new ErrorItem { Code = 1038, ParamName = paramName, ParamPath = paramName });
            }
            
            if (request.SignerRelationTypeId != null && request.SignerRelationTypeId.Any())
            {
                for (int i = 0; i < request.SignerRelationTypeId.Count; i++)
                {
                    if (string.IsNullOrEmpty(request.SignerRelationTypeId[i]))
                    {
                        errorList.Add(new ErrorItem { Code = 1038, ParamName = $"SignerRelationTypeId", ParamPath = $"SignerRelationTypeId[{i}]" });
                    }
                    else if (request.SignerRelationTypeId[i].Any(ch => !char.IsDigit(ch)))
                    {
                        errorList.Add(new ErrorItem { Code = 1038, ParamName = $"SignerRelationTypeId", ParamPath = $"SignerRelationTypeId[{i}]" });
                    }
                }
            }

            if(errorList.Any())
                throw new MediatorException("IdentificationDocsNotValid", 1038, errorList);

        }

        public static bool IsBadRequest(InputRequestModel request, out string paramName)
        {
            paramName = "";
            if (!string.IsNullOrEmpty(request.PreferredRate) && !int.TryParse(request.PreferredRate, out _))
            {
                paramName = "PreferredRate";
                return true;
            }
            return false;
        }
    }
}
