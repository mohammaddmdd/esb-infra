using System.Collections.Generic;
using Mediator.Pichak.ChequeRevoke;
using Test.Unit.Mediators.Cbi.Pichak.ChequeRevoke.Helpers;

namespace Test.Unit.Mediators.Cbi.Pichak.ChequeRevoke.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public static string BuildSuccessResponse()
        {
            return string.Empty;
        }

        public static PichackFailedResponseModel BuildFailedResponse()
        {
            return new PichackFailedResponseModel()
            {
                ErrorCode = "CC100",
                ErrorMessage = "There is no check with this sayadID in the system"
            };
        }

        public static PichackFailedValidationResponseModel BuildFailedValidationResponse()
        {
            return new PichackFailedValidationResponseModel()
            {
                ErrorCode = "SYS101",
                ErrorMessage = new Dictionary<string, string>{
                                                        { HelperBox.GetPropertyFullPath<RequestModel>(x=>x.SayadId), "must not be empty" },
                                                        { HelperBox.GetPropertyFullPath<RequestModel>(x=>x.RevokeDate), "must not be empty" },
                                                        { HelperBox.GetPropertyFullPath<RequestModel>(x=>x.Revoker.ShahabId) , "must not be empty" },
                                                        { HelperBox.GetPropertyFullPath<RequestModel>(x=>x.Revoker.IdCode) , "must not be empty" },
                                                        { HelperBox.GetPropertyFullPath<RequestModel>(x=>x.Revoker.IdType) , "must not be empty" },
                                                  }
            };
        }
    }
}
