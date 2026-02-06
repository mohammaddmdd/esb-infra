using System.ComponentModel;

namespace Mediator.Ex.SamaCheque.EstelamChequeDetails.Models.SubModels
{
    public class PersonResponse

    {
        [Description("نام")]
        public string FirstName { get; set; }

        public string LastName { get; set; }

        [Description("کد ملی")]
        public string NationalId { get; set; }

        [Description("نوع شخص")]
        public int? PersonType { get; set; }
    }
}
