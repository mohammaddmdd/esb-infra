using Mediator.Ex.In.Pod.GetPublicKey.SmsByQueue.Result.Helpers;
using Mediator.Ex.In.Pod.GetPublicKey.SmsByQueue.Result.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.In.Pod.GetPublicKey.SmsByQueue.Result.Models
{
    public class InputRequest
    {
        [Description("لیست شناسه ها")]
        [JsonProperty(Required = Required.Always)]
        public List<string> Identities { get; set; }

        [Description("نوع شناسه ها")]
        [JsonProperty(Required = Required.Always)]
        public int IdentityType { get; set; }

        [Description("شناسه کلید")]
        public string KeyId { get; set; }

        [Description("کلید عمومی کاربر")]
        public string PublicKey { get; set; }

        internal void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (!Identities.Any())
                errorList.Add(CommonHelper.GetErrorItem(1313, "UserIdentities", Identities));

            if (errorList.Any())
                throw new MediatorException("InvalidRequest", 1038, errorList);
        }
    }

    public class InputRequestInternal
    {
        public bool IsSuccess { get; set; }

        public List<InternalResultData> ResultData { get; set; }
    }
}
