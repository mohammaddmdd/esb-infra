using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Helpers;
using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResultModels
{
    public class ResultLegalInfo
    {
        public long? Id { get; set; }

        public string DateEstablishing { get; set; }

        public static ResultLegalInfo Create(ResponseLegalInfo data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultLegalInfo()
            {
                Id = data.Id,
                DateEstablishing = data.DateEstablishing.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate()
            };
        }
    }
}
