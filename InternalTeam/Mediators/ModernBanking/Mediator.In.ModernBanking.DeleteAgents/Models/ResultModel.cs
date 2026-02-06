using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.DeleteAgents.Models
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }

        public static string Create(Message message, FailedResponseModel failedResponseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = CreateFailedModel(failedResponseModel)
            }.ToJson();
        }

        public static List<ErrorItem> CreateFailedModel(FailedResponseModel failedResponseModel)
        {
            if (failedResponseModel == null)
                return null;
            var errorItems = new List<ErrorItem>();
            if (failedResponseModel.Errors != null && failedResponseModel.Errors.Any())
            {
                foreach (var error in failedResponseModel.Errors)
                {
                    if (error.Value != null && error.Value.Any())
                    {
                        foreach (var value in error.Value)
                        {
                            var errorItem = new ErrorItem { Desc = value, Code = 1038, ParamName = error.Key, ParamPath = error.Key };
                            errorItems.Add(errorItem);
                        }
                    }
                }
            }
            else
            {
                var errerItem = new ErrorItem { Desc = failedResponseModel.Title, Code = 1038, ParamName = "AgentNationalCode", ParamPath = "AgentNationalCode" };
                errorItems.Add(errerItem);
            }
            return errorItems;
        }
    }
}