using Mediator.Dgt.Pod.PodSpace.PodDownloadFile.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.PodSpace.PodDownloadFile.Models
{
    public class InputRequest
    {
        /// <summary>
        /// دانلود از طریق گروه کاربری
        /// </summary>
        public bool? CheckUserGroupAccess { get; set; }

        /// <summary>
        ///  هش فایل 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Hash { get; set; }

        /// <summary>
        ///  رمز فایل
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        ///  توکن احراز هویت در پاد
        /// </summary>
        public string Token { get; set; }

        public void ValidateToken()
        {
            var errorList = new List<ErrorItem>();
            
            if (Token is null)
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = "Token", ParamPath = "Token", Values = null });

            else if(Token.Trim().Equals(string.Empty))
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeTypes.RequiredParameterIsNotEntered, ParamName = "Token", ParamPath = "Token", Values = null });

            if (errorList.Any())
                throw new MediatorException("InvalidTokenValue", (int)RsCodeTypes.WrongInputParameters, errorList);
        }
    }
}
