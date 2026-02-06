
using Mediator.In.ModernBanking.PayInstallmentMergedSepah.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.PayInstallmentMergedSepah.Models
{
    public class ResultData
    {
        public string TransactionDate { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionCode { get; set; }
        public static ResultData Set(SuccessResponseModel response)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                TransactionDate = response.TransactionDate,
                DocumentNumber = response.DocumentNumber,
                TransactionCode = response.TransactionCode,
            };
        }
        public static List<ErrorItem> GenerateErrorListItem(UnsuccessResponseModel unsuccessResponseModel)
        {
            var validations = unsuccessResponseModel?.Validations;
            if (validations == null || !validations.Any())
            {
                return null;
            }
            var errorItems = new List<ErrorItem>();
            foreach (var item in validations)
            {
                var name = item.Key.Contains(".") ? item.Key.Split(".").LastOrDefault() : item.Key;
                var errorItem = new ErrorItem { Desc = item.Value.FirstOrDefault(), Code = 1038, ParamName = name, ParamPath = name };
                errorItems.Add(errorItem);
            }
            return errorItems;
        }
    }
}
