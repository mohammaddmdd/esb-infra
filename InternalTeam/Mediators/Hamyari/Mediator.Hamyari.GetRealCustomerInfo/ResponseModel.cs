namespace Mediator.Hamyari.GetRealCustomerInfo
{
    public class ResponseModel
    {
        public string faName { get; set; }
        public string faLastName { get; set; }
        public string enName { get; set; }
        public string enLastName { get; set; }
        public string fatherName { get; set; }
        public string shomarehShenasnameh { get; set; }
        public string birthPlace { get; set; }
        public string birthDate { get; set; }
        public string nationalCode { get; set; }
        public string sodoorShenasnameh { get; set; }
        public string serialShenasnameh { get; set; }
        public string hozehShenasnameh { get; set; }
        public string nationality { get; set; }
        public Religion religion { get; set; }
        public string serialNationalCard { get; set; }
        public string occupation { get; set; }
        public bool isWoman { get; set; }
        public bool isMarried { get; set; }
        public bool isMoghim { get; set; }
        public string education { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        public int referenceNumber { get; set; }
        public string customerNumber { get; set; }
        public string sepordeh { get; set; }
        public string branchCode { get; set; }
        public NoeShenasname noeShenasnameh { get; set; }
        public Homeaddressmodel homeAddressModel { get; set; }
        public Workaddressmodel workAddressModel { get; set; }
        public int state { get; set; }
        public string createTime { get; set; }
        public string stateTime { get; set; }
        public string comment { get; set; }
        public string agentBranchCode { get; set; }
        public string serialNumber { get; set; }
        public CreatePanelType creatorPanelType { get; set; }
        public BaseClass approverSupervisor { get; set; }
        public BaseClass project { get; set; }
        public BaseClass banker { get; set; }
        public BaseClass creatorKanon { get; set; }
        public BaseClass creatorHamyar { get; set; }
        public BaseClass referenceKanon { get; set; }
        public BaseClass referenceHamyar { get; set; }
        public int requestVersion { get; set; }
        public string jobDescription { get; set; }
    }

    public class Homeaddressmodel
    {
        public Province province { get; set; }
        public City city { get; set; }
        public string street { get; set; }
        public string alley { get; set; }
        public string number { get; set; }
        public string floor { get; set; }
        public string unit { get; set; }
        public string postalCode { get; set; }
        public string phone1 { get; set; }
        public string phone2 { get; set; }
        public string fax { get; set; }
    }

    public class Province
    {
        public int id { get; set; }
        public string name { get; set; }
    }

    public class City
    {
        public int id { get; set; }
        public string name { get; set; }
        public int provinceId { get; set; }
    }

    public class Workaddressmodel
    {
        public Province province { get; set; }
        public City city { get; set; }
        public string street { get; set; }
        public string alley { get; set; }
        public string number { get; set; }
        public string floor { get; set; }
        public string unit { get; set; }
        public string postalCode { get; set; }
        public string phone1 { get; set; }
        public string phone2 { get; set; }
        public string fax { get; set; }
    }

    public class BaseClass
    {
        public int status { get; set; }
        public string name { get; set; }
        public string code { get; set; }
    }

    class ErrorResponse
    {
        public string Message { get; set; }
        public int ErrorCode { get; set; }
    }

    public enum Religion
    {
        None,
        AhleTasanon,
        Shye,
        Zartoshti,
        Masihi,
        Kalimi,
        Yahodi,
        Eslam,
        Namalom

    }
    public enum NoeShenasname
    {
        AlmosannaJadid,
        AlmosannaGhadim,
        Asli

    }
    public enum CreatePanelType
    {
        Unknown,
        HamyariPanel,
        BranchPanel,
        EsbPanel,
        InternetBankPanel,
        Schedule,
        CustomerPanel

    }
}
