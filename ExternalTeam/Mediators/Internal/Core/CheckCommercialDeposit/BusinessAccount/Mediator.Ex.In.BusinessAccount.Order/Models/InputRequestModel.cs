using System;
using System.Linq;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.In.BusinessAccount.Order.Models
{
    public class InputRequest
    {
        public string ShebaID { get; set; }
        public string BusinessStatus { get; set; }

        internal static InputRequest Set(string[] uriSegments)
        {
            if (uriSegments == null || !uriSegments.Any())
                return null;
            return new InputRequest()
            {
                ShebaID = uriSegments[3].Trim('/'),
                BusinessStatus = uriSegments[4].Trim('/')
            };
        }

        internal void Validate()
        {
            var errorList = new List<ErrorItem>();
            if (string.IsNullOrWhiteSpace(ShebaID))
                errorList.Add(new ErrorItem() { Code = 30, ParamName = "ShebaID", ParamPath = "ShebaID" });

            else if (ShebaID.Length != 26)
                errorList.Add(new ErrorItem() { Code = 11, ParamName = "ShebaID", ParamPath = "ShebaID" });

            if (string.IsNullOrWhiteSpace(BusinessStatus))
                errorList.Add(new ErrorItem() { Code = 30, ParamName = "BusinessStatus", ParamPath = "BusinessStatus" });

            else if (BusinessStatus != "0" && BusinessStatus != "1")
                errorList.Add(new ErrorItem() { Code = 11, ParamName = "BusinessStatus", ParamPath = "BusinessStatus" });

            if (errorList.Any())
                throw new MediatorException("InvalidInputRequest", 300, errorList);
        }
    }
}
