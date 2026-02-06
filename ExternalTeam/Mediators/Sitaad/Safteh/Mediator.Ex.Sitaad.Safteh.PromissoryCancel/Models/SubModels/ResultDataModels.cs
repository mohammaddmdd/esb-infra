using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryCancel.Models
{
    public class ResultData
    {
        public string RequestId { get; set; }
        
        public string UnSignedPdf { get; set; }
        
        public string Message { get; set; }
       
        public object RequestDTO { get; set; }

        public static ResultData Create(Info info)
        {
            if (info is null)
                return null;

            return new ResultData
            {
                RequestId = info.RequestId,
                UnSignedPdf = info.UnSignedPdf,
                Message = info.Message,
                RequestDTO = info.RequestDTO
            };
        }
    }
}
