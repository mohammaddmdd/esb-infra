using System;
using System.Linq;
using System.Collections.Generic;
using Mediator.Ex.BusinessAccount.Proxy.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.BusinessAccount.Proxy.Models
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
                ShebaID = uriSegments[2].Trim('/'),
                BusinessStatus = uriSegments[3].Trim('/')
            };
        }

        internal void Validate()
        {
            var errorList = new List<ErrorItem>();
            if (string.IsNullOrWhiteSpace(ShebaID))
                errorList.Add(new ErrorItem() { Code = (int)RsCodeType.NoValueHasBeenSent, ParamName = "ShebaID", ParamPath = "ShebaID" });

            else if (ShebaID.Length != 26)
                errorList.Add(new ErrorItem() { Code = (int)RsCodeType.InvalidFormat, ParamName = "ShebaID", ParamPath = "ShebaID" });

            if (string.IsNullOrWhiteSpace(BusinessStatus))
                errorList.Add(new ErrorItem() { Code = (int)RsCodeType.NoValueHasBeenSent, ParamName = "BusinessStatus", ParamPath = "BusinessStatus" });

            else if (BusinessStatus != "0" && BusinessStatus != "1")
                errorList.Add(new ErrorItem() { Code = (int)RsCodeType.InvalidFormat, ParamName = "BusinessStatus", ParamPath = "BusinessStatus" });

            if (errorList.Any())
                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.UnknownError, errorList);
        }
    }
}
