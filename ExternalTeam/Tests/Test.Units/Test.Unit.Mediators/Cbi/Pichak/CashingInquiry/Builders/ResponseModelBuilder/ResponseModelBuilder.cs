using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Pichak.CashingInquiry.Helpers;
using Mediator.Pichak.CashingInquiry;

namespace Test.Unit.Mediators.Cbi.Pichak.CashingInquiry.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public static PichakResponse BuildSuccessResponse()
        {
            return new PichakResponse
            {
                ConflictList = null,
                ResultCashing = true
            };
        }

        public static PichakResponse BuildFailedHasConfilictResponse()
        {
            List<Conflict> conflicts = new List<Conflict>
            {
                new Conflict
                {
                    ErrorCode ="CC100",
                },
                 new Conflict
                {
                    ErrorCode ="CC102",
                },
                  new Conflict
                {
                    ErrorCode ="CC103",
                },
                   new Conflict
                {
                    ErrorCode ="CC106",
                },
                    new Conflict
                {
                    ErrorCode ="CC104",
                },
                     new Conflict
                {
                    ErrorCode ="CC107",
                }
            };
            return new PichakResponse
            {
                ConflictList = conflicts,
                ResultCashing = false
            };
        }

        public static PichakFailedResponseModel BuildFailedResponse()
        {
            return new PichakFailedResponseModel()
            {
                ErrorCode = "ICH104",
                ErrorMessage = "Owner customer has bounced cheque"
            };
        }

        public static PichakFailedValidationResponseModel BuildFailedValidationResponse()
        {
            return new PichakFailedValidationResponseModel()
            {
                ErrorCode = "SYS101",
                ErrorMessage = new Dictionary<string, string>{
                                                        { PropertyPathHelper.GetPropertyFullPath<RequestModel>(x=>x.SayadId), "must not be empty" },
                                                        { PropertyPathHelper.GetPropertyFullPath<RequestModel>(x=>x.SerialNo), "must not be empty" },
                                                        { PropertyPathHelper.GetPropertyFullPath<RequestModel>(x=>x.FromIban) , "must not be empty" },
                                                        { PropertyPathHelper.GetPropertyFullPath<RequestModel>(x=>x.CashingAmount) , "must not be empty" },
                                                        { PropertyPathHelper.GetPropertyFullPath<RequestModel>(x=>x.CashingDueDate) , "must not be empty" },
                                                        { PropertyPathHelper.GetPropertyFullPath<RequestModel>(x=>x.ChequeType), "must not be empty" },
                                                        { PropertyPathHelper.GetPropertyFullPath<RequestModel>(x=>x.ChequeMedia) , "must not be empty" },
                                                        { PropertyPathHelper.GetPropertyFullPath<RequestModel>(x=>x.RequestDate) , "must not be empty" },
                                                        { PropertyPathHelper.GetPropertyFullPath<RequestModel>(x=>x.CashierBankCode) , "must not be empty" },
                                                        { PropertyPathHelper.GetPropertyFullPath<RequestModel>(x=>x.CashierBranchCode), "must not be empty" },
                                                        { PropertyPathHelper.GetPropertyFullPath<RequestModel>(x=>x.Holders) , "must not be empty" },
                                                  }
            };
        }
    }
}
