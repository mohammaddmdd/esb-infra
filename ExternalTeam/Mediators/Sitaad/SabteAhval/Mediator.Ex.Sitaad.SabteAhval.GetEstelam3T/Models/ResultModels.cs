using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sitaad.SabteAhval.GetEstelam3T.Shared;
using Mediator.Ex.Sitaad.SabteAhval.GetEstelam3T.Models.SubModels;
using ResultData = Mediator.Ex.Sitaad.SabteAhval.GetEstelam3T.Models.SubModels.ResultData;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelam3T.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static Result Create(Message message, object exception, Return response = null)
        {
            if (message is null)
                return null;

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult || message.RsCode == (int)RsCodeType.RecordNotFoundGeneral ||
                            message.RsCode == (int)RsCodeType.WithOriginalIdentityCardInHandReferToRegistryOffice || message.RsCode == (int)RsCodeType.PersonHasAchievedDegreeOfMartyrdom ||
                            message.RsCode == (int)RsCodeType.NationalNumberOfApplicantHasChanged || message.RsCode == (int)RsCodeType.InvalidNationalCode,
                ResultData = ResultData.Set(response, exception)
            };
        }
    }
}
