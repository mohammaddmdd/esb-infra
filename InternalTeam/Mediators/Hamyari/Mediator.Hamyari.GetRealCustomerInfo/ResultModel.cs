namespace Mediator.Hamyari.GetRealCustomerInfo
{
    class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }
    }

    class ResultData
    {
        
        public string FaName { get; set; }        
        public string FaLastName { get; set; }       
        public string EnName { get; set; }
        
        public string EnLastName { get; set; }
        
        public string FatherName { get; set; }
        
        public string BirthCertificateNumber { get; set; }
        
        public string BirthPlace { get; set; }
        
        public string BirthDate { get; set; }
        
        public string NationalCode { get; set; }
        
        public string RegisterLocation { get; set; }
        
        public string SerialShenasnameh { get; set; }
        
        public string HozehShenasnameh { get; set; }
        
        public string Nationality { get; set; }
        
        public string Religion { get; set; }
        
        public string serialNationalCard { get; set; }
        
        public string Occupation { get; set; }
        
        public bool IsWoman { get; set; }
        
        public bool IsMarried { get; set; }
        
        public bool IsMoghim { get; set; }
        
        public string education { get; set; }
        
        public string Mobile { get; set; }
        
        public string Email { get; set; }
        
        public int ReferenceNumber { get; set; }
        
        public string CustomerNumber { get; set; }
        
        public string Deposit { get; set; }
        
        public string BranchCode { get; set; }
        
        public string NoeShenasnameh { get; set; }
        
        public HomeaddressmodelResult HomeAddressModel { get; set; }
        
        public WorkaddressmodelResult WorkAddressModel { get; set; }
        
        public int state { get; set; }
        
        public string createTime { get; set; }
        
        public string StateTime { get; set; }
        
        public string Comment { get; set; }
        
        public string AgentBranchCode { get; set; }
        
        public string SerialNumber { get; set; }
        
        public string CreatorPanelType { get; set; }
        
        public BaseClassResult ApproverSupervisor { get; set; }
        
        public BaseClassResult project { get; set; }
        
        public BaseClassResult Banker { get; set; }
        
        public BaseClassResult CreatorKanon { get; set; }
        
        public BaseClassResult CreatorHamyar { get; set; }
        
        public BaseClassResult ReferenceKanon { get; set; }
        
        public BaseClassResult ReferenceHamyar { get; set; }
        
        public int RequestVersion { get; set; }
        public string JobDescription { get; set; }
    }

    class HomeaddressmodelResult
    {
        public ProvinceResult Province { get; set; }
        public CityResult City { get; set; }
        public string Street { get; set; }
        public string Alley { get; set; }
        public string Number { get; set; }
        public string Floor { get; set; }
        public string Unit { get; set; }
        public string PostalCode { get; set; }
        public string Phone1 { get; set; }
        public object Phone2 { get; set; }
        public string Fax { get; set; }
    }

    class ProvinceResult
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    class CityResult
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ProvinceId { get; set; }
    }

    class WorkaddressmodelResult
    {
        public ProvinceResult Province { get; set; }
        public CityResult City { get; set; }
        public string Street { get; set; }
        public string Alley { get; set; }
        public string Number { get; set; }
        public string Floor { get; set; }
        public string Unit { get; set; }
        public string PostalCode { get; set; }
        public string Phone1 { get; set; }
        public object Phone2 { get; set; }
        public object Fax { get; set; }
    }

    class BaseClassResult
    {
        public int? Status { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
    }


}
