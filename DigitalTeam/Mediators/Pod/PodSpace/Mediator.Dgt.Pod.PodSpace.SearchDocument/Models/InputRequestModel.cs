using Mediator.Dgt.Pod.PodSpace.SearchDocument.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه شعبه
        /// </summary>
        public long? BranchId { get; set; }

        /// <summary>
        /// نام شعبه
        /// </summary>
        public string BranchName { get; set; }

        /// <summary>
        /// فرمت فایل مورد نظر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FormType { get; set; }

        /// <summary>
        /// تاریخ فایل از
        /// </summary>
        public long? FromDate { get; set; }

        /// <summary>
        /// تاریخ فایل تا
        /// </summary>
        public long? ToDate { get; set; }

        /// <summary>
        /// تعداد خروجی
        /// </summary>
        public int? Size { get; set; }

        /// <summary>
        /// شروع لیست
        /// </summary>
        public int? Start { get; set; }

        /// <summary>
        /// شرط های جستجو
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public InputMetaQuery MetaQuery { get; set; }

        /// <summary>
        ///  توکن احراز هویت در پاد
        /// </summary>
        public string Token { get; set; }

        internal void SetSizeDefaultValue(int size)
        {
            Size ??= size;
        }

        internal void SetStartDefaultValue(int start)
        {
            Start ??= start;
        }

        public void ValidateToken()
        {
            var errorList = new List<ErrorItem>();

            if (Token is null)
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = "Token", ParamPath = "Token", Values = null });

            else if (Token.Trim().Equals(string.Empty))
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeTypes.RequiredParameterIsNotEntered, ParamName = "Token", ParamPath = "Token", Values = null });

            if (errorList.Any())
                throw new MediatorException("InvalidTokenValue", (int)RsCodeTypes.WrongInputParameters, errorList);
        }
    }
}