using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Cms.GetOrganizationBatchChargeDescriptions.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = isSuccess? ResultData.Set(responseModel):null
            }.ToJson();
        }
    }

    public class ResultData
    {
        public string OrganizationName { get; set; }
        public string RoutingAccountTypeId { get; set; }
        public List<ResultClass> Result { get; set; }
        public static ResultData Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new ResultData
            {
                OrganizationName = responseModel.OrganizationName,
                RoutingAccountTypeId = responseModel.RoutingAccountTypeId,
                Result = ResultClass.Set(responseModel)
            };
        }

    }
    public class ResultClass
    {
        public string Id { get; set; }
        public string Amount { get; set; }
        public string PersonnelCode { get; set; }
        public string RoutingAccountTypeId { get; set; }
        public string CardPAN { get; set; }
        public string Reversed { get; set; }
        public string Date { get; set; }
        public string OpenToBuy { get; set; }
        public string TrxNumber { get; set; }

        public static List<ResultClass> Set(ResponseModel responseModel)
        {

            return responseModel.BonCardChargeDescVOList?.OrganizationBonCardChargeDescVO?.Select(x => new ResultClass
                {
                    Id = x.Id,
                    Amount = x.Amount,
                    PersonnelCode = x.PersonnelCode,
                    RoutingAccountTypeId = x.RoutingAccountTypeId,
                    CardPAN = x.CardPAN,
                    Reversed = x.Reversed,
                    Date = !string.IsNullOrEmpty(x.Date?.Text) ? DateTime.Parse(x.Date?.Text).GetShamsiDateString().AddSlashToDateString():"",  
                    OpenToBuy = x.OpenToBuy,
                    TrxNumber = x.TrxNumber
                }).ToList();
        }


    }
}
