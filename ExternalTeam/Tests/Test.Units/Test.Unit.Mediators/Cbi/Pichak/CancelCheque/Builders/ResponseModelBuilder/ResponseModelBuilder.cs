using System.Collections.Generic;
using Mediator.Pichak.CancelCheque.Models;
using Test.Unit.Mediators.Cbi.Pichak.CancelCheque.Helpers;

namespace Test.Unit.Mediators.Cbi.Pichak.CancelCheque.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public static string BuildSuccessResponse()
        {
            return string.Empty;
        }

        public static FailedResponse BuildFailedResponse()
        {
            return new FailedResponse()
            {
                errorCode = "CC100",
                errorMessage = "There is no check with this sayadID in the system"
            };
        }

        public static FailedValidationResponse BuildFailedValidationResponse()
        {
            return new FailedValidationResponse()
            {
                errorCode = "SYS101",
                errorMessage = new Dictionary<string, string>{
                                                        { HelperBox.GetPropertyFullPath<InputRequest>(x=>x.SayadId), "must not be empty" },
                                                        { HelperBox.GetPropertyFullPath<InputRequest>(x=>x.CancelDate), "must not be empty" },
                                                        { HelperBox.GetPropertyFullPath<InputRequest>(x=>x.Canceller.ShahabId) , "must not be empty" },
                                                        { HelperBox.GetPropertyFullPath<InputRequest>(x=>x.Canceller.IdCode) , "must not be empty" },
                                                        { HelperBox.GetPropertyFullPath<InputRequest>(x=>x.Canceller.IdType) , "must not be empty" },
                                                        { HelperBox.GetPropertyFullPath<InputRequest>(x=>x.CancellerAgent.ShahabId) , "must not be empty" },
                                                        { HelperBox.GetPropertyFullPath<InputRequest>(x=>x.CancellerAgent.IdCode) , "must not be empty" },
                                                        { HelperBox.GetPropertyFullPath<InputRequest>(x=>x.CancellerAgent.IdType) , "must not be empty" },
                                                  }
            };
        }
    }
}
