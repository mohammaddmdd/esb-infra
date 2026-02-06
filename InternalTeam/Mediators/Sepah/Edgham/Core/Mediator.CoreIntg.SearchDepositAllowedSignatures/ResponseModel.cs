using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.CoreIntg.SearchDepositAllowedSignatures
{   
    [XmlType(TypeName = "com.fanap.business.deposit.service.valueobjects.DepositCustomerSignaturesReturnVO")]
    public class SearchDepositAllowedSignaturesVO : GeneralVO
    {        
        public List<DepositAllowedSignaturesInfos> depositAllowedSignaturesInfos { get; set; }
    }

    [XmlType(TypeName = "com.fanap.business.deposit.service.valueobjects.DepositCustomerSignatureVO")]
    public class DepositAllowedSignaturesInfos
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string nationalCode { get; set; }
        public List<Signature> signatures { get; set; }
    }

    [XmlType(TypeName = "com.fanap.business.deposit.service.valueobjects.CustomerSignatureVO")]
    public class Signature
    {
        public byte[] signature { get; set; }
    }  
}
