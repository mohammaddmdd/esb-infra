using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Hamyari.GetkanonAndProject.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel responseModels = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModels)
            }.ToJson();
        }
    }
    public class Result
    {
        public EsbProject Project { get; set; }
        public Kanon Kanon { get; set; }
     
        public static Result Set(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new Result
            {
                Project =new EsbProject (){
                    ProjectCode= responseModel.project?.Code,
                    ProjectName= responseModel.project?.Name,
                    ProjectStatus= responseModel.project?.Status },
                Kanon = responseModel.kanon
            };
        }
    }

    public class EsbProject
    {
        public string ProjectCode { get; set; }
        public string ProjectName { get; set; }
        public string ProjectStatus { get; set; }
    }
}

