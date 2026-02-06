using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Cms.IssueNewCard.Models
{
    public class ResultDataModel
    {
        public string Pan { get; set; }
        public string Pan__Part1 { get; set; }
        public string Pan__Part2 { get; set; }
        public string Pan__Part3 { get; set; }
        public string Pan__Part4 { get; set; }
        public string Cvv2 { get; set; }
        public string Track1 { get; set; }
        public string Track2 { get; set; }
        public string Track3 { get; set; }
        public string PersianName { get; set; }
        public string EnglishName { get; set; }
        public string IssueDate { get; set; }
        public string ExpireDate { get; set; }
        public string CifNO { get; set; }
        public string NationalId { get; set; }
        public string Crn { get; set; }
        public string Crmno { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string Pin1_Part2 { get; set; }
        public string Pin2_Part2 { get; set; }
        public string AccountType { get; set; }
        public string Track1AdditionalField { get; set; }
        public string Track3AdditionalField { get; set; }
        public string CardHolderAddress { get; set; }
        public string CardGroupName { get; set; }
        public string EnforcingBranchId { get; set; }
        public string MaknaCode { get; set; }
        public List<DocNumber> DocNumbers { get; set; }
        public static ResultDataModel Set(EmbossFileResponseVO response)
        {
            return response == null ? null : new ResultDataModel()
            {
                Pan = response.Pan,
                Pan__Part1 = response.Pan__Part1,
                Pan__Part2 = response.Pan__Part2,
                Pan__Part3 = response.Pan__Part3,
                Pan__Part4 = response.Pan__Part4,
                Cvv2 = response.Cvv2,
                Track1 = response.Track1,
                Track2 = response.Track2,
                Track3 = response.Track3,
                PersianName = response.PersianName,
                EnglishName = response.EnglishName,
                IssueDate = response.IssueDate,
                ExpireDate = response.ExpireDate,
                CifNO = response.CifNO,
                NationalId = response.NationalId,
                Crn = response.Crn,
                Crmno = response.Crmno,
                BranchCode = response.BranchCode,
                BranchName = response.BranchName,
                Pin1_Part2 = response.Pin1_Part2,
                Pin2_Part2 = response.Pin2_Part2,
                AccountType = response.AccountType,
                Track1AdditionalField = response.Track1AdditionalField,
                Track3AdditionalField = response.Track3AdditionalField,
                CardHolderAddress = response.CardHolderAddress,
                CardGroupName = response.CardGroupName,
                EnforcingBranchId = response.EnforcingBranchId,
                MaknaCode = response.MaknaCode,
                DocNumbers = response.DocNumbers?.Select(x => new DocNumber
                {
                    TransactionCode = x.String
                }).ToList()
            };
        }
    }
    public class DocNumber
    {
        public string TransactionCode { get; set; }
    }
}

