using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Ard.GetCustomerMobile
{
    [XmlType("com.fanap.business.deposit.service.valueobjects.MobileVO")]
    public class MobileResponse : GeneralVO
    {
        public string mobilePhone { get; set; }
    }

    public class Response
    {
        public string MobileNumber{ get; set; }
        public bool IsSuccess{ get; set; }
        public string Message{ get; set; }
        public int RsCode{ get; set; }
    }
}
