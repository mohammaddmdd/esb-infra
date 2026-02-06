using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.GetProviderOptions.Shared;
using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models;
using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResultModels;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GetProviderOptions.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccessful(Response response, ResponseInnerResult responseInnerResult)
        {
            return new ResultData
            {
                Count = response.Count,
                ReferenceNumber = response.ReferenceNumber,
                Ott = response.Ott,
                Result = CreateResultInnerResult(responseInnerResult)
            };
        }

        private static ResultInnerResult CreateResultInnerResult(ResponseInnerResult data)
        {
            if (data == null)
                return null;

            return new ResultInnerResult()
            {
                Options = data.Options?.Select(e => CreateResultOption(e)).ToList(),
                AvailableOptions = data.AvailableOptions?.Select(e => CreateResultAvailableOption(e)).ToList()
            };
        }

        private static ResultOption CreateResultOption(ResponseOption data)
        {
            if (data == null)
                return null;

            return new ResultOption()
            {
                Title = data.Title,
                OptionId = data.OptionId,
                From = data.From,
                To = data.To
            };
        }

        private static ResultAvailableOption CreateResultAvailableOption(ResponseAvailableOption data)
        {
            if (data == null)
                return null;

            return new ResultAvailableOption()
            {
                Date = data.Date,
                OptionIds = data.OptionIds,
                Deliveries = data.Deliveries.Select(e => CreateResultDelivery(e)).ToList()
            };
        }

        private static ResultDelivery CreateResultDelivery(ResponseDelivery data)
        {
            if (data == null)
                return null;

            return new ResultDelivery()
            {
                OptionId = data.OptionId,
                From = data.From.ConvertSecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                To = data.To.ConvertSecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                Date = data.Date
            };
        }
    }
}
