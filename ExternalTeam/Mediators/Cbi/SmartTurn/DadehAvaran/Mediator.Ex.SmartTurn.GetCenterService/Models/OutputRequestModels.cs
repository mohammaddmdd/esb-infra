using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.SmartTurn.GetCenterService.Models
{
    public class OutputRequest
    {
        public string centerId { get; set; }

        public long? pageIndex { get; set; }

        public long? pageSize { get; set; }

        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var outputDictionary = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.CenterId))
                outputDictionary.Add(nameof(centerId), inputRequest.CenterId);

            if (inputRequest.PageIndex != null)
                outputDictionary.Add(nameof(pageIndex), inputRequest.PageIndex.ToSafeString());

            if (inputRequest.PageSize != null)
                outputDictionary.Add(nameof(pageSize), inputRequest.PageSize.ToSafeString());

            return outputDictionary;
        }
    }
}
