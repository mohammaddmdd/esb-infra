using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using Mediator.Ex.Samat.GetEstelamVasighe.Extensions;

namespace Mediator.Ex.Samat.GetEstelamVasighe.Models.SubModels
{
    [XmlRoot(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class ReturnValueResponse
    {
        [XmlElement(ElementName = "BankCode", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string BankCode { get; set; }
        [XmlElement(ElementName = "DateEstlm", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string DateEstlm { get; set; }
        [XmlElement(ElementName = "EstelamVasigheRows", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public EstelamVasigheRows EstelamVasigheRows { get; set; }
        [XmlElement(ElementName = "RequestNum", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string RequestNum { get; set; }
        [XmlElement(ElementName = "ShenaseEstlm", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ShenaseEstlm { get; set; }
        [XmlElement(ElementName = "ShenaseRes", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ShenaseRes { get; set; }
        [XmlElement(ElementName = "ShobeCode", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ShobeCode { get; set; }
    }

    public class ReturnValueResult
    {
        public string BankCode { get; set; }

        public string DateEstlm { get; set; }

        public List<PureEstelamVasigheRowResult> EstelamVasigheRows { get; set; }

        public string RequestNum { get; set; }

        public string ShenaseEstlm { get; set; }

        public string ShenaseRes { get; set; }

        public string ShobeCode { get; set; }

        public static ReturnValueResult Set(ReturnValueResponse returnValue)
        {
            if (returnValue is null ||
               (
               returnValue.BankCode is null &&
               returnValue.DateEstlm is null &&
               (returnValue.EstelamVasigheRows?.EstelamVasigheRow is null || !returnValue.EstelamVasigheRows.EstelamVasigheRow.Any()) &&
               returnValue.RequestNum is null &&
               returnValue.ShenaseEstlm is null &&
               returnValue.ShenaseRes is null &&
               returnValue.ShobeCode is null
               ))
                return null;

            return new ReturnValueResult
            {
                BankCode = returnValue.BankCode?.ToNull(),
                DateEstlm = returnValue.DateEstlm?.ToNull(),
                EstelamVasigheRows = returnValue.EstelamVasigheRows?.EstelamVasigheRow != null && returnValue.EstelamVasigheRows.EstelamVasigheRow.Any() ? returnValue.EstelamVasigheRows.EstelamVasigheRow.Select(PureEstelamVasigheRowResult.Set).ToList() : null,
                RequestNum = returnValue.RequestNum?.ToNull(),
                ShenaseEstlm = returnValue.ShenaseEstlm?.ToNull(),
                ShenaseRes = returnValue.ShenaseRes?.ToNull(),
                ShobeCode = returnValue.ShobeCode?.ToNull()
            };
        }
    }
}
