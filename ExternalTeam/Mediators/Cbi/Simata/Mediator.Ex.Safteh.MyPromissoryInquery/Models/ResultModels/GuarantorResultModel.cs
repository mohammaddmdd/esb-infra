using Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResponseModels;

namespace Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResultModels
{
    public class GuarantorResult
    {
        public string GuaranteeType { get; set; }

        public string GuaranteeNN { get; set; }

        public string GuaranteeSanaCode { get; set; }

        public long? GuaranteeCellphone { get; set; }

        public string GuaranteeFullName { get; set; }

        public string GuaranteeAccountNumber { get; set; }

        public string GuaranteeAddress { get; set; }

        public string NationalNumber { get; set; }

        public string Description { get; set; }

        public string CreationDate { get; set; }

        public string CreationTime { get; set; }

        public static GuarantorResult Set(GuarantorResponse guarantor)
        {
            if (guarantor == null)
                return null;

            return new GuarantorResult
            {
                GuaranteeType = guarantor.GuaranteeType,
                GuaranteeNN = guarantor.GuaranteeNN,
                GuaranteeSanaCode = guarantor.GuaranteeSanaCode,
                GuaranteeCellphone = guarantor.GuaranteeCellphone,
                GuaranteeFullName = guarantor.GuaranteeFullName,
                GuaranteeAccountNumber = guarantor.GuaranteeAccountNumber,
                GuaranteeAddress = guarantor.GuaranteeAddress,
                NationalNumber = guarantor.NationalNumber,
                Description = guarantor.Description,
                CreationDate = guarantor.CreationDate,
                CreationTime = guarantor.CreationTime
            };
        }
    }
}
