using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Cor.GetDepositInfo.End.Models
{
    public class PodResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultData ResultData { get; set; }
    }
    public class ResultData
    {
        public PodAccount PodAccount { get; set; }
    }
    public class PodAccount
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserId { get; set; }
        public string Sheba { get; set; }
        public string DepositNumber { get; set; }
        public string CardNumber { get; set; }
        public string NationalCode { get; set; }
        public string CellphoneNumber { get; set; }
        public string PasargadCustomerNumber { get; set; }
        public string AccountState { get; set; }
        public string DepositAccountNumber { get; set; }
        public string DepositAccountNumberName { get; set; }
        public string Withdrawable { get; set; }
        public string Depositable { get; set; }
        public string BranchCode { get; set; }
       
    }
}
