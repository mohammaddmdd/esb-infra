using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Siagh.CalculateResult.Models.AccountInquiry
{
    public class PodAccountInquiryResponse
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public ResponseData ResultData { get; set; }
    }

    public class ResponseData
    {
        public string Ott { get; set; }

        public int? Count { get; set; }

        public string ReferenceNumber { get; set; }

        public Detail Result { get; set; }
    }

    public class Detail
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public long? UserId { get; set; }

        public string Iban { get; set; }

        public string DepositNumber { get; set; }

        public string CardNumber { get; set; }

        public string CellphoneNumber { get; set; }

        public string PersonCode { get; set; }

        public string PasargadCustomerNumber { get; set; }

        public string AccountState { get; set; }

        public string CurrencyCode { get; set; }

        public int? DepositType { get; set; }

        public decimal? Amount { get; set; }

        public decimal? WithdrawableAmount { get; set; }

        public List<Owner> Owners { get; set; }
    }

    public class Owner
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public int? PersonType { get; set; }

        public string PersonCode { get; set; }

        public long? UserId { get; set; }

        public long? OwnerPercent { get; set; }

        public string State { get; set; }
    }
}
