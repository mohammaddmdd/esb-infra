using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Cms.InsertCardPrintingRequest.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> GenerateQueryStringRequest(string username, string password, InputRequestModel requestModel)
        {
            return new Dictionary<string, string>
                {
                   { "serviceName","insertCardPrintingRequest"},
                   { "userName", username},
                   { "password",password},
                   { "cardPAN", requestModel.CardNumber },
                   { "address", requestModel.Address },
                   { "description", requestModel.Description },
                   { "postalCode", requestModel.PostalCode },
                   { "mobileNumber", requestModel.MobileNumber },
                   { "branchCode", requestModel.BranchCode },
                   { "confirmationCode", requestModel.ConfirmationCode },
                   { "stateName", requestModel.StateName },
                   { "stateCapitalName", requestModel.StateCapitalName },
                   { "cityName", requestModel.CityName },
                   { "plaque", requestModel.Plaque },
                   { "unit", requestModel.Unit },
                   { "sendCardMethod", requestModel.SendCardMethod }

                };
        }
    }
}
