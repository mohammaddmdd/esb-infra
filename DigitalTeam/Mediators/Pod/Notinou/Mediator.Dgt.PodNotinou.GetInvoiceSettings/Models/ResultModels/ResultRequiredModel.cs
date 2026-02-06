using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Helpers;
using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels;
using Mediator.Dgt.PodNotinou.GetInvoiceSettings.Shared;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResultModels
{
    public class ResultRequired : ResultBaseVariable
    {
        public static ResultRequired Create(ResponseRequired data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultRequired()
            {
                DisplayName = data.DisplayName,
                EventId = data.EventId,
                EventName = data.EventName,
                Id = data.Id,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Name = data.Name,
                Operators = data.Operators?.Select(e => ResultOperator.Create(e, logger)).ToList(),
                Regex = data.Regex,
                Scope = data.Scope,
                SystemDefined = data.SystemDefined,
                TypeId = data.TypeId,
                TypeName = data.TypeName,
                TypePersianName = data.TypeName,
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger)
            };
        }
    }
}
