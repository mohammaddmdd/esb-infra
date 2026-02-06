using Mediator.Dgt.Pod.Medad.GetAllDocuments.Models.ResponseModels;
using Mediator.Dgt.Pod.Medad.GetAllDocuments.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.Medad.GetAllDocuments.Models
{
    public class ResultData
    {

        public string ReferenceNumber { get; set; }

        public long? Total { get; set; }

        public long? CurrentPage { get; set; }

        public long? TotalPages { get; set; }

        public long? NextPage { get; set; }

        public long? PreviousPage { get; set; }

        public List<ResultDocumentItem> Documents { get; set; }


        public static ResultData Create(ResponseData responseModel , string referenceNumber, ILogger logger)
        {
            if (responseModel == null)
                return null;

            var response = new ResultData
            {
                CurrentPage = responseModel.CurrentPage,
                ReferenceNumber = referenceNumber,
                Total = responseModel.Total,
                TotalPages = responseModel.TotalPages,
                NextPage = responseModel.NextPage,
                PreviousPage = responseModel.PreviousPage,
                Documents = responseModel.Items?.Select(x => ResultDocumentItem.Create(x)).ToList()
            };

            return response;
        }



    }
}
