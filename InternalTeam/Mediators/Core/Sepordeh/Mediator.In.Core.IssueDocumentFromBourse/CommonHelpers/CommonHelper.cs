using Mediator.In.Core.IssueDocumentFromBourse.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.IssueDocumentFromBourse.CommonHelpers
{
    public class CommonHelper
    {
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            if (!inputRequestModel.DocumentItem.Any())
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "inputRequestModel.DocumentItem", ParamPath = "inputRequestModel.DocumentItem" } });
       
            if(inputRequestModel.DocumentItem.Any(x=> x.IsDebtor == null))
            {
                var errorList = new List<ErrorItem>();
                for (int i = 0;i< inputRequestModel.DocumentItem.Count;i++)
                {
                    if (inputRequestModel.DocumentItem[i].IsDebtor == null)
                        errorList.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "IsDebtor", ParamPath = $"DocumentItem[{i}].IsDebtor" });
                }
                if(errorList.Count > 0)
                     throw new MediatorException("Invalid input", 1038, errorList);

            }

        }
    }
}
