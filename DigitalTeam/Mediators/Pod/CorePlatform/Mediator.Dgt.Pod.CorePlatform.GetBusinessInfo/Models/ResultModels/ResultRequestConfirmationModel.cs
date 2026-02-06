using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Helpers;
using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResultModels
{
    public class ResultRequestConfirmation
    {
        public long? Id { get; set; }

        public string RequesterDescription { get; set; }

        public string ConfirmerDescription { get; set; }

        public ResulteBusinessSoft BusinessSoft { get; set; }

        public string Status { get; set; }

        public ResultOwner Confirmer { get; set; }

        public ResultRequester Requester { get; set; }

        public string RequestDate { get; set; }

        public string DetermineDate { get; set; }

        public List<ResultBusinessDocument> BusinessDocuments { get; set; }


        public static ResultRequestConfirmation Create(ResponseRequestConfirmation response, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultRequestConfirmation()
            {
                Id = response.Id,
                BusinessDocuments = response.BusinessDocumentServers?.Select(x => ResultBusinessDocument.Create(x,logger)).ToList(),
                BusinessSoft = ResulteBusinessSoft.Create(response.BusinessSoftServer),
                Confirmer = ResultOwner.Create(response.Confirmer),
                ConfirmerDescription = response.ConfirmerDescription,
                DetermineDate = response.DetermineDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate(),
                RequestDate = response.RequestDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate(),
                Requester = ResultRequester.Create(response.Requester),
                RequesterDescription = response.RequesterDescription,
                Status = response.Status

            };
        }


    }
}
