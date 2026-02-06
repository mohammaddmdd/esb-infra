using Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Models.ResponseModels;

namespace Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Models.ResultModels
{
    public class ResultAccountInfo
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

        public string OwnerFirstName { get; set; }

        public string OwnerLastName { get; set; }




        public static ResultAccountInfo Create(ResponseAccountInfo data)
        {
            if (data == null)
                return null;

            return new ResultAccountInfo()
            {
                BusinessName = data.BusinessName,
                BusinessType = data.BusinessType,
                BusinessNationalCode = data.BusinessNationalCode,
                OwnerNationalCode = data.OwnerNationalCode,
                ShahabCode = data.ShahabCode,
                DepositNumber = data.DepositNumber,
                Number = data.Number,
                Iban = data.Sheba,
                OwnerFullName= null,
                OwnerShahabCode= null,
                OwnerFirstName= null,
                OwnerLastName= null
            };
        }
    }
}
