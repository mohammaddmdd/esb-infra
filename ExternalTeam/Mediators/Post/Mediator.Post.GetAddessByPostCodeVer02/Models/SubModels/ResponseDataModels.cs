using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace Mediator.Post.GetAddessByPostCodeVer02.Models.SubModels
{
    public class ResponseData
    {
        public string Postcode { get; set; }
        public long ClientRowID { get; set; }
        public bool Succ { get; set; }
        public object Result { get; set; }
        public List<ResponseError> Errors { get; set; }        
    }

    public class ResponseError
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
