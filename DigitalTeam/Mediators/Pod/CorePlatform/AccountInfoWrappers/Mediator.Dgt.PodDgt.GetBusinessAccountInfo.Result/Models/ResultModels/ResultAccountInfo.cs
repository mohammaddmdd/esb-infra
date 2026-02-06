using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Result.Models.ResultModels
{
    public  class ResultAccountInfo
    {
        public string BusinessName { get; set; }

        public string BusinessType { get; set; }

        public string BusinessNationalCode { get; set; }

        public string OwnerNationalCode { get; set; }

        public string ShahabCode { get; set; }

        public string DepositNumber { get; set; }

        public string Number { get; set; }

        public string Iban { get; set; }

        public string OwnerShahabCode { get; set; }

        public string OwnerFullName { get; set; }

        public string OwnerFirstName{ get; set; }

        public string OwnerLastName { get; set; }


    }
}
