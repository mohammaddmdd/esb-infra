using Mediator.In.Core.UpdateDDCO.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;


namespace Mediator.In.Core.UpdateDDCO.Helpers
{
    public class Validator
    {
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            
            if (!string.IsNullOrEmpty(inputRequestModel.PreNotificationDate) &&
               inputRequestModel.PreNotificationDate.ToLower() != "empty"  && 
                !IsPersianDateValid( inputRequestModel.PreNotificationDate))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "PreNotificationDate" } });

            if (!string.IsNullOrEmpty(inputRequestModel.RequestCollectionDate) &&
                inputRequestModel.RequestCollectionDate.ToLower() != "empty" &&
                !IsPersianDateValid(inputRequestModel.RequestCollectionDate))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "RequestCollectionDate" } });

        }

        private static bool IsPersianDateValid(string inputDate)
        {
            try
            {
            Match match;
            var switchParamRegex = new Regex("\\(.*\\)");
            var patternItem = "(YYYY/MM/DD)";
            match = switchParamRegex.Match(patternItem);

            if (!PersianDateTimeHelper.TryParse(inputDate, out _))
                return false;

            var pdatetimeFormat = match.Groups[0].ToSafeString().Replace(")", "").Replace("(", ""); 
                

            if (!string.IsNullOrWhiteSpace(pdatetimeFormat))
            {
                
                if (pdatetimeFormat.Length != inputDate.Length ||
                    pdatetimeFormat.Split('/').Length != inputDate.Split('/').Length )
                    return false;

                pdatetimeFormat = pdatetimeFormat
                    .Replace("\\", "|")
                    .Replace("/", "|")
                    .Replace("-", "|")
                    .Replace(":", "|")
                    .Replace(".", "|");

                inputDate = inputDate
                    .Replace("\\", "|")
                    .Replace("/", "|")
                    .Replace("-", "|")
                    .Replace(":", "|")
                    .Replace(".", "|");

                var pdatetimeFormatArr = pdatetimeFormat.Split('|');
                var inputDateArr = inputDate.Split('|');

                if (pdatetimeFormatArr.Length != inputDateArr.Length ||
                    pdatetimeFormatArr.Where((t, j) => t.Length != inputDateArr[j].Length).Any())
                    return false;

            }
            return true;
            }
            catch (System.Exception)
            {
                return false;
            }
        }
    }
}
