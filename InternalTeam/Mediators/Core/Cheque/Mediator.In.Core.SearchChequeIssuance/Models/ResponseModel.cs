using Mediator.In.Core.SearchChequeIssuance.Models.ResponseModel;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchChequeIssuance.Models
{
    [XmlRoot(ElementName = "list")]
    public class Response
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.ApiChequeIssuanceRequestVO")]
        public List<ResponseApiChequeIssuanceRequestVO> ApiChequeIssuanceRequestVO { get; set; }
    }
}