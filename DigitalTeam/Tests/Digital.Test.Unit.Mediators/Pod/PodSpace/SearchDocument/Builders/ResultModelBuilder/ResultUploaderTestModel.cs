using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.SearchDocument.Builders.ResultModelBuilder
{
    public class ResultUploaderTest
    {
        public string UserName { get; set; }

        public string Name { get; set; }

        public long? SsoId { get; set; }

        public string Avatar { get; set; }

        public long? PersonalNumber { get; set; }

        public List<string> Roles { get; set; }

        public static ResultUploaderTest Create(ResponseUploader data)
        {
            return new ResultUploaderTest()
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