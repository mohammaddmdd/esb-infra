using System.Collections.Generic;
using Mediator.Pichak.TransferCheque.Models;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models.ResponseModels;

namespace Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Builders.ResponseModels
{
    public class ResponseModelBuilder: BaseResponseModelBuilder
    {
        private readonly string _errorValidationCode = "SYS101";
        private readonly Dictionary<string, string> _errorValidationMessage = new Dictionary<string, string>{
                                                        { "Holder" , "must not be empty" },
                                                        { "Holder.ShahabId", "ShahabId is not valid" },
                                                        { "Holder.IdCode", "must not be empty" },
                                                        { "Holder.IdType", "idType is not valid" },

                                                        { "Receivers.Name" , "must not be empty" },
                                                        { "Receivers.ShahabId", "ShahabId is not valid" },
                                                        { "Receivers.IdCode", "must not be empty" },
                                                        { "Receivers.IdType", "idType is not valid" },

                                                        { "Signers" , "must not be empty" },
                                                        { "Signers.LegalStamp", "LegalStamp is not valid" },
                                                        { "Signers.Signer", "Signer is not valid" },
                                                        { "Signers.Signer.Name" , "must not be empty" },
                                                        { "Signers.Signer.ShahabId", "ShahabId is not valid" },
                                                        { "Signers.Signer.IdCode", "must not be empty" },
                                                        { "Signers.Signer.IdType", "idType is not valid" },

                                                        { "SayadId", "SayadId is not valid" },
                                                        { "AcceptTransfer", "AcceptTransfer is not valid" },
                                                        { "Description", "Description is not valid" },
                                                        { "ToIban", "ToIban is not valid" },
                                                        { "Reason", "Reason is not valid" },                                                        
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
