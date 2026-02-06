using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Nix.TosanSabteAhval.GetEstelam3T.Models
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultDataModel ResultData { get; set; }
       // public object Exceptions { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static ResultModel Set(Message modelMessage, Envelope model, bool isSuccess)
        {
            if (modelMessage == null)
                return null;

            return new ResultModel
            {
                RsCode = modelMessage.RsCode,
                Message = modelMessage.FaMessage,
                IsSuccess = isSuccess,
                ResultData = ResultDataModel.Set(model?.Body?.getEstelam3TResponse?.@return),
                
            };
        }

        public static ResultModel SetWithException(Message modelMessage, Envelope model, object exception)
        {
            if (modelMessage == null)
                return null;

            var res = new ResultModel
            {
                RsCode = modelMessage.RsCode,
                Message = modelMessage.FaMessage,
                IsSuccess = true,
                ResultData = ResultDataModel.Set(model?.Body?.getEstelam3TResponse?.@return, exception),
                
            };
            return res;
        }

    }

    public class ResultDataModel
    {
        public string BirthDate { get; set; }
        public string BookNo { get; set; }
        public string BookRow { get; set; }
        public string DeathStatus { get; set; }
        public string Family { get; set; }
        public string FatherName { get; set; }
        public string Gender { get; set; }
        public string Name { get; set; }
        public string NationalId { get; set; }
        public string OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public string ShenasnameNo { get; set; }
        public string ShenasnameSeri { get; set; }
        public string ShenasnameSerial { get; set; }
        public string DeathDate { get; set; }
        public string ResponseTime { get; set; }
        public string ConversationId { get; set; }
        public string Signature { get; set; }
        public object? Exceptions { get; set; }

        public static ResultDataModel Set(@return model)
        {
            if (model == null)
                return null;
            return new ResultDataModel
            {
                NationalId = model.estelam3TPersonInfoResult?.nin,
                Name = model.estelam3TPersonInfoResult?.name,
                Family = model.estelam3TPersonInfoResult?.family,
                FatherName = model.estelam3TPersonInfoResult?.fatherName,
                ShenasnameNo = model.estelam3TPersonInfoResult?.shenasnameNo,
                ShenasnameSeri = model.estelam3TPersonInfoResult?.shenasnameSeri,
                ShenasnameSerial = model.estelam3TPersonInfoResult?.shenasnameSerial,
                BirthDate = model.estelam3TPersonInfoResult?.birthDate,
                Gender = model.estelam3TPersonInfoResult?.gender,
                OfficeCode = model.estelam3TPersonInfoResult?.officeCode,
                OfficeName = model.estelam3TPersonInfoResult?.officeName,
                BookNo = model.estelam3TPersonInfoResult?.bookNo,
                BookRow = model.estelam3TPersonInfoResult?.bookRow,
                DeathStatus = model.estelam3TPersonInfoResult?.deathStatus,
                DeathDate = model.estelam3TPersonInfoResult?.deathDate,
                ResponseTime = model.trackingInfo?.responseTime,
                ConversationId = model.trackingInfo?.conversationId,
                Signature = model.trackingInfo?.signature,
                Exceptions = string.IsNullOrEmpty(model?.estelam3TPersonInfoResult?.message) ? string.Empty :
                                    model?.estelam3TPersonInfoResult?.exceptionMessage?.JsonDeserialize<ExceptionMessage>()?.Exceptions

            };
        }

        public static ResultDataModel Set(@return model, object exception)
        {
            if (model == null)
                return null;
            return new ResultDataModel
            {
                NationalId = model.estelam3TPersonInfoResult?.nin,
                Name = model.estelam3TPersonInfoResult?.name,
                Family = model.estelam3TPersonInfoResult?.family,
                FatherName = model.estelam3TPersonInfoResult?.fatherName,
                ShenasnameNo = model.estelam3TPersonInfoResult?.shenasnameNo,
                ShenasnameSeri = model.estelam3TPersonInfoResult?.shenasnameSeri,
                ShenasnameSerial = model.estelam3TPersonInfoResult?.shenasnameSerial,
                BirthDate = model.estelam3TPersonInfoResult?.birthDate,
                Gender = model.estelam3TPersonInfoResult?.gender,
                OfficeCode = model.estelam3TPersonInfoResult?.officeCode,
                OfficeName = model.estelam3TPersonInfoResult?.officeName,
                BookNo = model.estelam3TPersonInfoResult?.bookNo,
                BookRow = model.estelam3TPersonInfoResult?.bookRow,
                DeathStatus = model.estelam3TPersonInfoResult?.deathStatus,
                DeathDate = model.estelam3TPersonInfoResult?.deathDate,
                ResponseTime = model.trackingInfo?.responseTime,
                ConversationId = model.trackingInfo?.conversationId,
                Signature = model.trackingInfo?.signature,
                Exceptions = exception 
            };
        }
    }
}
