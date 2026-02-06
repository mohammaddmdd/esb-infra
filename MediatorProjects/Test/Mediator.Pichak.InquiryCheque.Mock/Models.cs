using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.InquiryCheque.Mock
{
    public class ChequeOwners
    {
        public string Name { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
    }
    public class CustomerModel
    {
        public string RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultData ResultData { get; set; }
    }
    public class ResultData
    {
        public string CustomerType { get; set; }
        public string NationalCode { get; set; }
        public string Shahab { get; set; }
    }

    public class InquiryChequeRequestModel
    {
        //todo:remove
        //public string TransactionId { get; set; }

        public string CustomerNumber { get; set; }

        public string SayadId { get; set; }

        public string BankCode { get; set; }
    }


    public class PichackResponseModel
    {
        public string sayadId { get; set; }
        public string serialNo { get; set; }
        public string seriesNo { get; set; }
        public string fromIban { get; set; }
        public string amount { get; set; }
        public string dueDate { get; set; }
        public string description { get; set; }
        public string bankCode { get; set; }
        public string branchCode { get; set; }
        public string currency { get; set; }
        public string chequeType { get; set; }
        public string chequeMedia { get; set; }
        public string chequeStatus { get; set; }
        public string guaranteeStatus { get; set; }
        public string blockStatus { get; set; }
        public string locked { get; set; }
        public List<ChequeOwners> holders { get; set; }
    }

    public class PichackFailedResponseModel
    {
        public string errorMessage { get; set; }
        public string errorCode { get; set; }
    }

    public class PichakRequestModel
    {
        public string shahabId { get; set; }
        public string sayadId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }

        public static PichakRequestModel Set(RequestModel reqModel, CustomerModel customerModel)
        {
            if (reqModel == null || customerModel == null || !customerModel.IsSuccess)
                return null;

            return new PichakRequestModel
            {
                shahabId = customerModel.ResultData.Shahab,
                sayadId = reqModel.SayadId,
                idCode = customerModel.ResultData.NationalCode,
                idType = GetCustomerTypeCode(customerModel.ResultData.CustomerType)
            };
        }

        private static int GetCustomerTypeCode(string customerType)
        {
            switch (customerType.ToLower())
            {
                case "realcustomer":
                    return 1;
                case "legalcustomer":
                    return 2;
                case "foreignrealcustomer":
                    return 3;
                case "foreignlegalcustomer":
                    return 4;
                default:
                    return 0;
            }
        }
    }
    public class RequestModel
    {
        public string CustomerNumber { get; set; }
        public string SayadId { get; set; }
        public string BankCode { get; set; }
    }
    public class Result
    {
        public string SerialNo { get; set; }
        public string SeriesNo { get; set; }
        public string FromIban { get; set; }
        public long Amount { get; set; }
        public string DueDate { get; set; }
        public string Description { get; set; }
        public string BankCode { get; set; }
        public string BranchCode { get; set; }
        public string Currency { get; set; }
        public string ChequeType { get; set; }
        public string ChequeMedia { get; set; }
        public string ChequeStatus { get; set; }
        public string GuaranteeStatus { get; set; }
        public string BlockStatus { get; set; }
        public string Locked { get; set; }
        public List<ChequeOwners> Holders { get; set; }
        public string RequestTraceId { get; set; }
    }

}
