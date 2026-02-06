using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.CreateMandate.Models
{
    public class ResultDataModel
    {
        public string UniqueNumber { get; set; }
        public string RecordVersion { get; set; }

        public static ResultDataModel Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new ResultDataModel
            {
                UniqueNumber = responseModel.UniqueNumber,
                RecordVersion = responseModel.RecordVersion
            };
        }

        public static List<ErrorItem> GenerateErrorListItem(ErrorResponseModel errorResponseModel)
        {
            if (errorResponseModel == null || errorResponseModel.Errors == null)
                return null;

            var errorListItem = new List<ErrorItem>();
            foreach (var validation in errorResponseModel?.Errors)
            {
                foreach (var item in validation.Value)
                {
                    var pName = validation.Key?.Split('.').ToList();
                   
                    string newParamPath;
                    if (pName.FirstOrDefault().ToLower().Equals("$", System.StringComparison.InvariantCultureIgnoreCase))
                    {
                        pName.RemoveAt(0);
                        newParamPath = string.Join(".", pName);
                    }
                    else
                        newParamPath = validation.Key;

                    errorListItem.Add(new ErrorItem { Code = 0, Desc = item, ParamPath = char.ToUpper(newParamPath[0]) + newParamPath.Substring(1), ParamName = char.ToUpper(pName.LastOrDefault()[0]) + pName.LastOrDefault().Substring(1) });
                }
            }
            return errorListItem;
        }
    }

}


