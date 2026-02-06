using Simulator.Shared.Enums;
using Simulator.Shared.Models;
using Simulator.Shared.Models.EntityModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface ITemplateRepository
    {
        Task<DbResult<List<Template>>> GetTemplates(int areaId);
        Task<DbResult<bool>> UpSert(Template template, long userId, int areaId, Role role);
    }
}
