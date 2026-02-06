using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.BlockWithdraw
{
    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    [System.Xml.Serialization.XmlRoot("com.fanap.business.deposit.service.valueobjects.BlockOrUnBlockVO", Namespace = "", IsNullable = false)]
    public partial class BlockOrUnBlockVO : GeneralVO
    {
        public ulong blockOrUnBlockLetterId { get; set; }

    }
}
