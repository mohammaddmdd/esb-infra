using System.Collections.Generic;
using Mediator.Pichak.BranchStatus;
using Test.Unit.Mediators.Cbi.Pichak.BranchStatus.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Pichak.BranchStatus.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        #region PrivateFields       

        private readonly string _errorValidationCode = "SYS101";
        private readonly Dictionary<string, string> _errorValidationMessage = new Dictionary<string, string>{
                                                        { "sayadId" , "must not be empty" },
                                                        { "fromIban" , "must not be empty" },
                                                        { "branchUserId1" , "must not be empty" },
                                                        { "branchUserId2" , "must not be empty" },
                                                        { "newStatus" , "must not be empty" },
                                                        { "description" , "must not be empty" },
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
