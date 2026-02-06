using Mediator.Dgt.PodDgt.GetShebaInfo.Models;
using Mediator.Dgt.PodDgt.GetShebaInfo.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;
using Test.Unit.Mediators.Pod.PodDgt.GetShebaInfo.Builders.ResultModelBuilders;

namespace Test.Unit.Mediators.Pod.PodDgt.GetShebaInfo.Builders.ResponseModelBuilder
{
    public class ResultModelBuilder
    {
        
        public ResultData CreateSuccess(Response response,List<string> successfullErrorCodes)
        {
            return new ResultData
            {
                Count = response.Count,
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                Result = new ResultShebaInfo()
                {
                    RequestedIban = response.Result.RequestedIban,
                    ReferenceNumber = response.Result.ReferenceNumber,
                    AccountNumber = response.Result.AccountNumber,
                    AccountStatus = HelperShebaDetailMapper.MapStatus(response, successfullErrorCodes),
                    AccountStatusCode = response.Result.AccountStatusCode,
                    PaymentCode = response.Result.PaymentCode,
                    PaymentCodeValid = response.Result.PaymentCodeValid,
                    AccountComment = response.Result.AccountComment,
                    AccountName = response.Result.AccountName,
                    AccountOwners = response.Result.AccountOwners.Select(e => new ResultAccountOwner() { FirstName = e.FirstName, LastName = e.LastName }).ToList() 

                }
            };
        }

        public ResultData CreateFailed(string traceId)
        {
            return new ResultData
            {

            };
        }
    }
}
