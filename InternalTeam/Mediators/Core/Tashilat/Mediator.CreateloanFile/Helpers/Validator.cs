using Mediator.CreateloanFile.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.CreateloanFile.Helpers
{
    public static class Validator
    {
        public static void ValidateRequest(RequestModel requestModel)
        {
            var errorItems = new List<ErrorItem>();
            errorItems.AddRange(requestModel.Date.ValidatePersianDateList(nameof(requestModel.Date)));
            errorItems.AddRange(requestModel.Interest.ValidateNumericStringList(nameof(requestModel.Interest)));
            errorItems.AddRange(requestModel.PeriodAmount.ValidateNumericStringList(nameof(requestModel.PeriodAmount)));
            errorItems.AddRange(requestModel.Guarantor.ValidateNumericStringList(nameof(requestModel.Guarantor)));
            errorItems.AddRange(requestModel.GuaranteePercent.ValidateNumericStringList(nameof(requestModel.GuaranteePercent)));
            if (errorItems.Count > 0)
            {
                throw new MediatorException("Invalid input request.", 1038, errorItems);
            }
        }

        private static List<ErrorItem> ValidatePersianDateList(this List<string> dates, string collectionName, int wrongInputRsCode = 1038, int requiredInputRsCode = 3064)
        {
            var errorItems = new List<ErrorItem>();

            if (dates.AnyNotNull())
            {
                for (int i = 0; i < dates.Count; i++)
                {
                    if (string.IsNullOrEmpty(dates[i]))
                    {
                        errorItems.Add(new ErrorItem { Code = requiredInputRsCode, ParamName = collectionName, ParamPath = $"{collectionName}[{i}]" });
                    }
                    else if (!dates[i].IsPersianDateValid())
                    {
                        errorItems.Add(new ErrorItem { Code = wrongInputRsCode, ParamName = collectionName, ParamPath = $"{collectionName}[{i}]" });
                    }
                }
            }
            return errorItems;
        }

        private static List<ErrorItem> ValidateNumericStringList(this List<string> numbers, string collectionName, int wrongInputRsCode = 1038, int requiredInputRsCode = 3064)
        {
            var errorItems = new List<ErrorItem>();

            if (numbers.AnyNotNull())
            {
                for (int i = 0; i < numbers.Count; i++)
                {
                    if (string.IsNullOrEmpty(numbers[i]))
                    {
                        errorItems.Add(new ErrorItem { Code = requiredInputRsCode, ParamName = collectionName, ParamPath = $"{collectionName}[{i}]" });
                    }
                    else if (numbers[i].Any(ch => !char.IsDigit(ch)))
                    {
                        errorItems.Add(new ErrorItem { Code = wrongInputRsCode, ParamName = collectionName, ParamPath = $"{collectionName}[{i}]" });
                    }
                }
            }
            return errorItems;
        }
    }
}
