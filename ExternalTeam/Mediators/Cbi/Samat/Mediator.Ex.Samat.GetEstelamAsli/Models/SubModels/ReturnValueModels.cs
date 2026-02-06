using System.Linq;
using System.Xml.Serialization;
using System.Collections.Generic;
using Mediator.Ex.Samat.GetEstelamAsli.Extensions;

namespace Mediator.Ex.Samat.GetEstelamAsli.Models.SubModels
{
    [XmlRoot(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class ReturnValueResponse
    {
        [XmlElement(ElementName = "BadHesabiDate", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string BadHesabiDate { get; set; }

        [XmlElement(ElementName = "Country", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string Country { get; set; }

        [XmlElement(ElementName = "CustomerType", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string CustomerType { get; set; }

        [XmlElement(ElementName = "DateEstlm", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string DateEstlm { get; set; }

        [XmlElement(ElementName = "EstelamAsliRows", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public EstelamAsliRows EstelamAsliRows { get; set; }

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

    public class BasePureResultReturnValue
    {
        public string BadHesabiDate { get; set; }

        public string CustomerType { get; set; }

        public string DateEstlm { get; set; }

        public string FName { get; set; }

        public string LName { get; set; }

        public string LegalId { get; set; }

        public string NationalCd { get; set; }

        public string ShenaseEstlm { get; set; }

        public string ShenaseRes { get; set; }        
    }

    public class PureResultReturnValue : BasePureResultReturnValue
    {
        public string Country { get; set; }

        public List<PureResultEstelamAsli> EstelamAsliRows { get; set; }

        public static PureResultReturnValue Set(ReturnValueResponse returnValueResponse)
        {            
            if (returnValueResponse is null ||
                (returnValueResponse.BadHesabiDate is null &&
                returnValueResponse.Country is null &&
                returnValueResponse.CustomerType is null &&
                returnValueResponse.DateEstlm is null &&
                (returnValueResponse.EstelamAsliRows is null || !returnValueResponse.EstelamAsliRows.EstelamAsliRow.Any()) &&
                returnValueResponse.FName is null &&
                returnValueResponse.LegalId is null &&
                returnValueResponse.LName is null &&
                returnValueResponse.NationalCd is null &&
                returnValueResponse.ShenaseEstlm is null &&
                returnValueResponse.ShenaseRes is null
                ))
                return null;

            return new PureResultReturnValue()
            {
                BadHesabiDate = returnValueResponse.BadHesabiDate?.ToNull(),
                Country = returnValueResponse.Country?.ToNull(),
                CustomerType = returnValueResponse.CustomerType?.ToNull(),
                DateEstlm = returnValueResponse.DateEstlm?.ToNull(),
                EstelamAsliRows = returnValueResponse.EstelamAsliRows?.EstelamAsliRow != null && returnValueResponse.EstelamAsliRows.EstelamAsliRow.Any() ? returnValueResponse.EstelamAsliRows.EstelamAsliRow.Select(PureResultEstelamAsli.Set).ToList() : null,
                FName = returnValueResponse.FName?.ToNull(),
                LegalId = returnValueResponse.LegalId?.ToNull(),
                LName = returnValueResponse.LName?.ToNull(),
                NationalCd = returnValueResponse.NationalCd?.ToNull(),
                ShenaseEstlm = returnValueResponse.ShenaseEstlm?.ToNull(),
                ShenaseRes = returnValueResponse.ShenaseRes?.ToNull()
            };
        }
    }

    public class NewPureResultReturnValue : BasePureResultReturnValue
    {
        public List<NewPureResultEstelamAsli> EstelamAsliRows { get; set; }

        public static NewPureResultReturnValue Set(ReturnValueResponse returnValueResponse)
        {            
            if (returnValueResponse is null ||
                (returnValueResponse.BadHesabiDate is null &&
                returnValueResponse.CustomerType is null &&
                returnValueResponse.DateEstlm is null &&
                (returnValueResponse.EstelamAsliRows is null || !returnValueResponse.EstelamAsliRows.EstelamAsliRow.Any()) &&
                returnValueResponse.FName is null &&
                returnValueResponse.LegalId is null &&
                returnValueResponse.LName is null &&
                returnValueResponse.NationalCd is null &&
                returnValueResponse.ShenaseEstlm is null &&
                returnValueResponse.ShenaseRes is null
                ))
                return null;

            return new NewPureResultReturnValue()
            {
                BadHesabiDate = returnValueResponse.BadHesabiDate?.ToNull(),
                CustomerType = returnValueResponse.CustomerType?.ToNull(),
                DateEstlm = returnValueResponse.DateEstlm?.ToNull(),
                EstelamAsliRows = returnValueResponse.EstelamAsliRows?.EstelamAsliRow != null && returnValueResponse.EstelamAsliRows.EstelamAsliRow.Any() ? returnValueResponse.EstelamAsliRows.EstelamAsliRow.Select(NewPureResultEstelamAsli.Set).ToList() : null,
                FName = returnValueResponse.FName?.ToNull(),
                LegalId = returnValueResponse.LegalId?.ToNull(),
                LName = returnValueResponse.LName?.ToNull(),
                NationalCd = returnValueResponse.NationalCd?.ToNull(),
                ShenaseEstlm = returnValueResponse.ShenaseEstlm?.ToNull(),
                ShenaseRes = returnValueResponse.ShenaseRes?.ToNull()
            };
        }
    }
}
