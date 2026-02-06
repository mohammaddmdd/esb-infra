namespace Mediator.In.Core.SearchCustomerAddress.End.Models
{
    public class ResultDataModel
    {
        public List<CustomerAddress> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            return (responseModel == null || responseModel.ResultData == null) ? null : new ResultDataModel
            {
                Result = responseModel.ResultData?.CustomerAddress != null ? responseModel.ResultData?.CustomerAddress?.Select(item => new CustomerAddress
                {
                    Address = item?.Address,
                    AddressType = item?.AddressType,
                    CellphoneNo = item?.CellphoneNo,
                    CityName = item?.CityName,
                    Email = item?.Email,
                    EparchyCode = item?.EparchyCode,
                    PostCode = item?.PostCode,
                    ProvinceCode = item?.ProvinceCode,
                    CreateChannel = item?.CreateChannel,
                    UpdateChannel = item?.UpdateChannel
                }).ToList() :
                new List<CustomerAddress>()
                {
                    new CustomerAddress
                    {
                    Address = responseModel.ResultData?.Address,
                    AddressType = responseModel.ResultData?.AddressType,
                    PostCode = responseModel.ResultData?.PostCode,
                    CellphoneNo = responseModel.ResultData?.CellphoneNo,
                    CityName = responseModel.ResultData?.CityName,
                    EparchyCode = responseModel.ResultData?.EparchyCode,
                    ProvinceCode = responseModel.ResultData?.ProvinceCode
                    }
                }
            };
        }
    }
}