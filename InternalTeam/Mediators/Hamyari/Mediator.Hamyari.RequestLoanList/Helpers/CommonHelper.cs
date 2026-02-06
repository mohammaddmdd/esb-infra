using Mediator.Hamyari.RequestLoanList.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MBSModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Hamyari.RequestLoanList.Helpers
{
    public class CommonHelper
    {
        public static async Task<List<ErrorItem>> IsBadRequest(InputRequestModel requestItem)
        {
            var errors = new List<ErrorItem>();
            if (!Enum.IsDefined(typeof(PanelType), requestItem.PanelType))
            {
                errors.Add(new ErrorItem() { Code = 1038, ParamName = "PanelType", ParamPath = "PanelType" });
            }
            return errors;
        }
        public static List<ErrorItem> SetErrorList(ErrorResponse response)
        {
            var errorList = new List<ErrorItem>();
            foreach (var error in response.ModelStateErrors)
            {
                if (error.Value?.Count() > 0)
                {
                    errorList.Add(new ErrorItem()
                    {
                        Code = 1038,
                        Desc = error.Value.FirstOrDefault(),
                        ParamName = error.Key,
                        ParamPath = error.Key,
                    });
                }
            }
            return errorList;
        }
    }
}
