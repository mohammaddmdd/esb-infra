using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.ValidateTopicService.Models
{
    public class ResultDataModel
    {
        public string Id { get; set; }
        public string TopicCode { get; set; }
        public string Comment { get; set; }
        public string Type { get; set; }
        public string OpenableAccountnumberType { get; set; }
        public string UnderlineOrOverline { get; set; }
        public bool Active { get; set; }
        public string Level { get; set; }
        public string Group { get; set; }
        public string PermanentOrTemporary { get; set; }
        public string FlowKeepingStyle { get; set; }
        public bool NotLockedAccount { get; set; }
        public string BankBookId { get; set; }
        public string ParentTopicId { get; set; }
        public string OppositeTopicId { get; set; }
        public string EquivalentTopicCode { get; set; }

        public static ResultDataModel Create(ValidateTopicResponseVO responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Id = responseModel.Id,
                TopicCode = responseModel.TopicCode,
                Comment = responseModel.Comment,
                Type = responseModel.Type,
                OpenableAccountnumberType = responseModel.OpenableAccountnumberType,
                UnderlineOrOverline = responseModel.UnderlineOrOverline,
                Active = responseModel.Active.ToSafeBool(),
                Level = responseModel.Level,
                Group = responseModel.Group,
                PermanentOrTemporary = responseModel.PermanentOrTemporary,
                FlowKeepingStyle = responseModel.FlowKeepingStyle,
                NotLockedAccount = responseModel.NotLockedAccount.ToSafeBool(),
                BankBookId = responseModel.BankBookId,
                ParentTopicId = responseModel.ParentTopicId,
                OppositeTopicId = responseModel.OppositeTopicId,
                EquivalentTopicCode = responseModel.EquivalentTopicCode
            };
        }
    }
}