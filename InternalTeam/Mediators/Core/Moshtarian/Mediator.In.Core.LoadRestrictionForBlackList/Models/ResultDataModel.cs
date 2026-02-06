namespace Mediator.In.Core.LoadRestrictionForBlackList.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }
        public static ResultDataModel Set(BlackListRestrictionGeneralVO responseModel)
        {
            if (responseModel == null || responseModel.BlackListRestrictionDetailVOS == null || responseModel.BlackListRestrictionDetailVOS.BlackListRestrictionDetailVO == null)
            {
                return null;
            }
            return new ResultDataModel()
            {
                Result = responseModel.BlackListRestrictionDetailVOS.BlackListRestrictionDetailVO.Select(b => new Result
                {
                    Code = b.Code,
                    SubSystemValue = b.SubSystemValue,
                    Id = b.Id,
                    Name = b.Name
                }).ToList()
            };
        }
    }
    public class Result
    {
        public string Code { get; set; }
        public string SubSystemValue { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
    }
}
