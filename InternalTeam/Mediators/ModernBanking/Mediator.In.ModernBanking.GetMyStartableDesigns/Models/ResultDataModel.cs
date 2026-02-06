using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.GetMyStartableDesigns.Models
{
    public class ResultData
    {
        public string DefinitionName { get; set; }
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
        public string DisabledTimestamp { get; set; }
        public bool IsEnable { get; set; }
        public DesignMetaDataResult DesignMetaData { get; set; }
    }
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }
        public int? PageSize { get; set; }
        public int? PageNumber { get; set; }
        public int? Total { get; set; }
        public List<UserDataModel> UserData { get; set; }
        public static ResultDataModel Create(ResponseModelSuccess responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel()
            {
                Result = responseModel.Designs?.Results?.Select(x => new ResultData()
                {
                    DefinitionName = x.DefinitionName,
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
                        Points = y?.Points?.Select(item => new LocationResult() { X = item.X, Y = item.Y }).ToList(),
                        TransitionMetaData = new TransitionMetaDataResult()
                        {
                            From = y?.TransitionMetaData?.From,
                            To = y?.TransitionMetaData?.To
                        },
                        NeedsOtp = y?.NeedsOtp,
                    }).ToList(),
                    Id = x.Id,
                    CreationTimestamp = !string.IsNullOrEmpty(x.CreationTimestamp) ?
                    DateTime.Parse(x.CreationTimestamp).GetShamsiDateString().AddSlashToDateString() + " " + DateTime.Parse(x.CreationTimestamp).ToString("HH:mm:ss") : null,
                    DisabledTimestamp = !string.IsNullOrEmpty(x.DisabledTimestamp) ?
                    DateTime.Parse(x.DisabledTimestamp).GetShamsiDateString().AddSlashToDateString() + " " + DateTime.Parse(x.DisabledTimestamp).ToString("HH:mm:ss") : null,
                    IsEnable = x.IsEnable,
                    DesignMetaData = new DesignMetaDataResult()
                    {
                        StartPoint = new LocationResult()
                        {
                            X = x.DesignMetaData?.StartPoint?.X,
                            Y = x.DesignMetaData?.StartPoint?.Y,
                        },
                        StartTransitionMetaData = new StartTransitionMetaDataResult()
                        {
                            TransitionMetaData = new TransitionMetaDataResult()
                            {
                                From = x.DesignMetaData?.StartTransitionMetaData?.TransitionMetaData?.From,
                                To = x.DesignMetaData?.StartTransitionMetaData?.TransitionMetaData?.To
                            },
                            Path = x.DesignMetaData?.StartTransitionMetaData?.Path?.Select(path => new LocationResult()
                            {
                                X = path?.X,
                                Y = path?.Y
                            }).ToList()
                        },
                    }
                }).ToList(),
                PageNumber = responseModel.Designs?.PageNumber,
                PageSize = responseModel.Designs?.PageSize,
                Total = responseModel.Designs?.Total,
                UserData = responseModel.UserData == null || !responseModel.UserData.Any() ? null : responseModel.UserData?.Select(x => new UserDataModel()
                {
                    Name = x.Name,
                    NationalCode = x.NationalCode
                }).ToList()
            };
        }

    }

    public class DataResult
    {
        public string DepositNumber { get; set; }
    }
    public class UserDataModel
    {
        public string Name { get; set; }
        public string NationalCode { get; set; }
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
        public TransitionMetaDataResult TransitionMetaData { get; set; }
        public bool? NeedsOtp { get; set; }
    }

    public class TransitionInputCollectionResult
    {
        public List<JObject> TextInputs { get; set; }
        public List<JObject> CheckboxInputs { get; set; }

    }

    public class TransitionMetaDataResult
    {
        public string From { get; set; }
        public string To { get; set; }
    }

    public class DesignMetaDataResult
    {
        public LocationResult StartPoint { get; set; }
        public StartTransitionMetaDataResult StartTransitionMetaData { get; set; }
    }

    public class StartTransitionMetaDataResult
    {
        public TransitionMetaDataResult TransitionMetaData { get; set; }
        public List<LocationResult> Path { get; set; }
    }
}


