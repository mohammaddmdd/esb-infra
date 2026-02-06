using Mediator.In.Core.AddIncapabilityPerson.Models;
using Microsoft.IdentityModel.Tokens;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.AddIncapabilityPerson.Common
{
    public static class Helpers
    {
        public static string ConvertToJson(this object value)
        {
            return value.ToJson().Replace("\"", "\'");
        }
        
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            List<ErrorItem> errorItems  = new List<ErrorItem>();
            if(string.IsNullOrEmpty(inputRequestModel.CustomerNumber) 
                && (
                    string.IsNullOrEmpty(inputRequestModel.BirthDate) 
                    || string.IsNullOrEmpty(inputRequestModel.FirstName)
                    || string.IsNullOrEmpty(inputRequestModel.LastName)
                    || string.IsNullOrEmpty(inputRequestModel.FatherName)
                    || string.IsNullOrEmpty(inputRequestModel.BirthCertificateNumber)
                    || string.IsNullOrEmpty(inputRequestModel.NationalCode)
                    || inputRequestModel.IsForeign is null))
            {
                errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "CustomerNumber" });
            }
            if (string.IsNullOrEmpty(inputRequestModel.CustomerNumber))
            {
                if (string.IsNullOrEmpty(inputRequestModel.BirthDate))
                    errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "BirthDate" });
                
                if (string.IsNullOrEmpty(inputRequestModel.FirstName))
                    errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "FirstName" });
                
                if (string.IsNullOrEmpty(inputRequestModel.LastName))
                    errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "LastName" });
               
                if (string.IsNullOrEmpty(inputRequestModel.FatherName))
                    errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "FatherName" });
                
                if (string.IsNullOrEmpty(inputRequestModel.BirthCertificateNumber))
                    errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "BirthCertificateNumber" });
                
                if (string.IsNullOrEmpty(inputRequestModel.NationalCode))
                    errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "NationalCode" });
                
                if (inputRequestModel.IsForeign is null)
                    errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "IsForeign" });
            }
            if (errorItems.Any())
                throw new MediatorException("Invalid input", 1038, errorItems);
        }
    }
}
