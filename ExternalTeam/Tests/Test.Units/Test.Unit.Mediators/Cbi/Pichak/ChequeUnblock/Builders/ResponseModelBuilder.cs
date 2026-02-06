using System.Collections.Generic;
using Mediator.Pichak.ChequeUnblock;

namespace Test.Unit.Mediators.Cbi.Pichak.ChequeUnblock.Builders
{
    public class ResponseModelBuilder
    {
        #region PrivateFields

        private readonly string _errorValidationCode = "SYS101";
        private readonly Dictionary<string, string> _errorValidationMessage = new Dictionary<string, string>{
                                                        { "unblocker[0].idType" , "must not be empty" },
                                                        { "unblocker[0].shahabId", "shahab id is not valid" }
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
                errorCode = _errorCode,
                errorMessage = _errorMessage
            };
        }

        public PichackFailedValidationResponseModel BuildPichackFailedValidationResponse()
        {
            return new PichackFailedValidationResponseModel()
            {
                errorCode = _errorValidationCode,
                errorMessage = _errorValidationMessage
            };
        }
    }
}
