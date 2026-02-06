using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResultModels
{   
    public class ContactTypeSrvResult
    {
        public long? Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public long? OwnerId { get; set; }

        public string CreationDate { get; set; }

        public long? UserId { get; set; }

        public string Access { get; set; }

        public bool? Cancelable { get; set; }

        public List<string> Scopes { get; set; }

        public static ContactTypeSrvResult Set(ContactTypeSrv response)
        {
            if (response == null)
                return null;

            return new ContactTypeSrvResult
            {
                Id = response.Id,
                Code = response.Code,
                Name = response.Name,
                OwnerId = response.OwnerId,
                CreationDate = response.CreationDate,
                UserId = response.UserId,
                Access = response.Access,
                Cancelable = response.Cancelable,
                Scopes = response.Scopes
            };
        }
    }
}
