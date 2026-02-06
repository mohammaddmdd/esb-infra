using Mediator.Ex.In.BusinessAccount.Result.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.In.BusinessAccount.Result.Models
{
    public class Result
    {
        public bool ReturnValue { get; set; }
        public bool HasError { get; set; }
        public List<Error> Errors { get; set; } = new List<Error>();

        internal static Result Set(bool resturnValue, bool hasError)
        {
            return new Result()
            {
                ReturnValue = resturnValue,
                HasError = hasError,
            };
        }
    }
}
