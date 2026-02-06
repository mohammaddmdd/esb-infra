using System.Linq;
using System.Xml.Serialization;
using System.Collections.Generic;
using Mediator.Ex.Samat.GetEstelamZamen.Extensions;

namespace Mediator.Ex.Samat.GetEstelamZamen.Models.SubModels
{
    [XmlRoot(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class ReturnValueResponse
    {
        [XmlElement(ElementName = "CustomerType", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string CustomerType { get; set; }
        [XmlElement(ElementName = "DateEstlm", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string DateEstlm { get; set; }
        [XmlElement(ElementName = "EstelamZamenRows", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public EstelamZamenRows EstelamZamenRows { get; set; }
        [XmlElement(ElementName = "FName", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string FName { get; set; }
        [XmlElement(ElementName = "LName", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string LName { get; set; }
        [XmlElement(ElementName = "LegalId", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string LegalId { get; set; }
        [XmlElement(ElementName = "NationalCd", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string NationalCd { get; set; }
        [XmlElement(ElementName = "ShenaseEstlm", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ShenaseEstlm { get; set; }
        [XmlElement(ElementName = "ShenaseRes", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ShenaseRes { get; set; }
    }

    public class ReturnValueResult
    {
        public string CustomerType { get; set; }

        public string DateEstlm { get; set; }

        public List<PureEstelamZamenRowResult> EstelamZamenRows { get; set; }

        public string FName { get; set; }

        public string LName { get; set; }

        public string LegalId { get; set; }

        public string NationalCd { get; set; }

        public string ShenaseEstlm { get; set; }

        public string ShenaseRes { get; set; }

        public static ReturnValueResult Set(ReturnValueResponse returnValue)
        {
            if (returnValue is null) return null;

            if (returnValue is null ||
               (
               returnValue.CustomerType is null &&
               returnValue.DateEstlm is null &&
               (returnValue.EstelamZamenRows is null || !returnValue.EstelamZamenRows.EstelamZamenRow.Any()) &&
               returnValue.FName is null &&
               returnValue.LegalId is null &&
               returnValue.LName is null &&
               returnValue.NationalCd is null &&
               returnValue.ShenaseEstlm is null &&
               returnValue.ShenaseRes is null
               ))
                return null;

            return new ReturnValueResult
            {
                CustomerType = returnValue.CustomerType?.ToNull(),
                DateEstlm = returnValue.DateEstlm?.ToNull(),
                EstelamZamenRows = returnValue.EstelamZamenRows != null && returnValue.EstelamZamenRows.EstelamZamenRow.Any() ? returnValue.EstelamZamenRows.EstelamZamenRow.Select(PureEstelamZamenRowResult.Set).ToList() : null,
                FName = returnValue.FName?.ToNull(),
                LegalId = returnValue.LegalId?.ToNull(),
                LName = returnValue.LName?.ToNull(),
                NationalCd = returnValue.NationalCd?.ToNull(),
                ShenaseEstlm = returnValue.ShenaseEstlm?.ToNull(),
                ShenaseRes = returnValue.ShenaseRes?.ToNull()
            };
        }
    }
}
