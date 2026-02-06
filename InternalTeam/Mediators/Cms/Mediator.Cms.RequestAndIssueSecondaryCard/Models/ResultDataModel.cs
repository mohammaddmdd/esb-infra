using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Cms.RequestAndIssueSecondaryCard.Models
{
    public class ResultDataModel
    {
        public string PAN_PART1 { get; set; }
        public string PAN_PART2 { get; set; }
        public string PAN_PART3 { get; set; }
        public string PAN_PART4 { get; set; }
        public string TRACK1 { get; set; }
        public string TRACK2 { get; set; }
        public string TRACK3 { get; set; }
        public string PersianName { get; set; }
        public string EnglishName { get; set; }
        public string IssueDate { get; set; }
        public string ExpireDate { get; set; }
        public string CustomerNumber { get; set; }
        public string NationalId { get; set; }
        public string CardNumber { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string Track1AdditionalField { get; set; }
        public string Track3AdditionalField { get; set; }
        public string CardGroupName { get; set; }
        public List<string> DocNumbers { get; set; }
        public string Crn { get; set; }
        public string Crmno { get; set; }
        public string CVV2 { get; set; }
        public string MaknaCode { get; set; }
        public string Address { get; set; }
        public string PostalCode { get; set; }
        public string MobileNumber { get; set; }
        public string ConfirmationCode { get; set; }
        public static ResultDataModel Create(EmbossFileResponseVO response = null)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                PAN_PART1 = response.PAN__PART1,
                PAN_PART2 = response.PAN__PART2,
                PAN_PART3 = response.PAN__PART3,
                PAN_PART4 = response.PAN__PART4,
                TRACK1 = response.Track1,
                TRACK2 = response.Track2,
                TRACK3 = response.Track3,
                PersianName = response.PersianName,
                EnglishName = response.EnglishName,
                IssueDate = response.IssueDate,
                ExpireDate = response.ExpireDate,
                CustomerNumber = response.CifNO,
                NationalId = response.NationalId,
                CardNumber = response.PAN,
                BranchCode = response.BranchCode,
                BranchName = response.BranchName,
                Track1AdditionalField = response.Track1AdditionalField,
                Track3AdditionalField = response.Track3AdditionalField,
                CardGroupName = response.CardGroupName,
                DocNumbers = response.DocNumbers.Select(q => q.String).ToList(),
                Crn = response.CRN,
                Crmno = response.CRMNO,
                CVV2 = response.CVV2,
                MaknaCode = response.MaknaCode,
                Address = response.Address,
                PostalCode = response.PostalCode,
                ConfirmationCode = response.ConfirmationCode,
                MobileNumber = response.MobileNumber
            };
        }
    }
}


