using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Cor.GetDepositInfo.End.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, PodResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModel)
            }.ToJson();
        }
    }
    public class Result
    {
        public string AccountNum { get; set; }
        public string Iban { get; set; }
        public string CreateBranchCode { get; set; }
        public List<Customer> CustomerList { get; set; }
        public static Result Set(PodResponseModel responseModel)
        {
            return responseModel == null ? null : new Result
            {
                AccountNum = responseModel.ResultData?.PodAccount?.DepositNumber,
                Iban = responseModel.ResultData?.PodAccount?.Sheba,
                CreateBranchCode = responseModel.ResultData?.PodAccount?.BranchCode,
                CustomerList = new List<Customer>
                { new Customer
                 {
                    CellphoneNumber = responseModel.ResultData?.PodAccount?.CellphoneNumber,
                    NationalCode = responseModel.ResultData?.PodAccount?.NationalCode,
                    FirstName = responseModel.ResultData?.PodAccount?.FirstName,
                    LastName = responseModel.ResultData?.PodAccount?.LastName,
                    UserId = responseModel.ResultData?.PodAccount?.UserId,
                    CardNumber = responseModel.ResultData?.PodAccount?.CardNumber,
                    CustomerId = responseModel.ResultData?.PodAccount?.PasargadCustomerNumber,
                    DepositAccountNumber = responseModel.ResultData?.PodAccount?.DepositAccountNumber,
                    DepositAccountNumberName = responseModel.ResultData?.PodAccount?.DepositAccountNumberName,
                    Withdrawable = responseModel.ResultData?.PodAccount?.Withdrawable,
                    Depositable = responseModel.ResultData?.PodAccount?.Depositable,
                    AccountStatus= new AccountStatus()
                    {
                      Code = null,
                      Name = responseModel.ResultData?.PodAccount?.AccountState,
                      Description = null
                    }
                 }
               }
            };
        }
    }
    public class Customer
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserId { get; set; }
        public string CardNumber { get; set; }
        public string NationalCode { get; set; }
        public string CellphoneNumber { get; set; }
        public string CustomerId { get; set; }
        public string DepositAccountNumber { get; set; }
        public string DepositAccountNumberName { get; set; }
        public string Withdrawable { get; set; }
        public string Depositable { get; set; }
        public AccountStatus AccountStatus { get; set; }
    }
    public class AccountStatus
    {
        public int? Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}

