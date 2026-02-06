using Mediator.Dgt.Pod.Medad.GetAllDocuments.Models.ResponseModels;
using Mediator.Dgt.Pod.Medad.GetAllDocuments.Helpers;

namespace Mediator.Dgt.Pod.Medad.GetAllDocuments.Models.ResultModels
{
    public class ResultOwner
    {
        public string Slug { get; set; }

        public string SsoId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Nickname { get; set; }

        public string Name { get; set; }

        public string Username { get; set; }

        public string CreatedDate { get; set; }

        public string UpdatedDate { get; set; }

        public string ArchivedDate { get; set; }

        public static ResultOwner Create(ResponseOwner data)
        {
            if (data == null)
                return null;

            return new ResultOwner
            {
                Slug = data.Slug,
                SsoId = data.SsoId,
                FirstName = data.FirstName,
                LastName = data.LastName,
                Name = data.Name,
                Username = data.Username,
                Nickname = data.Nickname,
                CreatedDate = data.CreatedAt?.ToPersianDate(),
                ArchivedDate = data.ArchivedAt?.ToPersianDate(),
                UpdatedDate = data.UpdatedAt?.ToPersianDate()

            };
        }


    }
}
