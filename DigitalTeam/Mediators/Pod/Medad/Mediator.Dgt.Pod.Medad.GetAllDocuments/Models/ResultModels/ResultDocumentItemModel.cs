using Mediator.Dgt.Pod.Medad.GetAllDocuments.Helpers;
using Mediator.Dgt.Pod.Medad.GetAllDocuments.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Medad.GetAllDocuments.Models.ResultModels
{
    public class ResultDocumentItem
    {
        public string Slug { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Type { get; set; }

        public string CustomId { get; set; }

        public string FinalOwnerAction { get; set; }

        public string ValidateDate { get; set; }

        public string CreatedDate { get; set; }

        public string UpdatedDate { get; set; }

        public string Status { get; set; }

        public ResultOwner Owner { get; set; }

        public string TemplateName { get; set; }

        public static ResultDocumentItem Create(ResponseItem data)
        {
            if (data == null)
                return null;

            return new ResultDocumentItem
            {
                CustomId = data.CustomId,
                Slug = data.Slug,
                Title = data.Title,
                Description = data.Description,
                Type = data.Type,
                Owner = ResultOwner.Create(data.Owner),
                CreatedDate = data.CreatedAt?.ToPersianDate(),
                UpdatedDate = data.UpdatedAt?.ToPersianDate(),
                ValidateDate = data.ValidateAt?.ToPersianDate(),
                FinalOwnerAction = data.FinalOwnerAction,
                Status = data.Status,
                TemplateName = data.TemplateName
            };
        }
    }
}
