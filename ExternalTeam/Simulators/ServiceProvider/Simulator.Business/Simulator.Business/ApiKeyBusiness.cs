using Simulator.Shared.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Simulator.Shared.Models.ViewModels;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Enums;
using Microsoft.AspNetCore.Http;
using Simulator.Shared.Extensions;

namespace Simulator.Business
{
    public class ApiKeyBusiness : IApiKeyBusiness
    {
        private readonly IApiKeyRepository _apiKeyRepository;

        public ApiKeyBusiness(IApiKeyRepository apiKeyRepository)
        {
            _apiKeyRepository = apiKeyRepository;
        }

        public async Task<ApiResult<ApiKeyModels.Index>> GetApiKey(long id, Role role, int ApiKeyId)
        {
            var result = await _apiKeyRepository.GetApiKey(id, role, ApiKeyId);
            if (result.IsSuccess)
                return await ApiResultSuccess<ApiKeyModels.Index>.Create(result.ResultData.ToIndex());
            return await ApiResultFailed<ApiKeyModels.Index>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<ApiKey>).FailureType);
        }

        public async Task<ApiResult<IEnumerable<ApiKeyModels.Index>>> GetApiKeys(HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();

            var result = await _apiKeyRepository.GetApiKeys(role, areaId);
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<ApiKeyModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());
            return await ApiResultFailed<IEnumerable<ApiKeyModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<ApiKey>>).FailureType);
        }

        public async Task<ApiResult<IEnumerable<ApiKeyModels.Index>>> GetApiKeysByAreaId(int areaId, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var currentUserAreaId = request.GetClaimUserArea();

            var result = await _apiKeyRepository.GetApiKeysByAreaId(areaId, role, currentUserAreaId);
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<ApiKeyModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());
            return await ApiResultFailed<IEnumerable<ApiKeyModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<ApiKey>>).FailureType);
        }

        public async Task<ApiResult<bool>> UpSertApiKey(List<ApiKeyModels.UpSert> ApiKeys)
        {
            var dbApiKeys = ApiKeys.Select(m => m.ToDb()).ToList();

            var result = await _apiKeyRepository.UpSertApiKey(dbApiKeys);
            if (result.IsSuccess)
                return await ApiResultSuccess<bool>.Create(true);
            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);
        }

        public async Task<ApiResult<IEnumerable<ApiKeyModels.Index>>> GetApiKeys(long id, Role role, int areaId)
        {
            var result = await _apiKeyRepository.GetApiKeys(role, areaId);
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<ApiKeyModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());
            return await ApiResultFailed<IEnumerable<ApiKeyModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<ApiKey>>).FailureType);
        }

        public async Task<ApiResult<bool>> DeleteApiKey(long id, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();

            var result = await _apiKeyRepository.DeleteApiKey(id, role, areaId);
            if (result.IsSuccess)
            {
                return await ApiResultSuccess<bool>.Create(true);
            }
            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);
        }
    }
}
