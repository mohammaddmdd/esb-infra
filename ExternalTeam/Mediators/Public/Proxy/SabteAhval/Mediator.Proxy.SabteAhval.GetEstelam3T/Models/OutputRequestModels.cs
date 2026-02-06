namespace Mediator.Proxy.SabteAhval.GetEstelam3T.Models
{
    public class OutputRequest
    {
        public string Nin { get; set; }

        public string Name { get; set; }

        public string Family { get; set; }

        public string FatherName { get; set; }

        public string ShenasnameSeri { get; set; }

        public string ShenasnameNo { get; set; }

        public string ShenasnameSerial { get; set; }

        public string BirthDate { get; set; }

        public string Gender { get; set; }

        public string OfficeCode { get; set; }

        public string BookNo { get; set; }

        public string BookRow { get; set; }

        public int? NameHasPerfix { get; set; }

        public int? NameHasPostfix { get; set; }

        public int? FamilyHasPerfix { get; set; }

        public int? FamilyHasPostfix { get; set; }

        public string DateHasPostfix { get; set; }

        public int? DeathStatus { get; set; } 

        public string CardSerial { get; set; }

        public string ShenasnameIssueDate { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest()
            {
                Nin = inputRequest.NationalId,
                ShenasnameIssueDate = !string.IsNullOrWhiteSpace(inputRequest.ShenasnamehIssueDate) ? inputRequest.ShenasnamehIssueDate : string.Empty,                                                                           
                BirthDate = inputRequest.BirthDate,
                DeathStatus = inputRequest.DeathStatus,
                NameHasPerfix = inputRequest.NameHasPerfix,
                NameHasPostfix = inputRequest.NameHasPostfix,
                FamilyHasPerfix = inputRequest.FamilyHasPerfix,
                FamilyHasPostfix = inputRequest.FamilyHasPostfix,
                Name = !string.IsNullOrWhiteSpace(inputRequest.Name) ? inputRequest.Name : string.Empty,
                Family = !string.IsNullOrWhiteSpace(inputRequest.Family) ? inputRequest.Family : string.Empty,
                BookNo = !string.IsNullOrWhiteSpace(inputRequest.BookNo) ? inputRequest.BookNo : string.Empty,
                Gender = !string.IsNullOrWhiteSpace(inputRequest.Gender) ? inputRequest.Gender : string.Empty,
                BookRow = !string.IsNullOrWhiteSpace(inputRequest.BookRow) ? inputRequest.BookRow : string.Empty,
                FatherName = !string.IsNullOrWhiteSpace(inputRequest.FatherName) ? inputRequest.FatherName : string.Empty,
                OfficeCode = !string.IsNullOrWhiteSpace(inputRequest.OfficeCode) ? inputRequest.OfficeCode : string.Empty,
                CardSerial = !string.IsNullOrWhiteSpace(inputRequest.CardSerial) ? inputRequest.CardSerial : string.Empty,
                ShenasnameNo = !string.IsNullOrWhiteSpace(inputRequest.ShenasnameNo) ? inputRequest.ShenasnameNo : string.Empty,
                ShenasnameSeri = !string.IsNullOrWhiteSpace(inputRequest.ShenasnameSeri) ? inputRequest.ShenasnameSeri : string.Empty,
                DateHasPostfix = !string.IsNullOrWhiteSpace(inputRequest.DateHasPostfix) ? inputRequest.DateHasPostfix : string.Empty,
                ShenasnameSerial = !string.IsNullOrWhiteSpace(inputRequest.ShenasnameSerial) ? inputRequest.ShenasnameSerial : string.Empty,
            };
        }
    }
}
