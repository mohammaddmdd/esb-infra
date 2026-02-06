using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.Medad.DocumentPreview.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public string File { get; set; }

       
        public static ResultData Create(Response responseModel, ILogger logger)
        {
            if (responseModel == null)
                return null;

            var response = new ResultData
            {
               
                ReferenceNumber = responseModel.ReferenceNumber,
               File = responseModel.Data?.File
            };

            return response;
        }



    }
}
