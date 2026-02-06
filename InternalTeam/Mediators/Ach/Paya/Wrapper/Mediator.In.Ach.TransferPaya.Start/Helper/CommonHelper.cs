using Mediator.In.Ach.TransferPaya.Start.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;


namespace Mediator.In.Ach.TransferPaya.Start.Helper
{
    public static class CommonHelper
    {
        public static async void ValidateInput(this InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {
            if (string.IsNullOrEmpty(inputRequest.SenderReturnDepositNumber) && string.IsNullOrEmpty(inputRequest.SourceDepNum))
            {
                throw new MediatorException("EmptySourceDepositOrReturnDeposit", 1038, new List<ErrorItem> {
                                 new ErrorItem() { Code =3064, ParamName  = "SourceDepNum", ParamPath = "SourceDepNum"},
                                 new ErrorItem() {Code =3064, ParamName  = "SenderReturnDepositNumber", ParamPath = "SenderReturnDepositNumber"},
                        });
            }

            var SamsoniteIsEnable = CommonHelper.GetConfig(dispatcherMessage, "Esb-In-EnableSamsoniteSearchCustomer");
            if (SamsoniteIsEnable.ToSafeBool() == true && string.IsNullOrEmpty(inputRequest.CustomerNumber))
            {
                throw new MediatorException("EmptySCustomerNumber", 1038, new List<ErrorItem> {
                                 new ErrorItem() { Code =3064, ParamName  = "CustomerNumber", ParamPath = "CustomerNumber"},
                        });
            }
        }

        public static string GetConfig(this DispatcherMessage dispatcherMessage, string configKey)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configKey, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
            {
                dispatcherMessage.ApiOptions.TryGetValue(configKey, out var enableSamsonite);
                return enableSamsonite;
            }
        }

        public static void AddIfNotNull(this NewPayaInputRequestModel inputRequest, ResponseModelSearchCustomerByNumber response, DispatcherMessage dispatcherMessage, bool isAccountNumber)
        {
            var hasConfigEnableACHPodFeature = dispatcherMessage.ApiOptions.TryGetValue("EnableACHPodFeature", out var enableACHPodFeature);

            if ((hasConfigEnableACHPodFeature && enableACHPodFeature.ToSafeBool()) || isAccountNumber)
            {
                if (string.IsNullOrEmpty(inputRequest.FullName)
                        || string.IsNullOrEmpty(inputRequest.Address)
                        || string.IsNullOrEmpty(inputRequest.NationalCode)
                        || string.IsNullOrEmpty(inputRequest.ShahabCode)
                        || string.IsNullOrEmpty(inputRequest.Email)
                        || string.IsNullOrEmpty(inputRequest.PostalCode)
                        || string.IsNullOrEmpty(inputRequest.PhoneNumber)
                        || string.IsNullOrEmpty(inputRequest.MobileNumber)
                        || string.IsNullOrEmpty(inputRequest.Nationality))
                {
                    inputRequest.FullName = response.ResultData.FirstName + " " + response.ResultData.LastName;
                    if (string.IsNullOrEmpty(response.ResultData.FirstName) && string.IsNullOrEmpty(response.ResultData.LastName))
                        inputRequest.FullName = string.IsNullOrEmpty(response.ResultData.Name) ? response.ResultData.NameDescPe : response.ResultData.Name;

                    inputRequest.Address = response.ResultData.Address;
                    inputRequest.NationalCode = response.ResultData.NationalCode;
                    inputRequest.ShahabCode = response.ResultData.Shahab;
                    inputRequest.Email = response.ResultData.Email;
                    inputRequest.PostalCode = response.ResultData.PostalCode;
                    inputRequest.PhoneNumber = response.ResultData.PhoneNo;
                    inputRequest.MobileNumber = response.ResultData.CellPhoneNumber;
                    inputRequest.Nationality = response.ResultData.Nationality;
                }
            }
            else
            {
                inputRequest.FullName = response.ResultData.FirstName + " " + response.ResultData.LastName;
                if (string.IsNullOrEmpty(response.ResultData.FirstName) && string.IsNullOrEmpty(response.ResultData.LastName))
                    inputRequest.FullName = string.IsNullOrEmpty(response.ResultData.Name) ? response.ResultData.NameDescPe : response.ResultData.Name;

                inputRequest.Address = response.ResultData.Address;
                inputRequest.NationalCode = response.ResultData.NationalCode;
                inputRequest.ShahabCode = response.ResultData.Shahab;
                inputRequest.Email = response.ResultData.Email;
                inputRequest.PostalCode = response.ResultData.PostalCode;
                inputRequest.PhoneNumber = response.ResultData.PhoneNo;
                inputRequest.MobileNumber = response.ResultData.CellPhoneNumber;
                inputRequest.Nationality = response.ResultData.Nationality;
            }
        }

        public static void AddIfNotNull(this NewPayaInputRequestModel inputRequest, ResponseModelSearchCustomer response, DispatcherMessage dispatcherMessage, bool isAccountNumber)
        {
            var hasConfigEnableACHPodFeature = dispatcherMessage.ApiOptions.TryGetValue("EnableACHPodFeature", out var enableACHPodFeature);

            if ((hasConfigEnableACHPodFeature && enableACHPodFeature.ToSafeBool()) || isAccountNumber)
            {
                if (string.IsNullOrEmpty(inputRequest.FullName)
                        || string.IsNullOrEmpty(inputRequest.Address)
                        || string.IsNullOrEmpty(inputRequest.NationalCode)
                        || string.IsNullOrEmpty(inputRequest.ShahabCode)
                        || string.IsNullOrEmpty(inputRequest.Email)
                        || string.IsNullOrEmpty(inputRequest.PostalCode)
                        || string.IsNullOrEmpty(inputRequest.PhoneNumber)
                        || string.IsNullOrEmpty(inputRequest.MobileNumber)
                        || string.IsNullOrEmpty(inputRequest.Nationality))
                {
                    inputRequest.Address = response.ResultData?.Address;
                    inputRequest.NationalCode = response.ResultData?.NationalCode;
                    inputRequest.ShahabCode = response.ResultData?.ShahabCode;
                    inputRequest.Email = response.ResultData?.Email;
                    inputRequest.PostalCode = response.ResultData?.PostalCode;
                    inputRequest.PhoneNumber = response.ResultData?.PhoneNo;
                    inputRequest.MobileNumber = response.ResultData?.CellphoneNumber;
                    inputRequest.Nationality = response.ResultData?.Nationality;
                    inputRequest.FullName = response.ResultData?.Name ;
                }
            }
            else
            {
                inputRequest.FullName = response.ResultData?.Name;
                inputRequest.ShahabCode = response.ResultData?.ShahabCode;
                inputRequest.Nationality = response.ResultData?.Nationality;
                inputRequest.NationalCode = response.ResultData?.NationalCode;
                inputRequest.MobileNumber = response.ResultData?.CellphoneNumber;
                inputRequest.PostalCode = response.ResultData?.PostalCode;
                inputRequest.Email = response.ResultData?.Email;
                inputRequest.Address = response.ResultData?.Address;
            }
        }
    }
}