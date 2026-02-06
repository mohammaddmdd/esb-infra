using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.GetInstanceHistory.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }
        public List<UserDataModel> UserData { get; set; }
        public Cancelation CancelationDetail { get; set; }

        public static ResultDataModel Create(ResponseModelSuccess responseModel)
        {
            if (responseModel == null)
                return null;

            bool displayCancelationDetail = false;
            if (string.IsNullOrEmpty(responseModel.CancelationDetail?.ActorUserId) && string.IsNullOrEmpty(responseModel.CancelationDetail?.Timestamp))
            {
                displayCancelationDetail = true;
            }

            return new ResultDataModel()
            {
                UserData = responseModel.UserData?.Select(x => new UserDataModel()
                {
                    Name = x.Name,
                    NationalCode = x.NationalCode
                }).ToList(),
                Result = responseModel.Transitions?.Select(x => new ResultData()
                {
                    TransitionId = x.TransitionId,
                    TransitionName = x.TransitionName,
                    Timestamp = !string.IsNullOrEmpty(x.Timestamp) ?
                    DateTime.Parse(x.Timestamp).GetShamsiDateString().AddSlashToDateString() + " " + DateTime.Parse(x.Timestamp).ToString("HH:mm:ss") : null,
                    ActorUserId = x.ActorUserId,
                    Data = new DataResult()
                    {
                        IsSigned = x.Data?.IsSigned,
                    }
                }).ToList(),
                CancelationDetail = displayCancelationDetail ? null : new Cancelation()
                {
                    ActorUserId = responseModel.CancelationDetail?.ActorUserId,
                    Timestamp = !string.IsNullOrEmpty(responseModel.CancelationDetail?.Timestamp) ?
                    DateTime.Parse(responseModel.CancelationDetail?.Timestamp).GetShamsiDateString().AddSlashToDateString() + " " + DateTime.Parse(responseModel.CancelationDetail?.Timestamp).ToString("HH:mm:ss") : null
                }
            };
        }

        public static List<ErrorItem> GenerateErrorListItem(ResponseModelFailed responseModelFailed)
        {
            if (responseModelFailed == null || responseModelFailed.Validations == null)
                return null;

            var errorList = new List<ErrorItem>();
            foreach (var validation in responseModelFailed.Validations)
                foreach (var item in validation.Value)
                {
                    var pName = validation.Key?.Split('.').ToList();
                    string newParamPath;
                    if (pName.FirstOrDefault().ToLower().Equals("input", System.StringComparison.InvariantCultureIgnoreCase))
                    {
                        pName.RemoveAt(0);
                        newParamPath = string.Join(".", pName);
                    }
                    else
                        newParamPath = validation.Key;

                    errorList.Add(new ErrorItem { Code = 1038, Desc = item, ParamPath = newParamPath, ParamName = pName.LastOrDefault() });
                }
            return errorList;
        }
    }

    public class UserDataModel
    {
        public string Name { get; set; }
        public string NationalCode { get; set; }
    }

    public class Cancelation
    {
        public string ActorUserId { get; set; }
        public string Timestamp { get; set; }
    }

    public class ResultData
    {
        public int TransitionId { get; set; }
        public string TransitionName { get; set; }
        public string Timestamp { get; set; }
        public string ActorUserId { get; set; }
        public DataResult Data { get; set; }
    }

    public class DataResult
    {
        public bool? IsSigned { get; set; }
    }
}
