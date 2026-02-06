using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Post.AccuratePosition.Models.SubModels
{
    public class Data
    {
        public int? ClientRowID { get; set; }

        public string Postcode { get; set; }

        public bool? Succ { get; set; }

        public long? TraceID { get; set; }

        public ResponseResult Result { get; set; }

        public List<ResponseError> Errors { get; set; }

        public static Data CreateResult(InputPostCode inputRequest,Message message)
        {
            if (inputRequest == null || message == null)
                return null;

            return new Data()
            {
                ClientRowID = inputRequest.ClientRowID,
                Postcode = inputRequest.PostCode,
                Succ = false,
                Errors = new List<ResponseError>()
                {
                     new ResponseError()
                     {
                          ErrorCode = message.RsCode,
                          ErrorMessage = message.FaMessage
                     }
                }
            };            
        }
    }    
}
