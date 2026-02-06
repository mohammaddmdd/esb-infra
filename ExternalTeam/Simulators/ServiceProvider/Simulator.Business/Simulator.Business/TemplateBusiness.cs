using System.Linq;
using System.Threading.Tasks;
using Simulator.Shared.Models;
using Simulator.Shared.Helpers;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Extensions;
using Simulator.Shared.Models.ViewModels;
using Microsoft.Extensions.Configuration;
using Simulator.Shared.Models.EntityModels;

namespace Simulator.Business
{
    public class TemplateBusiness : ITemplateBusiness
    {
        private readonly IModuleApiRepository _moduleApiRepository;
        private readonly ITemplateRepository _templateRepository;
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCacheManager _memoryCacheHelper;
        public TemplateBusiness(ITemplateRepository templateRepository, IModuleApiRepository moduleApiRepository, IUserRepository userRepository, IConfiguration configuration, IMemoryCacheManager memoryCacheHelper)
        {
            _moduleApiRepository = moduleApiRepository;
            _templateRepository = templateRepository;
            _memoryCacheHelper = memoryCacheHelper;
            _configuration = configuration;
            _userRepository = userRepository;
        }
        public async Task<ApiResult<TemplateViewModels.Index>> GetTemplate(long moduleApiId, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var result = await _moduleApiRepository.GetModuleApiTemplate(moduleApiId, role, areaId);
            if (result.IsSuccess)
            {
                if (result.ResultData != null)
                    return await ApiResultSuccess<TemplateViewModels.Index>.Create(result.ResultData?.ToIndex());
                else
                    return await ApiResultSuccess<TemplateViewModels.Index>.Create(result.ResultData?.ToIndex());
            }

            return await ApiResultFailed<TemplateViewModels.Index>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<Template>).FailureType);
        }

        public async Task<ApiResult<List<TemplateViewModels.Index>>> GetTemplates(HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var result = await _templateRepository.GetTemplates(areaId);
            if (result.IsSuccess)
            {
                if (result.ResultData != null)
                    return await ApiResultSuccess<List<TemplateViewModels.Index>>.Create(result.ResultData?.Select(m => m.ToIndex()).ToList());
                else
                    return await ApiResultSuccess<List<TemplateViewModels.Index>>.Create(result.ResultData?.Select(m => m.ToIndex()).ToList());
            }

            return await ApiResultFailed<List<TemplateViewModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<List<Template>>).FailureType);
        }


        public async Task<ApiResult<bool>> UpSert(TemplateViewModels.UpSert template, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var username = request.GetClaimUsername();
            var user = await _userRepository.GetUser(username);
            if (user == null)
                return await ApiResultFailed<bool>.Create(user.Message, user.RsCode);
            var templateDb = template.ToDb();
            var result = await _templateRepository.UpSert(templateDb, user.ResultData.Id, areaId, role);
            if (result.IsSuccess)
            {
                if (_configuration.ToBool("UseCache"))
                {
                    await _memoryCacheHelper.DeleteSimulatedRequest($"{template.Name}");
                }
                return await ApiResultSuccess<bool>.Create(true);
            }
            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);
        }
    }
}
