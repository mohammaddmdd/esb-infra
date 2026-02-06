using System;
using System.Collections.Generic;
using System.Text;
using Mediator.Pichak.AcceptCheque.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders.ResponseModels
{
    public class ResponseModelBuilder
    {
        private readonly string _errorValidationCode = "SYS101";

        private readonly Dictionary<string, string> _errorValidationMessage = new Dictionary<string, string>{
                                                        { "sayadId" , "must not be empty" },
                                                        { "idType", "idType is not valid" },
                                                        { "idCode", "must not be empty" },
                                                  };

        private readonly string _errorCode = "AC100";
        private readonly string _errorMessage = "Cheque does not exist in cartable of customer";

        public FailedResponse BuildFailedResponse()
        {
            return new FailedResponse
            {
                errorCode = _errorCode,
                errorMessage = _errorMessage
            };
        }

        public PichackFailedValidationResponse BuildFailedValidationResponse()
        {
            return new PichackFailedValidationResponse
            {
                errorCode = _errorValidationCode,
                errorMessage = _errorValidationMessage
            };
        }
    }
}
