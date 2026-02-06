using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.PodSpace.ShortLink.Models;
using Mediator.Dgt.Pod.PodSpace.ShortLink.Models.ResponseModels;
using Mediator.Dgt.Pod.PodSpace.ShortLink.Models.ResultModels;
using Mediator.Dgt.Pod.PodSpace.ShortLink.Shared;
using ConstVariables = Digital.Test.Unit.Mediators.Pod.PodSpace.ShortLink.Shared.ConstVariables;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.ShortLink.Builders.ResultModelBuilder
{

    public class ResultDataModelBuilder
    {
        public Result CreateSuccessful(Response response)
        {
            return new Result
            {
                IsSuccess = true,
                RsCode = (int)RsCodeTypes.SuccessResult,
                ErrorList = null,
                Message = RandomGenerator.StringMaker.GetNumeric(5),
                ResultData = CreateResultInnerResult(response.Result)
            };
        }

        private static ResultData CreateResultInnerResult(ResponseResult data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                UrlOrContent = data.UrlOrContent,
                Hash = data.Hash,
                HashText = data.HashText,
                ExpireTime = data.ExpireTime.ToSafeStringDateTimeWithoutDefault(ConstVariables.DateTimeFormatInMilliseconds),
                CreateTime = data.CreateTime.ToSafeStringDateTimeWithoutDefault(ConstVariables.DateTimeFormatInMilliseconds),
                UserId = data.UserId,
                VisitCount = data.VisitCount,
                IsDeleted = data.IsDeleted,
                Tags = data.Tags,
                HashGeneratedMethod = data.HashGeneratedMethod,
                ShortenObjectKind = data.ShortenObjectKind,
                IsUrl = data.IsUrl,
            };
        }
    }

}
