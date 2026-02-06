namespace Mediator.In.Core.SearchCustomerAddress.End.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultData ResultData { get; set; }

    }

    public class ResultData
    {
        public string Address { get; set; }
        public string PostCode { get; set; }
        public string CellphoneNo { get; set; }
        public string ProvinceCode { get; set; }
        public string EparchyCode { get; set; }
        public string CityName { get; set; }
        public string AddressType { get; set; }
        public string Email { get; set; }
        public string CreateChannel { get; set; }
        public string UpdateChannel { get; set; }
        public List<CustomerAddress> CustomerAddress { get; set; }
    }

    public class CustomerAddress
    {
        public string Address { get; set; }
        public string PostCode { get; set; }
        public string CellphoneNo { get; set; }
        public string ProvinceCode { get; set; }
        public string EparchyCode { get; set; }
        public string CityName { get; set; }
        public string AddressType { get; set; }
        public string Email { get; set; }
        public string CreateChannel { get; set; }
        public string UpdateChannel { get; set; }
    }
}
