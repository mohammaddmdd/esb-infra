using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace Mediator.In.BillCharge.InquiryTransactionFromDb.Models
{
    public class ResultDataModel
    {
        public string Guid { get; set; }
        public string BillId { get; set; }
        public string PaymentId { get; set; }
        public string OrganizationType { get; set; }
        public string Period { get; set; }
        public string CompanyCode { get; set; }
        public TransactionKind? TransactionKind { get; set; }
        public int? IsSuccess { get; set; }
        public int? State { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }

        public static ResultDataModel Create(OracleResponse responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                BillId = responseModel.BILLID,
                CompanyCode = responseModel.COMPANYCODE,
                Guid = responseModel.GUID,
                IsSuccess = responseModel.ISSUCCESS,
                State = responseModel.STATE,
                OrganizationType = responseModel.ORGANIZATIONTYPE,
                PaymentId = responseModel.PAYMENTID,
                Period = responseModel.PERIOD,
                ReferenceNo = responseModel.REFERENCENO,
                TraceNo = responseModel.TRACENO,
                TransactionKind = responseModel.TRANSACTIONTYPE
            };
        }
    }
}