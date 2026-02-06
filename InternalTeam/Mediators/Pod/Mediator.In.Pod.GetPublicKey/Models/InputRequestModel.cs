using Mediator.In.Pod.GetPublicKey.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Pod.GetPublicKey.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public List<UserIdentityList> UserIdentityList { get; set; }

        /// <summary>
        /// تاریخ انقضا برحسب میلی ثانیه با دقت میلی ثانیه        
        /// </summary>
        public long? ExpireTime { get; set; }

        public void ValidateUserIdentityCount()
        {
            var errorList = new List<ErrorItemWithValue>();
            if (UserIdentityList.Count == 0 )
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodes.RequiredParameterIsNotEntered, ParamName = "UserIdentityList", ParamPath = "UserIdentityList", Values = null });

            if (errorList.Any())
                throw new MediatorException("UserIdentityListHasNoElement", (int)RsCodes.WrongInputParameters, errorList);
        }
    }


    public class UserIdentityList
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;WhiteList(NationalCode,PhoneNumber,UserName,Id)=>1038")]
        public string UserIdentityType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string UserIdentity { get; set; }


    }
}
