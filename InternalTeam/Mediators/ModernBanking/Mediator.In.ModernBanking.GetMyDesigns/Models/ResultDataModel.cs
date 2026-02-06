using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.GetMyDesigns.Models
{
    public class ResultData
    {
        public int DefinitionId { get; set; }
        public string Title { get; set; }
        public string FirstStateName { get; set; }
        public DataResult Data { get; set; }
        public string Designer { get; set; }
        public List<string> Starters { get; set; }
        public List<UserStateResult> UserStates { get; set; }
        public List<EndSuccessStateResult> EndSuccessStates { get; set; }
        public List<EndSuccessStateResult> EndFailedStates { get; set; }
        public List<UserTransitionResult> UserTransitions { get; set; }
        public int Id { get; set; }
        public string CreationTimestamp { get; set; }
        public bool IsEnable { get; set; }
    }
    public class UserDataModel
    {
        public string Name { get; set; }
        public string NationalCode { get; set; }
    }
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }
        public List<UserDataModel> UserData { get; set; }
        public int? PageSize { get; set; }
        public int? PageNumber { get; set; }
        public int? Total { get; set; }
        public static ResultDataModel Create(ResponseModelSuccess responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel()
            {
                UserData = responseModel.UserData?.Select(x => new UserDataModel()
                {
                    Name = x.Name,
                    NationalCode = x.NationalCode
                }).ToList(),
                Result = responseModel.Designs?.Results?.Select(x => new ResultData()
                {
                    DefinitionId = x.DefinitionId,
                    Title = x.Title,
                    FirstStateName = x.FirstStateName,
                    Data = new DataResult() { DepositNumber = x.Data?.DepositNumber },
                    Designer = x.Designer,
                    Starters = x.Starters,
                    UserStates = x.UserStates?.Select(y => new UserStateResult()
                    {
                        Assignees = y.Assignees,
                        Name = y.Name,
                        Location = new LocationResult() { X = y?.Location?.X, Y = y?.Location?.Y }
                    }).ToList(),
                    EndSuccessStates = x.EndSuccessStates?.Select(y => new EndSuccessStateResult()
                    {
                        Name = y.Name,
                        Location = new LocationResult() { X = y?.Location?.X, Y = y?.Location?.Y }
                    }).ToList(),
                    EndFailedStates = x.EndFailedStates?.Select(y => new EndSuccessStateResult()
                    {
                        Name = y.Name,
                        Location = new LocationResult() { X = y?.Location?.X, Y = y?.Location?.Y }
                    }).ToList(),
                    UserTransitions = x.UserTransitions?.Select(y => new UserTransitionResult()
                    {
                        Name = y?.Name,
                        SourceStateName = y?.SourceStateName,
                        DestinationStateName = y?.DestinationStateName,
                        SubmitButtonText = y?.SubmitButtonText,
                        SubmitButtonType = y?.SubmitButtonType,
                        TransitionInputCollection = new TransitionInputCollectionResult()
                        {
                            CheckboxInputs = y?.TransitionInputCollection?.CheckboxInputs,
                            TextInputs = y?.TransitionInputCollection?.TextInputs
                        },
                        Points = y?.Points?.Select(item => new LocationResult() { X = item.X, Y = item.Y }).ToList()
                    }).ToList(),
                    Id = x.Id,
                    CreationTimestamp = !string.IsNullOrEmpty(x.CreationTimestamp) ?
                    DateTime.Parse(x.CreationTimestamp).GetShamsiDateString().AddSlashToDateString() + " " + DateTime.Parse(x.CreationTimestamp).ToString("HH:mm:ss") : null,
                    IsEnable = x.IsEnable
                }).ToList(),
                PageNumber = responseModel.Designs?.PageNumber,
                PageSize = responseModel.Designs?.PageSize,
                Total = responseModel.Designs?.Total
            };
        }

    }

    public class DataResult
    {
        public string DepositNumber { get; set; }
    }
    public class UserStateResult
    {
        public List<string> Assignees { get; set; }
        public string Name { get; set; }
        public LocationResult Location { get; set; }
    }
    public class LocationResult
    {
        public string X { get; set; }
        public string Y { get; set; }
    }
    public class EndSuccessStateResult
    {
        public string Name { get; set; }
        public LocationResult Location { get; set; }
    }

    public class UserTransitionResult
    {
        public string Name { get; set; }
        public string SourceStateName { get; set; }
        public string DestinationStateName { get; set; }
        public string SubmitButtonText { get; set; }
        public int? SubmitButtonType { get; set; }
        public TransitionInputCollectionResult TransitionInputCollection { get; set; }
        public List<LocationResult> Points { get; set; }
    }

    public class TransitionInputCollectionResult
    {
        public List<JObject> TextInputs { get; set; }
        public List<JObject> CheckboxInputs { get; set; }

    }
}


