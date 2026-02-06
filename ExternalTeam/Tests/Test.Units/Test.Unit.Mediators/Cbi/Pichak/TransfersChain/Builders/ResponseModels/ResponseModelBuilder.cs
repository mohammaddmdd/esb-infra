using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Pichak.TransfersChain.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.TransfersChain.Builders.ResponseModels
{
    public class ResponseModelBuilder: BaseResponseModelBuilder
    {
        private readonly string _errorValidationCode = "SYS101";

        private readonly Dictionary<string, string> _errorValidationMessage = new Dictionary<string, string>{
                                                        { "sayadId" , "must not be empty" },
                                                        { "idType", "idType is not valid" },
                                                        { "idCode", "must not be empty" },
                                                        { "chequeType", "ChequeType is not valid" }
                                                  };

        private readonly string _errorCode = "ICH104";
        private readonly string _errorMessage = "Owner customer has bounced cheque";

        public FailedResponse BuildPichackFailedResponse()
        {
            return new FailedResponse
            {
                ErrorCode = _errorCode,
                ErrorMessage = _errorMessage
            };
        }

        public FailedValidationResponse BuildPichackFailedValidationResponse()
        {
            return new FailedValidationResponse
            {
                ErrorCode = _errorValidationCode,
                ErrorMessage = _errorValidationMessage
            };
        }
    }
}
