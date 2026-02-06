using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResultModels
{
    public class ContactTypeSrv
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

        public static ContactTypeSrv Set(ResponseResultModels.ContactTypeSrv contactTypeSrv)
        {
            if (contactTypeSrv == null)
                return null;

            return new ContactTypeSrv()
            {
                Id = contactTypeSrv.Id,
                Name = contactTypeSrv.Name,
                UserId = contactTypeSrv.UserId,
                Access = contactTypeSrv.Access,
                Cancelable = contactTypeSrv.Cancelable,
                CreationDate = contactTypeSrv.CreationDate,
                Code = contactTypeSrv.Code,
                OwnerId = contactTypeSrv.OwnerId,
                Scopes = contactTypeSrv.Scopes
            };
        }
    }
}