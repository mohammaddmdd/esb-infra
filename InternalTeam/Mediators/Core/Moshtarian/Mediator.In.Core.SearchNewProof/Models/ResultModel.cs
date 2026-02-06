using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchNewProof.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }

        public static string SetDotinResultData(bool isSuccess, string message, int rsCode, SearchEsbNewProofResultDotin responseModel2 = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModel2)
            }.ToJson();
        }
        public static string SetFanapResultData(bool isSuccess, string message, int rsCode, SearchEsbNewProofResultFanap responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModel)
            }.ToJson();
        }
    }

    public class Result
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public string NationalCode { get; set; }
        public string BirthCertificateNumber { get; set; }
        public string BirthCertificateSeriaNumber { get; set; }
        public string BirthDate { get; set; }
        public string CellPhoneNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string PostalCode { get; set; }
        public string Type { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string MainStreet { get; set; }
        public string Alley { get; set; }
        public string Plaque { get; set; }
        public string Floor { get; set; }
        public string Unit { get; set; }
        public string Telex { get; set; }
        public List<NewProof> NewProof { get; set; }
        public string ErrorMessage { get; set; }


        public static Result Set(SearchEsbNewProofResultDotin responseModelDotin)
        {
            return (responseModelDotin == null) ? null :
               new Result
               {
                   FirstName = responseModelDotin.SearchEsbNewProofVO?.FirstName,
                   LastName = responseModelDotin.SearchEsbNewProofVO?.LastName,
                   FatherName = responseModelDotin.SearchEsbNewProofVO?.FatherName,
                   NationalCode = responseModelDotin.SearchEsbNewProofVO?.NationalCode,
                   BirthCertificateNumber = responseModelDotin.SearchEsbNewProofVO?.BirthCertificateNumber,
                   BirthCertificateSeriaNumber = responseModelDotin.SearchEsbNewProofVO?.BirthCertificateSeriaNumber,
                   BirthDate = responseModelDotin.SearchEsbNewProofVO?.BirthDate,
                   CellPhoneNumber = responseModelDotin.SearchEsbNewProofVO?.CellPhoneNumber,
                   PhoneNumber = responseModelDotin.SearchEsbNewProofVO?.ContactNumber,
                   Address = responseModelDotin.SearchEsbNewProofVO?.Address,
                   Email = responseModelDotin.SearchEsbNewProofVO?.Email,
                   PostalCode = responseModelDotin.SearchEsbNewProofVO?.PostalCode,
                   Type = responseModelDotin.SearchEsbNewProofVO?.Type,
                   State = responseModelDotin.SearchEsbNewProofVO?.State,
                   City = responseModelDotin.SearchEsbNewProofVO?.City,
                   MainStreet = responseModelDotin.SearchEsbNewProofVO?.MainStreet,
                   Plaque = responseModelDotin.SearchEsbNewProofVO?.Plaque,
                   NewProof = responseModelDotin.SearchEsbNewProofVO?.SearchEsbNewProofImages?.searchEsbNewProofImagesDotin?.Select(x =>
                      new NewProof { Base64ImageList = x.Base64ImageList?.String, NewProofNumber = x.NewProofNumber }).ToList(),
                   ErrorMessage = responseModelDotin.ErrorMessage,

               };
        }

        public static Result Set(SearchEsbNewProofResultFanap responseModelFanap)
        {
            return (responseModelFanap == null) ? null :
               new Result
               {
                   FirstName = responseModelFanap.SearchEsbNewProofVO?.FirstName,
                   LastName = responseModelFanap.SearchEsbNewProofVO?.LastName,
                   FatherName = responseModelFanap.SearchEsbNewProofVO?.FatherName,
                   NationalCode = responseModelFanap.SearchEsbNewProofVO?.NationalCode,
                   BirthCertificateNumber = responseModelFanap.SearchEsbNewProofVO?.BirthCertificateNumber,
                   BirthCertificateSeriaNumber = responseModelFanap.SearchEsbNewProofVO?.BirthCertificateSeriaNumber,
                   BirthDate = responseModelFanap.SearchEsbNewProofVO?.BirthDate,
                   CellPhoneNumber = responseModelFanap.SearchEsbNewProofVO?.CellPhoneNumber,
                   PhoneNumber = responseModelFanap.SearchEsbNewProofVO?.ContactNumber,
                   Address = responseModelFanap.SearchEsbNewProofVO?.Address,
                   Fax = responseModelFanap.SearchEsbNewProofVO?.Fax,
                   Email = responseModelFanap.SearchEsbNewProofVO?.Email,
                   PostalCode = responseModelFanap.SearchEsbNewProofVO?.PostalCode,
                   Type = responseModelFanap.SearchEsbNewProofVO?.Type,
                   State = responseModelFanap.SearchEsbNewProofVO?.State,
                   City = responseModelFanap.SearchEsbNewProofVO?.City,
                   MainStreet = responseModelFanap.SearchEsbNewProofVO?.MainStreet,
                   Alley = responseModelFanap.SearchEsbNewProofVO?.Alley,
                   Plaque = responseModelFanap.SearchEsbNewProofVO?.Plaque,
                   Floor = responseModelFanap.SearchEsbNewProofVO?.Floor,
                   Unit = responseModelFanap.SearchEsbNewProofVO?.Unit,
                   Telex = responseModelFanap.SearchEsbNewProofVO?.Telex,
                   NewProof = responseModelFanap.SearchEsbNewProofVO?.SearchEsbNewProofImages?.SearchEsbNewProofImagesList?.Select(x =>
                       new NewProof { Base64ImageList = x.Base64ImageList?.String, NewProofNumber = x.NewProofNumber }).ToList(),
                   ErrorMessage = responseModelFanap.ErrorMessage,

               };
        }
    }
    public class NewProof
    {
        public string NewProofNumber { get; set; }
        public List<string> Base64ImageList { get; set; }

    }
}
