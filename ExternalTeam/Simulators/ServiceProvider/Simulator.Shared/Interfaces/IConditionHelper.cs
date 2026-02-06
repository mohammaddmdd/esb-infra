using Microsoft.AspNetCore.Http;
using Simulator.Shared.Models.EntityModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IConditionHelper
    {
        Task<bool> EvaluateCondition(Condition condition, IHeaderDictionary headers, string contents, string queryString, List<string> exceptionHeaders = null);
    }
}