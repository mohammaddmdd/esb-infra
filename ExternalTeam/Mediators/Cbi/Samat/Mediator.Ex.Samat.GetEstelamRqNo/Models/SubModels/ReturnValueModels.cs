using System.Linq;
using System.Xml.Serialization;
using System.Collections.Generic;
using Mediator.Ex.Samat.GetEstelamRqNo.Extensions;

namespace Mediator.Ex.Samat.GetEstelamRqNo.Models.SubModels
{
    public interface IReturnValue { }

    #region Response
    public class MainReturnValue
    {
        [XmlElement(ElementName = "BadHesabiDate", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string BadHesabiDate { get; set; }

        [XmlElement(ElementName = "CustomerType", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string CustomerType { get; set; }

        [XmlElement(ElementName = "DateEstlm", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string DateEstlm { get; set; }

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

    [XmlRoot(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class ReturnValueOldResponse : MainReturnValue
    {
        [XmlElement(ElementName = "Country", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string Country { get; set; }

        [XmlElement(ElementName = "EstelamAsliRows", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public EstelamAsliRowsOldResponse EstelamAsliRows { get; set; }
    }

    [XmlRoot(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class ReturnValueNewResponse : MainReturnValue
    {
        [XmlElement(ElementName = "EstelamAsliRows", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public EstelamAsliRowsNewResponse EstelamAsliRows { get; set; }
    }

    #endregion

    #region Result

    public class ReturnValueResult : IReturnValue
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

        public List<NewEstelamAsliRowResult> EstelamAsliRows { get; set; }

        public static ReturnValueResult Create(ReturnValueNewResponse response)
        {
            if (response is null) return null;

            return new ReturnValueResult
            {
                BadHesabiDate = response.BadHesabiDate.ToNull(),
                CustomerType = response.CustomerType.ToNull(),
                DateEstlm = response.DateEstlm.ToNull(),
                FName = response.FName.ToNull(),
                LName = response.LName.ToNull(),
                LegalId = response.LegalId.ToNull(),
                NationalCd = response.NationalCd.ToNull(),
                EstelamAsliRows = response.EstelamAsliRows?.EstelamAsliRow != null && response.EstelamAsliRows.EstelamAsliRow.Any() ? response.EstelamAsliRows.EstelamAsliRow.Select(NewEstelamAsliRowResult.Set).ToList() : null,
                ShenaseEstlm = response.ShenaseEstlm.ToNull(),
                ShenaseRes = response.ShenaseRes.ToNull()
            };
        }
    }

    public class NewPureResultReturnValue : ReturnValueResult
    {
        public static NewPureResultReturnValue CreatePure(ReturnValueNewResponse returnValueResponse)
        {
            if (returnValueResponse is null)
                return null;

            return new NewPureResultReturnValue()
            {
                BadHesabiDate = returnValueResponse.BadHesabiDate.ToNull(),
                CustomerType = returnValueResponse.CustomerType.ToNull(),
                DateEstlm = returnValueResponse.DateEstlm.ToNull(),
                EstelamAsliRows = returnValueResponse.EstelamAsliRows?.EstelamAsliRow != null && returnValueResponse.EstelamAsliRows.EstelamAsliRow.Any() ? returnValueResponse.EstelamAsliRows.EstelamAsliRow.Select(NewEstelamAsliRowResult.Set).ToList() : null,
                FName = returnValueResponse.FName.ToNull(),
                LName = returnValueResponse.LName.ToNull(),
                LegalId = returnValueResponse.LegalId.ToNull(),
                NationalCd = returnValueResponse.NationalCd.ToNull(),
                ShenaseEstlm = returnValueResponse.ShenaseEstlm.ToNull(),
                ShenaseRes = returnValueResponse.ShenaseRes.ToNull()
            };
        }
    }


    public class OldReturnValueResult : IReturnValue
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

        public string Country { get; set; }

        public List<OldEstelamAsliRowResult> EstelamAsliRows { get; set; }

        public static OldReturnValueResult Create(ReturnValueOldResponse response)
        {
            if (response is null) return null;

            return new OldReturnValueResult
            {
                BadHesabiDate = response.BadHesabiDate.ToNull(),
                CustomerType = response.CustomerType.ToNull(),
                DateEstlm = response.DateEstlm.ToNull(),
                FName = response.FName.ToNull(),
                LName = response.LName.ToNull(),
                LegalId = response.LegalId.ToNull(),
                NationalCd = response.NationalCd.ToNull(),
                EstelamAsliRows = response.EstelamAsliRows?.EstelamAsliRow != null && response.EstelamAsliRows.EstelamAsliRow.Any() ? response.EstelamAsliRows.EstelamAsliRow.Select(OldEstelamAsliRowResult.Set).ToList() : null,
                ShenaseEstlm = response.ShenaseEstlm.ToNull(),
                ShenaseRes = response.ShenaseRes.ToNull(),
                Country = response.Country.ToNull()
            };
        }
    }

    public class OldPureResultReturnValue : IReturnValue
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

        public string Country { get; set; }

        public List<OldEstelamAsliRowResult> EstelamAsliRows { get; set; }

        public static OldPureResultReturnValue CreatePure(ReturnValueOldResponse returnValueResponse)
        {
            if (returnValueResponse is null)
                return null;

            return new OldPureResultReturnValue()
            {
                BadHesabiDate = returnValueResponse.BadHesabiDate.ToNull(),
                CustomerType = returnValueResponse.CustomerType.ToNull(),
                DateEstlm = returnValueResponse.DateEstlm.ToNull(),
                EstelamAsliRows = returnValueResponse.EstelamAsliRows?.EstelamAsliRow != null && returnValueResponse.EstelamAsliRows.EstelamAsliRow.Any() ? returnValueResponse.EstelamAsliRows.EstelamAsliRow.Select(OldEstelamAsliRowResult.Set).ToList() : null,
                FName = returnValueResponse.FName.ToNull(),
                LegalId = returnValueResponse.LegalId.ToNull(),
                LName = returnValueResponse.LName.ToNull(),
                NationalCd = returnValueResponse.NationalCd.ToNull(),
                ShenaseEstlm = returnValueResponse.ShenaseEstlm.ToNull(),
                ShenaseRes = returnValueResponse.ShenaseRes.ToNull(),
                Country = returnValueResponse.Country.ToNull()
            };
        }
    }

    public class ReturnValueOldResult : MainReturnValue
    {
        public string Country { get; set; }

        public EstelamAsliRowsOldResponse EstelamAsliRows { get; set; }
    }

    #endregion
}

