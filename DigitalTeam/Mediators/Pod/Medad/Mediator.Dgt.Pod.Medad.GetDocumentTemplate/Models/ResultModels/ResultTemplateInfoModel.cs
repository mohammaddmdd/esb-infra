using Mediator.Dgt.Pod.Medad.GetDocumentTemplate.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Medad.GetDocumentTemplate.Models.ResultModels
{
    public class ResultTemplateInfo
    {
        public long? TemplateId { get; set; }

        public string TemplateName { get; set; }

        public string TemplateUniqueName { get; set; }

        public static ResultTemplateInfo Create(ResponseTemplateInfo data)
        {
            if (data == null)
                return null;

            return new ResultTemplateInfo
            {
                TemplateId = data.Id,
                TemplateName = data.Name,
                TemplateUniqueName = data.TemplateName
            };
        }
    }
}