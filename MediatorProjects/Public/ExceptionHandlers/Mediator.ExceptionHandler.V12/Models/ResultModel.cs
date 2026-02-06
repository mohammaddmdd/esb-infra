using System.Collections.Generic;

namespace Mediator.ExceptionHandler.V12.Models
{
    public class Result
    {
        public bool ReturnValue { get; set; }
        public bool HasError { get; set; }
        public List<Error> Errors { get; set; }
    }
}
