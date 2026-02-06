using System.Collections.Generic;

namespace Mediator.Ex.Samat.GetTraceCD.Result.Models.SubModels
{
    public class Errors
    {
        public List<Error> Error { get; set; }

    }
    public class Error
    {
        public string ErrorCd { get; set; }
        public string ErrorDsc { get; set; }
    }
}
