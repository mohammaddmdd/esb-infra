using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.LoadMainMetadataCause.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel
            {
                Result = responseModel.MainMetaCauseTypeVOS?.MainMetaCauseTypeVO?.Select(x =>
                {
                    return new Result
                    {
                        Id = x.Id,
                        Code = x.Code,
                        Description = x.Description,
                        IsCentralBankDefined = x.IsCentralBankDefined.ToSafeBool()
                    };
                }).ToList()
            };
        }
    }

    public class Result
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public bool IsCentralBankDefined { get; set; }
    }
}