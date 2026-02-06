using System.Collections.Generic;
using Mediator.Ex.Chakad.ChequeIssue.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssue.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        #region PrivateFields

        private readonly string _errorValidationCode = "SYS101";
        private readonly Dictionary<string, string> _errorValidationMessage = new Dictionary<string, string>{
                                                        { "accountOwners[0].idType" , "must not be empty" },
                                                        { "accountOwners[0].shahabId", "shahab id is not valid" }
                                                  };
        private readonly string _errorCode = "ICH104";
        private readonly string _errorMessage = "Owner customer has bounced cheque";

        #endregion

        public string BuildChakadSuccessResponse()
        {
            return string.Empty;
        }

        public FailedResponse BuildChakadFailedResponse()
        {
            return new FailedResponse()
            {
                ErrorCode = _errorCode,
                ErrorMessage = _errorMessage
            };
        }

        public FailedValidationResponse BuildChakadFailedValidationResponse()
        {
            return new FailedValidationResponse()
            {
                ErrorCode = _errorValidationCode,
                ErrorMessage = _errorValidationMessage
            };
        }
    }
}
