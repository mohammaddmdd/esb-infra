using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResultModels
{
    public class ResultUploader
    {
        public string UserName { get; set; }

        public string Name { get; set; }

        public long? SsoId { get; set; }

        public string Avatar { get; set; }

        public long? PersonalNumber { get; set; }

        public List<string> Roles { get; set; }

        public static ResultUploader Create(ResponseUploader data)
        {
            if (data == null)
                return null;

            return new ResultUploader()
            {
                Avatar = data.Avatar,
                Name = data.Name,
                SsoId = data.SsoId,
                UserName = data.Username,
                Roles = data.Roles,
                PersonalNumber = data.PersonalNumber
            };
        }
    }
}