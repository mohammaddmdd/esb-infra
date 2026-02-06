using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Customs.SendGuaranteeIssuanceMessage.Models.SubModels
{
    public class ResultDataModel
    {
        public string CustomsGuaranteeNumber { get; set; }
       
        public string BeneficiaryAccountNumber { get; set; }

        public static ResultDataModel Set(Response response)
        {
            return new ResultDataModel();
        }
    }
}
