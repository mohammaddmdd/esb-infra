using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.InfoObject
{
    public class ViewModels
    {
         
        public class GetGuaranteeResponseData
        {
            public string GuaranteeType { get; set; }
            public string GuaranteeTypeName { get; set; }
            public string FileCode { get; set; }
            public string Cost { get; set; }
            public string CustomerName { get; set; }
            public string IssueDate { get; set; }
            public string ExpireDate { get; set; }
            public string StakeHolder { get; set; }
            public string Description { get; set; }
            public string CustomerAddress { get; set; }
            public string BranchCode { get; set; }
            public string BranchName { get; set; }
            public string StatusCode { get; set; }
            public string StatusName { get; set; }
            public string CurrencyName { get; set; }
            public string CurrencyCode { get; set; }
            public string SepamCode { get; set; }
            public string CustomerFatherNameOrCompanyType { get; set; }
            public string CustomerCertificateNumberOrRegisterationNumber { get; set; }
            public string CustomerNationalCode { get; set; }
            public string CustomerBirthDateOrRegisterDate { get; set; }
            public string CustomerBirthOrRegisterLocation { get; set; }
            public string CustomerEconomicalCode { get; set; }
            public string ThirdPartTitle { get; set; }
        }
         

        public class GetShebaResponseData
        {         
            public string DepositNumber { get; set; }
            public string ShebaNumber { get; set; }
            public string DepositName { get; set; }
     
        }



    }
}
