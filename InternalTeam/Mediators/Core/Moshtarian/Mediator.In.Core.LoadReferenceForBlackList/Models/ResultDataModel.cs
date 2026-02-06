namespace Mediator.In.Core.LoadReferenceForBlackList.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }
        public static ResultDataModel Set(CustomerBasicInfoResultVO responseModel)
        {
            if (responseModel == null || responseModel.CustomerBasicInfoVOList == null || responseModel.CustomerBasicInfoVOList.CustomerBasicInfoVO == null)
            {
                return null;
            }
            return new ResultDataModel
            {
                Result = responseModel.CustomerBasicInfoVOList.CustomerBasicInfoVO.Select(x => new Result
                {
                    Name = x.Name,
                    Id = x.Id
                }).ToList()
            };
        }
    }
    public class Result
    {
        public string Id { get; set; }

        public string Name { get; set; }
    }
}
