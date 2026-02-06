using Mediator.Pichak.IssuerInquiry;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        private readonly string _errorValidationCode = "SYS101";
        private readonly Dictionary<string, string> _errorValidationMessage = new Dictionary<string, string>{
                                                        { "sayadId" , "must not be empty" },
                                                        { "idType", "idType is not valid" },
                                                        { "idCode", "must not be empty" },
                                                        { "shahabId", "shahabId is not valid" }
                                                  };

        private readonly string _errorCode = "ICH104";
        private readonly string _errorMessage = "Owner customer has bounced cheque";

        public FailedResponseTest BuildPichackFailedResponse()
        {
            return new FailedResponseTest
            {
                errorCode = _errorCode,
                errorMessage = _errorMessage
            };
        }

        public FailedValidationResponseTest BuildPichackFailedValidationResponse()
        {
            return new FailedValidationResponseTest
            {
                errorCode = _errorValidationCode,
                errorMessage = _errorValidationMessage
            };
        }
    }
}

