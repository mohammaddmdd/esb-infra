using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;

namespace Mediator.In.Cms.CardIssuanceInquiry.Models
{
    public class ResultDataModel
    {
        public string PAN_PART1 { get; set; }
        public string PAN_PART2 { get; set; }
        public string PAN_PART3 { get; set; }
        public string PAN_PART4 { get; set; }
        public string CVV2 { get; set; }
        public string Track1 { get; set; }
        public string Track2 { get; set; }
        public string Track3 { get; set; }
        public string IssueDate { get; set; }
        public string ExpireDate { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string Track1AdditionalField { get; set; }
        public string Track3AdditionalField { get; set; }
        public string CardNumber { get; set; }
        public string CRN { get; set; }
        public string CRMNO { get; set; }
        public string CIFNO { get; set; }
        public string EnglishName { get; set; }
        public string PersianName { get; set; }
        public string NationalID { get; set; }
        public string Address { get; set; }
        public string CardGroupName { get; set; }
        public string MaknaCode { get; set; }
        public string BonCardText { get; set; }
        public int AccountType { get; set; }
        public int CardState { get; set; }
        public string DocNumber { get; set; }
        public bool PinBlockChanged { get; set; }
        public bool PinBlock2Changed { get; set; }
        public string MainAccountNumber { get; set; }
        public int ExtensionType { get; set; }
        public string OrganizationName { get; set; }
        public static ResultDataModel Set(CardIssuanceInquiryResponseVO responseModel)
        {
            return responseModel == null ? null : new ResultDataModel
            {
                PAN_PART1 = responseModel.PAN__PART1,
                PAN_PART2 = responseModel.PAN__PART2,
                PAN_PART3 = responseModel.PAN__PART3,
                PAN_PART4 = responseModel.PAN__PART4,
                CVV2 = responseModel.CVV2,
                Track1 = responseModel.Track1,
                Track2 = responseModel.Track2,
                Track3 = responseModel.Track3,
                IssueDate = responseModel.IssueDate,                
                ExpireDate = responseModel.ExpireDate,
                BranchCode = responseModel.BranchCode,
                BranchName = responseModel.BranchName,
                Track1AdditionalField = responseModel.Track1AdditionalField,
                Track3AdditionalField = responseModel.Track3AdditionalField,
                CardNumber = responseModel.PAN,
                CRN = responseModel.CRN,
                CRMNO = responseModel.CRMNO,
                CIFNO = responseModel.CifNO,
                EnglishName = responseModel.EnglishName,
                PersianName = responseModel.PersianName,
                NationalID = responseModel.NationalId,
                Address = responseModel.Address,
                CardGroupName = responseModel.CardGroupName,
                MaknaCode = responseModel.MaknaCode,
                BonCardText = responseModel.BonCardText,
                AccountType = responseModel.AccountType,
                CardState = responseModel.CardState,
                DocNumber = responseModel.DocNumbers?.String,
                PinBlockChanged = responseModel.PinBlockChanged,
                PinBlock2Changed = responseModel.PinBlock2Changed,
                MainAccountNumber = responseModel.MainAccountNumber,
                ExtensionType = responseModel.ExtensionType,
                OrganizationName = responseModel.OrganizationName,
            };
        }
    }
}


