using Mediator.In.Core.SearchChequeIssuanceBillNumber.Models.ResponseModels;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchChequeIssuanceBillNumber.Models
{
    [XmlRoot(ElementName = "list")]
    public class Response
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.ApiChequeIssuanceRequestDepositBillNumberVO")]
        public List<ResponseApiChequeIssuanceRequestDepositBillNumberVO> ApiChequeIssuanceRequestDepositBillNumberVO { get; set; }
    }
}