using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Helpers;
using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResultModels
{
    public class ResultBusinessDocument
    {

        public long? Id { get; set; }

        public string Name { get; set; }

        public string Url { get; set; }

        public ResultRequester Registrar { get; set; }

        public string RegistrationDate { get; set; }

        public bool? Deleted { get; set; }

        public static ResultBusinessDocument Create(ResponseBusinessDocument data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultBusinessDocument()
            {
                Id = data.Id,
                Name = data.Name,
                Registrar = ResultRequester.Create(data.Registrar),
                RegistrationDate = data.RegistrationDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate(),
                Url = data.Url,
                Deleted = data.Deleted
            };
        }

    }
}
