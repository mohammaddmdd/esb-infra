using Mediator.Ex.Pod.PodUploadFile.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.Pod.PodUploadFile.Models
{
    public class InputRequest
    {
        /// <summary>
        /// فایل
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string File { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FileName { get; set; }

        /// <summary>
        /// کد هش
        /// </summary>
        public string FolderHash { get; set; }

        /// <summary>
        /// مسیر آپلود فایل
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// اطلاعات همراه فایل
        /// </summary>
        public string UserMetadata { get; set; }

        /// <summary>
        /// توضیحات فایل
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// آرایه تگ‌های فایل
        /// </summary>
        public List<string> Tags { get; set; }

        /// <summary>
        /// اشتراک گذاری فایل بصورت عمومی
        /// </summary>
        public bool? IsPublic { get; set; }

        /// <summary>
        /// انجام فرآیند‌های بعد از آپلود
        /// </summary>
        public bool? PostProcess { get; set; }

        /// <summary>
        /// غیر قابل ملاحظه
        /// </summary>
        public bool? Unimportant { get; set; }

        /// <summary>
        /// کلید بارگذاری
        /// </summary>
        public string UploadKey { get; set; }

        /// <summary>
        /// مشخصه قرارداد نمایندگی
        /// </summary>
        public string DelegationHash { get; set; }

        /// <summary>
        /// مشخصه قرارداد نمایندگی
        /// </summary>
        public List<string> ZoneNames { get; set; }
        /// <summary>
        /// توکن احراز هویت در پاد
        /// </summary>
        public string Token { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItem>();
            string message = string.Empty;

            if (!File.IsBase64())
            {
                errorList.Add(new ErrorItemWithValue { Code = 1194, ParamName = "File", ParamPath = "File", Values = new List<object> { File } });
                message = "InvalidBase64File";
            }
            if (Token is null)
            {
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameter, ParamName = "Token", ParamPath = "Token", Values = null });
                message = "InvalidTokenValue";
            }
            else if (Token.Trim().Equals(string.Empty))
            {
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeTypes.RequiredParameterIsNotEntered, ParamName = "Token", ParamPath = "Token", Values = null });
                message = "InvalidTokenValue";
            }

            if (errorList.Any())
                throw new MediatorException(message, (int)RsCodeTypes.WrongInputParameter, errorList);
        }
    }
}
