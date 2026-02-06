using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using System;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IRegexRollService
    {
        Task<List<RegexRoll>> GetRegexRollListAsync();
        Task<RegexRoll> GetRegexRollWithDetailsAsync(Guid regexRollId);
        Task AddRegexRollAsync(RegexRoll regexRoll);
        Task<List<RegexRoll>> StageCreationOfRegexRollsAsync(List<RegexRoll> regexRolls);
        Task<RegexRoll> UpdateRegexRollAsync(string name, Guid id, string description, string pattern);
        Task DeleteRegexRollAsync(Guid regexRollId);

    }
}