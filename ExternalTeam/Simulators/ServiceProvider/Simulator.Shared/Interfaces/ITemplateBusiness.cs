using System.Threading.Tasks;
using Simulator.Shared.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Simulator.Shared.Models.ViewModels;

namespace Simulator.Shared.Interfaces
{
    public interface ITemplateBusiness
    {
        Task<ApiResult<TemplateViewModels.Index>> GetTemplate(long moduleApiId, HttpRequest request);
        Task<ApiResult<List<TemplateViewModels.Index>>> GetTemplates(HttpRequest request);
        Task<ApiResult<bool>> UpSert(TemplateViewModels.UpSert template, HttpRequest request);
    }
}
