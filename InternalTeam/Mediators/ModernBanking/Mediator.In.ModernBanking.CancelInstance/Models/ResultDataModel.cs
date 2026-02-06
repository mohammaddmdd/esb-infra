using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.CancelInstance.Models
{
    public class ResultDataModel
    {
        public static List<ErrorItem> GenerateErrorListItem(ResponseModelFailed responseModelFailed)
        {
            if (responseModelFailed == null || responseModelFailed.Validations == null) return null;
            var errorList = new List<ErrorItem>();
            foreach (var validation in responseModelFailed.Validations)
                foreach (var item in validation.Value)
                {
                    var pName = validation.Key?.Split('.').ToList();
                    string newParamPath;
                    if (pName.FirstOrDefault().ToLower().Equals("input", System.StringComparison.InvariantCultureIgnoreCase))
                    {
                        pName.RemoveAt(0);
                        newParamPath = string.Join(".", pName);
                    }
                    else
                        newParamPath = validation.Key;

                    errorList.Add(new ErrorItem { Code = 1038, Desc = item, ParamPath = newParamPath, ParamName = pName.LastOrDefault() });
                }
            return errorList;
        }

    }


}

