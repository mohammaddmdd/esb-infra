using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Cms.GetCardGroups
{
    public abstract class CmsResponse
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "message")]
        public string Message { get; set; }

        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }

        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }

        public abstract string ExtractResponse(Message message);
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class FailedResponseModel : CmsResponse
    {
        public override string ExtractResponse(Message message)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message,
            }.ToJson();
        }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardGroupListResponseVO")]
    public class CardGroupListResponseVO : CmsResponse
    {

        [XmlElement(ElementName = "cardGroupResponseVOs")]
        public CardGroupResponseVOs CardGroupResponseVOs { get; set; }

        public override string ExtractResponse(Message message)
        {
            var cmsResponseIsSuccess = message.RsCode == 1;
            if (cmsResponseIsSuccess)
                return ExtractSuccessResponse(message);

            return ExtractUnsuccessResponse(message);

        }

        #region private methods

        private string ExtractUnsuccessResponse(Message message)
        {
            return new
            {
                message.RsCode,
                IsSuccess = false,
                Message,
            }.ToJson();
        }

        private string ExtractSuccessResponse(Message message)
        {
            return new
            {
                message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = CardGroupResponseVOs.CardGroupResponseVO.Select(item => item.Extract())
            }.ToJson();
        }
        #endregion

    }

    [XmlRoot(ElementName = "cardGroupResponseVOs")]
    public class CardGroupResponseVOs
    {
        [XmlElement(ElementName = "com.fanap.cms.service.valueobjects.CardGroupResponseVO")]
        public List<CardGroupResponseVO> CardGroupResponseVO { get; set; }

    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardGroupResponseVO")]
    public class CardGroupResponseVO
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }

        [XmlElement(ElementName = "code")]
        public string Code { get; set; }

        [XmlElement(ElementName = "parentName")]
        public string ParentName { get; set; }

        [XmlElement(ElementName = "productTypeDesc")]
        public string ProductTypeDesc { get; set; }

        [XmlElement(ElementName = "isActive")]
        public bool IsActive { get; set; }

        public ResponseModel Extract()
        {
            return new ResponseModel
            {
                Code = Code,
                Name = Name,
                ParentName = ParentName,
                ProductTypeDesc = ProductTypeDesc,
                IsActive = IsActive,
            };
        }
    }
}
