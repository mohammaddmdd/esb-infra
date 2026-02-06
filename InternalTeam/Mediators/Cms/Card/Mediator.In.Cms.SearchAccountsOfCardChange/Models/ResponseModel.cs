using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Cms.SearchAccountsOfCardChange.Models
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.AccountsOfCardChangeReportVOService")]
    public class AccountsOfCardChangeReportVOService {
    [XmlElement(ElementName = "cardPAN")]
    public string CardPAN { get; set; }
    [XmlElement(ElementName = "personnelName")]
    public string PersonnelName { get; set; }
    [XmlElement(ElementName = "applyDate")]
    public string ApplyDate { get; set; }
    [XmlElement(ElementName = "applyTime")]
    public string ApplyTime { get; set; }
    [XmlElement(ElementName = "oldMainAccountStr")]
    public string OldMainAccountStr { get; set; }
    [XmlElement(ElementName = "newMainAccountStr")]
    public string NewMainAccountStr { get; set; }
    [XmlElement(ElementName = "addedSubsidiaryAccountStrList")]
    public AddedSubsidiaryAccountStrList AddedSubsidiaryAccountStrList { get; set; }
    [XmlElement(ElementName = "deletedSubsidiaryAccountStrList")]
    public DeletedSubsidiaryAccountStrList DeletedSubsidiaryAccountStrList { get; set; }
}

[XmlRoot(ElementName = "addedSubsidiaryAccountStrList")]
public class AddedSubsidiaryAccountStrList
{
    [XmlElement(ElementName = "string")]
    public List<string> String { get; set; }
}

[XmlRoot(ElementName = "deletedSubsidiaryAccountStrList")]
public class DeletedSubsidiaryAccountStrList
{
    [XmlElement(ElementName = "string")]
    public List<string> String { get; set; }
}

[XmlRoot(ElementName = "accountsOfCardChangeReportVOService")]
public class AccountsOfCardChangeReportVOServiceList
{
    [XmlElement(ElementName = "com.fanap.cms.service.valueobjects.AccountsOfCardChangeReportVOService")]
    public List<AccountsOfCardChangeReportVOService> AccountsOfCardChangeReportVOService { get; set; }
}

[XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.AccountsOfCardChangeReportListVO")]
public class ResponseModel {
    [XmlElement(ElementName = "rsCode")]
    public string RsCode { get; set; }
    [XmlElement(ElementName = "serviceRsCode")]
    public string ServiceRsCode { get; set; }
    [XmlElement(ElementName = "serviceRsCodeString")]
    public string ServiceRsCodeString { get; set; }
    [XmlElement(ElementName = "inputData")]
    public string InputData { get; set; }
    [XmlElement(ElementName = "message")]
    public string Message { get; set; }
    [XmlElement(ElementName = "coreRSCode")]
    public string CoreRSCode { get; set; }
    [XmlElement(ElementName = "accountsOfCardChangeReportVOService")]
    public AccountsOfCardChangeReportVOServiceList AccountsOfCardChangeReportVOService { get; set; }
}
}