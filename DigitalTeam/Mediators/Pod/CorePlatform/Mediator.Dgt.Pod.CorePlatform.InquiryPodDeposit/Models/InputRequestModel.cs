using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره شبا
        /// </summary>
        public string Iban { get; set; }
        /// <summary>
        /// شناسه کاربر
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// شماره حساب
        /// </summary>
        public string DepositNumber { get; set; }
        /// <summary>
        /// شماره کارت
        /// </summary>
        /// 
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;")]
        public string CardNumber { get; set; }
        /// <summary>
        /// شماره موبایل
        /// </summary>
        public string CellPhoneNumber { get; set; }
        /// <summary>
        /// کدملی
        /// </summary>
        public string PersonCode { get; set; }

        internal void ValidateOnPropertyExists()
        {
            var errorList = new List<ErrorItem>();
            if (CommonHelper.IsNullOrWhiteSpace(CellPhoneNumber) && CommonHelper.IsNullOrWhiteSpace(PersonCode) && CommonHelper.IsNullOrWhiteSpace(Iban) && CommonHelper.IsNullOrWhiteSpace(CardNumber) && CommonHelper.IsNullOrWhiteSpace(DepositNumber) && CommonHelper.IsNullOrWhiteSpace(UserId))
            {
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodes.AllInputsAreEmpty, ParamName = ConstVariables.InputRequestIban, ParamPath = ConstVariables.InputRequestIban, Values = null });
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodes.AllInputsAreEmpty, ParamName = ConstVariables.InputRequestUserId, ParamPath = ConstVariables.InputRequestUserId, Values = null });
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodes.AllInputsAreEmpty, ParamName = ConstVariables.InputRequestDepositNumber, ParamPath = ConstVariables.InputRequestDepositNumber, Values = null });
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodes.AllInputsAreEmpty, ParamName = ConstVariables.InputRequesCardNumber, ParamPath = ConstVariables.InputRequesCardNumber, Values = null });
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodes.AllInputsAreEmpty, ParamName = ConstVariables.InputRequestCellPhoneNumber, ParamPath = ConstVariables.InputRequestCellPhoneNumber, Values = null });
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodes.AllInputsAreEmpty, ParamName = ConstVariables.InputRequestPersonCode, ParamPath = ConstVariables.InputRequestPersonCode, Values = null });
            }
            if (errorList.Any())
                throw new MediatorException("AllInputRequestPropertiesAreNullOrEmpty", (int)RsCodes.WrongInputParameters , errorList);
        }
    }
}
