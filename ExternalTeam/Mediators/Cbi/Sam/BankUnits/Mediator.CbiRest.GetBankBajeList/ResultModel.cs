using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.CbiRest.GetBankBajeList
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public List<BankBajeListResult> ResultData { get; set; }
        internal static ResultModel Set(Message message, ResponseModel responseModel)
        {
            return new ResultModel()
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = BankBajeListResult.Set(responseModel)
            };
        }
    }

    public class BankBajeListResult
    {
        public string ShobeNazerCode { get; set; }
        public string ShobeNazerName { get; set; }
        public string BajeCode { get; set; }
        public string BajeName { get; set; }
        public string LicenseNumber { get; set; }
        public string LicenseDate { get; set; }
        public string OpenDate { get; set; }
        public string StateName { get; set; }
        public string CityName { get; set; }
        public string Region { get; set; }
        public string Address { get; set; }
        public string ZipCode { get; set; }
        public string PhoneNumber { get; set; }
        public string FaxNumber { get; set; }
        public string Status { get; set; }
        public string StatusDescription { get; set; }
        public string LastModifyDate { get; set; }

        public static List<BankBajeListResult> Set(ResponseModel responseModel)
        {

            if (responseModel.Body.GetBankBajeListResponse == null || !responseModel.Body.GetBankBajeListResponse.GetBankBajeListResult.BajeInfo.Any())
                return null;

            return responseModel.Body.GetBankBajeListResponse.GetBankBajeListResult.BajeInfo.Select(b => new BankBajeListResult()
            {
                Address = b.Address.CheckValue(),
                BajeCode = b.BajeCode.CheckValue(),
                BajeName = b.BajeName.CheckValue(),
                CityName = b.CityName.CheckValue(),
                FaxNumber = b.FaxNumber.CheckValue(),
                LastModifyDate = b.LastModifyDate.CheckValue(),
                LicenseDate = b.LicenseDate.CheckValue(),
                LicenseNumber = b.LicenseNumber.CheckValue(),
                OpenDate = b.OpenDate.CheckValue(),
                PhoneNumber = b.PhoneNumber.CheckValue(),
                Region = b.Region.CheckValue(),
                ShobeNazerCode = b.ShobeNazerCode.CheckValue(),
                ShobeNazerName = b.ShobeNazerName.CheckValue(),
                StateName = b.StateName.CheckValue(),
                Status = b.Status.CheckValue(),
                StatusDescription = b.StatusDescription.CheckValue(),
                ZipCode = b.ZipCode.CheckValue()
            }).ToList();
        }
    }
}
