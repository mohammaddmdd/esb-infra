using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GetTopicInfo.Models
{
    public class Result
    {
        public string Code { get; set; }
        public string Comment { get; set; }
        public bool Convertable { get; set; }
        public string DefaultMaxAmount { get; set; }
        public string DefaultMinAmount { get; set; }
        public string Level { get; set; }
        public bool Opposite { get; set; }
        public string OppositeTopicCode { get; set; }
        public string OppositeTopicComment { get; set; }
        public string BranchCode { get; set; }
        public string GroupName { get; set; }
        public string TypeName { get; set; }
        public string UnderlineOrOverlineName { get; set; }
        public string OpenableAccountNumberName { get; set; }
        public string PermanentOrTemporaryName { get; set; }
        public string FlowKeepingStyleName { get; set; }
        public string ContentName { get; set; }
        public string BranchName { get; set; }
        public bool NotLockedAccount { get; set; }
    }
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel
            {
                Result = responseModel.ServiceVOList?.TopicResultVO?.Select(x =>
                {
                    return new Result
                    {
                        Code = x.Code,
                        Comment = x.Comment,
                        Convertable = x.Convertable.ToSafeBool(),
                        DefaultMaxAmount = x.DefaultMaxAmount,
                        DefaultMinAmount = x.DefaultMinAmount,
                        Level = x.Level,
                        Opposite = x.Opposite.ToSafeBool(),
                        OppositeTopicCode = x.OppositeTopicCode,
                        OppositeTopicComment = x.OppositeTopicComment,
                        BranchCode = x.BranchCode,
                        GroupName = x.GroupName,
                        TypeName = x.TypeName,
                        UnderlineOrOverlineName = x.UnderlineOrOverlineName,
                        OpenableAccountNumberName = x.OpenableAccountNumberName,
                        PermanentOrTemporaryName = x.PermanentOrTemporaryName,
                        FlowKeepingStyleName = x.FlowKeepingStyleName,
                        ContentName = x.ContentName,
                        BranchName = x.BranchName,
                        NotLockedAccount = x.NotLockedAccount.ToSafeBool()
                    };
                }).ToList()
            };
        }
    }
}


