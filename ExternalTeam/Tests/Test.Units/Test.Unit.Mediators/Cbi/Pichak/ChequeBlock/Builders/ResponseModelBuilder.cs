using System.Collections.Generic;
using Mediator.Pichak.ChequeBlock;

namespace Test.Unit.Mediators.Cbi.Pichak.ChequeBlock.Builders
{
    public class ResponseModelBuilder
    {
        #region PrivateFields

        private readonly string _errorValidationCode = "SYS101";
        private readonly Dictionary<string, string> _errorValidationMessage = new Dictionary<string, string>{
                                                        { "blocker[0].idType" , "must not be empty" },
                                                        { "blocker[0].shahabId", "shahab id is not valid" }
                                                  };
        private readonly string _errorCode = "ICH104";
        private readonly string _errorMessage = "Owner customer has bounced cheque";

        #endregion

        public string BuildPichackSuccessResponse()
        {
            return string.Empty;
        }

        public PichackFailedResponseModel BuildPichackFailedResponse()
        {
            return new PichackFailedResponseModel()
            {
                ErrorCode = _errorCode,
                ErrorMessage = _errorMessage
            };
        }

        public PichackFailedValidationResponseModel BuildPichackFailedValidationResponse()
        {
            return new PichackFailedValidationResponseModel()
            {
                ErrorCode = _errorValidationCode,
                ErrorMessage = _errorValidationMessage
            };
        }
    }
}
