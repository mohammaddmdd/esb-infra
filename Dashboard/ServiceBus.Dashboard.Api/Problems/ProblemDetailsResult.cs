using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Problems
{
    public class ProblemDetailsResult : ObjectResult
    {
        public ProblemDetailsResult(ProblemDetails problemDetails)
            : base(problemDetails)
        {
            StatusCode = problemDetails.Status;
            ContentTypes.Add("application/problem+json");
        }
    }
}