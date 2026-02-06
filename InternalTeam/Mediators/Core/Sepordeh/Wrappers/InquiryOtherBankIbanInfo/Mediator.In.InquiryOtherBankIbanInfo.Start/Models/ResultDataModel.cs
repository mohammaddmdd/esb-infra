using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.InquiryOtherBankIbanInfo.Start.Models
{
    public class ResultDataModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public string referenceNumber { get; set; }
        public string accountNumber { get; set; }
        public string accountStatus { get; set; }
        public string accountComment { get; set; }
        public int? paymentCode { get; set; }
        public int? paymentCodeValid { get; set; }
        public string iban { get; set; }
        public List<IbanAccountOwnerListItem> ibanAccountOwnerList { get; set; }
        public static string CreateResponseFromAcquirerInquiryIban(AcquirerInquiryIbanResponseModel response)
        {
            if (response.IsSuccess)
                return new ResultDataModel
                {
                    RsCode = response.RsCode,
                    Message = response.Message,
                    IsSuccess = response.IsSuccess,
                    referenceNumber = response.ResultData?.ReferenceNumber,
                    accountNumber = response.ResultData?.AccountNumber,
                    accountStatus = response.ResultData?.AccountStatus,
                    accountComment = response.ResultData?.AccountComment,
                    paymentCode = response.ResultData?.PaymentCode.ToSafeInt(),
                    paymentCodeValid = response.ResultData?.PaymentCodeValid.ToSafeInt(),
                    iban = response.ResultData?.RequestedIban,
                    ibanAccountOwnerList = response.ResultData?.AccountOwners?.Select(x => new IbanAccountOwnerListItem { firstName = x.FirstName, lastName = x.LastName }).ToList()
                }.ToSafeJson();
            else
                return new
                {
                    RsCode = response.RsCode,
                    Message = response.Message,
                    IsSuccess = response.IsSuccess, 
                    ResultData = response.ResultData,

                }.ToSafeJson();
        }

        public static string CreateResponseFromDepositIbanInquiryReceive(DepositIbanInquiryReceiveResponseModel response)
        {
            if (response.IsSuccess)
                return new ResultDataModel
                {
                    RsCode = response.RsCode,
                    Message = response.Message,
                    IsSuccess = response.IsSuccess,
                    referenceNumber = response.ResultData?.ReferenceNumber,
                    accountNumber = response.ResultData?.DepositNumber,
                    accountStatus = response.ResultData?.AccountStatus,
                    accountComment = response.ResultData?.AccountComment,
                    paymentCode = response.ResultData?.PaymentCode.ToSafeInt(),
                    paymentCodeValid = response.ResultData?.PaymentCodeValid == true ? 1 : 0,
                    iban = response.ResultData?.Iban,
                    ibanAccountOwnerList = response.ResultData?.SharedCustomers?.Select(x => new IbanAccountOwnerListItem
                    {
                        firstName = x.FirstName,
                        lastName = (string.IsNullOrEmpty(x.FirstName) && string.IsNullOrEmpty(x.LastName)) ? x.Title : x.LastName
                    }).ToList()

                }.ToSafeJson();
            else return new
            {
                RsCode = response.RsCode,
                Message = response.Message,
                IsSuccess = response.IsSuccess
            }.ToSafeJson();
        }


    }

    public class IbanAccountOwnerListItem
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
    }



}
