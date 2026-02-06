using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;
using System.Collections.Generic;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Shared;
namespace Mediator.Dgt.PodNotinou.GetProfileEvents.Models
{
    public class InputRequest
    {
        /// <summary>
        ///پارامتر صفحه­ بندی 
        /// </summary>
        public long? Offset { get; set; }

        /// <summary>
        ///اندازه خروجی
        /// </summary>
        public long? Size { get; set; }

        /// <summary>
        ///صاحب کسب و کار
        /// </summary>
        public bool? Owner { get; set; }

        /// <summary>
        ///شناسه اصلی کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        /// <summary>
        ///نوع شناسه اصلی کاربر	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryIdType { get; set; }

        /// <summary>
        ///شناسه ثانویه کاربر
        /// </summary>
        public string SecondaryId { get; set; }

        /// <summary>
        ///نوع شناسه ثانویه کاربر
        /// </summary>
        public string SecondaryIdType { get; set; }

        /// <summary>
        ///پروفایل‌های ثانویه به همراه پروفایل اصلی
        /// </summary>
        public bool? WithSecondaries { get; set; }

        internal void MaxSizeValidate(long maxSize)
        {
            var errorList = new List<ErrorItemWithValue>();

            if (Size > maxSize)
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeTypes.InvalidValue, ParamName = ConstVariables.ParamSize, ParamPath = ConstVariables.ParamSize, Values = null });

            if (errorList.Any())
                throw new MediatorException("InvalidSize", (int)RsCodeTypes.WrongInputParameters, errorList);
        }
    }
}
