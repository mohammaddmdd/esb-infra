using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models;
using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models.ResultDataModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.InquiryPodDeposit.Builders.ResultModelBuilder
{
    internal class ResultDataModelBuilder
    {
        public ResultData CreateSuccessfulResult(Response response)
        {
            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = new ResultInquiryPodDeposit()
                {
                    AccountState = response.Result.AccountState,
                    FirstName = response.Result.FirstName,
                    LastName = response.Result.LastName,
                    UserId = response.Result.UserId,
                    Iban = response.Result.Sheba,
                    DepositNumber = response.Result.DepositNumber,
                    CardNumber = response.Result.CardNumber,
                    CellphoneNumber = response.Result.CellphoneNumber,
                    PersonCode = response.Result.NationalCode,
                    PasargadCustomerNumber = response.Result.PasargadCustomerNumber,
                    CurrencyCode = response.Result.CurrencyCode,
                    DepositType = response.Result.DepositType,
                    Amount = response.Result.Amount,
                    WithdrawableAmount = response.Result.WithdrawableAmount,
                    Owners= response.Result.Owners?.Select(ResultOwners.Create).ToList()
                },
            };
        }

        public ResultData CreateUnSuccessfulResult(Response response)
        {
            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result =null,
            };
        }
    }
}
