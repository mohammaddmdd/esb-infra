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
    public class AreaBusiness : IAreaBusiness
    {
        private readonly IAreaRepository _areaRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMemoryCacheManager _memoryCacheHelper;

        public AreaBusiness(IAreaRepository areaRepository,
        IUserRepository userRepository, IMemoryCacheManager memoryCacheHelper)
        {
            _areaRepository = areaRepository;
            _memoryCacheHelper = memoryCacheHelper;
            _userRepository = userRepository;
        }

        public async Task<ApiResult<AreaModels.Index>> GetArea(long id, Role role, int areaId)
        {
            var result = await _areaRepository.GetArea(id, role, areaId);
            if (result.IsSuccess)
                return await ApiResultSuccess<AreaModels.Index>.Create(result.ResultData.ToIndex());
            return await ApiResultFailed<AreaModels.Index>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<Area>).FailureType);
        }

        public async Task<ApiResult<IEnumerable<AreaModels.Index>>> GetAreas(HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var result = await _areaRepository.GetAreas(role);
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<AreaModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());
            return await ApiResultFailed<IEnumerable<AreaModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<Area>>).FailureType);
        }

        public async Task<ApiResult<IEnumerable<AreaModels.Index>>> GetAreaList(HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var result = await _areaRepository.GetAreaList(role,areaId);
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<AreaModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());
            return await ApiResultFailed<IEnumerable<AreaModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<Area>>).FailureType);
        }

        public async Task<ApiResult<bool>> UpSertArea(List<AreaModels.UpSert> Areas, string username, int areaId, Role role)
        {
            var dbAreas = Areas.Select(m => m.ToDb()).ToList();
            var user = await _userRepository.GetUser(username);
            if (user == null)
                return await ApiResultFailed<bool>.Create(user.Message, user.RsCode);

            var result = await _areaRepository.UpSertArea(dbAreas, user.ResultData.Id, areaId, role);
            if (result.IsSuccess)
                return await ApiResultSuccess<bool>.Create(true);
            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);
        }

        public async Task<ApiResult<IEnumerable<AreaModels.Index>>> GetAreas(long id, Role role, int areaId)
        {
            var result = await _areaRepository.GetAreas(id, role, areaId);
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<AreaModels.Index>>.Create(result.ResultData.Select(m => m.ToIndex()).ToList());
            return await ApiResultFailed<IEnumerable<AreaModels.Index>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<Area>>).FailureType);
        }
    }
}
