using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Mediator.Pichak.OwnerChequeStatus.Models.ResponseModels;

namespace Test.Unit.Mediators.Cbi.Pichak.OwnerChequeStatus.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        private readonly string _errorValidationCode = "SYS101";

        private readonly Dictionary<string, string> _errorValidationMessage = new Dictionary<string, string>{
                                                        { "sayadId" , "must not be empty" },
                                                        { "idType", "idType is not valid" },
                                                        { "idCode", "must not be empty" },
                                                  };

        private readonly string _errorCode = "ICH104";
        private readonly string _errorMessage = "Owner customer has bounced cheque";

        public FailedResponse BuildFailedResponse()
        {
            return new FailedResponse
            {
                ErrorCode = _errorCode,
                ErrorMessage = _errorMessage
            };
        }

        public FailedValidationResponse BuildFailedValidationResponse()
        {
            return new FailedValidationResponse
            {
                ErrorCode = _errorValidationCode,
                ErrorMessage = _errorValidationMessage
            };
        }
    }
}
