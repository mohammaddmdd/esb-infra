using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.In.Core.ViewDepositSignatureFormula.Models
{
    public class ResultDataModel
    {

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ViewDepositSignatureFormula> Result { get; set; }


        public static ResultDataModel Create(DepositSignatureFormulaInfo response)
        {
            if (response == null)
                return null;

            var Result = response.ViewDepositSignatureFormulaList?.ViewDepositSignatureFormulaVO?.Select(v => new ViewDepositSignatureFormula()
            {
                StartDate = v.StartDate,
                FormulaSignatureCustomerRelationInfoList = v.FormulaSignatureCustomerRelationInfoList?.FormulaSignatureCustomerRelationInfoVO?
                .Select(x => new FormulaSignatureCustomerRelationInfoResultData
                {
                    CustomerNumber = x.CustomerNumber,
                    FullName = x.FullName,
                    Role = x.Role,
                    DepositRelation = x.DepositRelation
                }).ToList(),
                SignatureFormula = v.SignatureFormula,
                FormulaSignatureExtraInfoList = v.FormulaSignatureExtraInfoList?.ViewDepositExtraSignatureFormulaVO?
                .Select(x => new ViewDepositExtraSignatureFormula
                {
                    FormulaSignatureCustomerRelationInfoList = x.FormulaSignatureCustomerRelationInfoList?.FormulaSignatureCustomerRelationInfoVO?.Select(y => new FormulaSignatureCustomerRelationInfoResultData
                    {
                        CustomerNumber = y.CustomerNumber,
                        FullName = y.FullName,
                        Role = y.Role,
                        DepositRelation = y.DepositRelation
                    }).ToList(),
                    FromAmount = x.FromAmount,
                    ToAmount = x.ToAmount,
                    SignatureFormula = x.SignatureFormula,
                }).ToList(),
            }).ToList();

            return new ResultDataModel() { Result = Result };
        }
    }
    public class ViewDepositExtraSignatureFormula
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<FormulaSignatureCustomerRelationInfoResultData> FormulaSignatureCustomerRelationInfoList { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FromAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ToAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SignatureFormula { get; set; }
    }

    public class ViewDepositSignatureFormula
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string StartDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<FormulaSignatureCustomerRelationInfoResultData> FormulaSignatureCustomerRelationInfoList { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SignatureFormula { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ViewDepositExtraSignatureFormula> FormulaSignatureExtraInfoList { get; set; }
    }

    public class FormulaSignatureCustomerRelationInfoResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FullName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Role { get; set; }
        public string DepositRelation { get; set; }

    }
}


