using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Insurance.GetCodeShenasehPardakht.Request.Models
{
    internal class MainServiceRequestModel
    {
        public string UniqueCode { get; set; }
        public string BirthDate { get; set; }
        public string NationalId { get; set; }
        public long StartDate { get; set; } 
        public long EndDate { get; set; }
        public int? AgreementCommitments { get; set; }
        public List<int> IssuancePlanList { get; set; }
        public int InsuranceUnitId { get; set; }
        public int? MarketerId { get; set; }
        public DriversForMainService Driver { get; set; }
        public ContarctForMainService Contarct { get; set; }
        public ContactDetailsForMainService ContactDetails { get; set; } 
        public VehicleForMainService Vehicle { get; set; }
        public LastInsuranceCompanyForMainService LastInsuranceCompany { get; set; } 

        public int InsuranceType { get; set; } 
        public int LastInsuranceDriverDiscountYears { get; set; }
        public int LastInsuranceDiscountYears { get; set; }
        public int LastInsuranceDriverDiscountPercent { get; set; } 
        public int LastInsuranceDiscountPercent { get; set; }
        public int LastInsuranceDriverDamageStatus { get; set; }
        public int LastInsuranceDamageStatus { get; set; } 
        public int DiscountQualify { get; set; } 
        public long PreviousInsuranceEndDate { get; set; }
        public decimal CommitmentAmount { get; set; }
        public decimal LifeCommitmentAmount { get; set; }
        public decimal DriverCommitmentAmount { get; set; }
        public int? UsageCode { get; set; }
    }
    public class DriversForMainService
    {
        public bool MainPerson { get; set; }
        public bool Insurer { get; set; }
        public bool Payer { get; set; } 
        public int RealCustomer { get; set; } 
        public int TypeOfContract { get; set; } 
        public bool Owner { get; set; } 
        public long BirthDate { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalCode { get; set; }
        public int Sex { get; set; }
        public int? Married { get; set; }
        public int? Degree { get; set; }
        public int LicenseType { get; set; }
        public string LicenseNumber { get; set; }
        public int LicenseCondition { get; set; }
        public long IssueDate { get; set; } 
        public long FirstIssueDate { get; set; }
        public int LicenseExpirationId { get; set; }
        public int Nationality { get; set; }
        public int City { get; set; } 
    }
    public class ContarctForMainService
    {
        public int RealCustomer { get; set; }
        public bool Insurer { get; set; }
        public bool Payer { get; set; }
        public bool MainPerson { get; set; }
        public int TypeOfContract { get; set; }
        public string NationalId { get; set; }
        public string NationalCode { get; set; } 
        public string FirstName { get; set; }
        public string LastName { get; set; } 
        public int Sex { get; set; }
        public long BirthDate { get; set; }
        public int Nationality { get; set; }
        public int? Married { get; set; }
        public int? Degree { get; set; } 
    }
    public class ContactDetailsForMainService
    {
        public string PostalCode { get; set; }
        public string MobileNumber { get; set; }
        public string TelephonenNumber { get; set; }
        public string Address { get; set; }
        public string CityID { get; set; }
    }
    public class VehicleForMainService
    {
        public int ZeroKilometer { get; set; }
        public int TypeId { get; set; }
        public int ColorId { get; set; }
        public int? TruckId { get; set; }
        public int ManfactoringCalenderType { get; set; }
        public int ProduceDate { get; set; }
        public int PlaquePart1 { get; set; }
        public string PlaquePart2 { get; set; }
        public int PlaquePart3 { get; set; }
        public int PleaqueSerial { get; set; }
        public int PlaqueType { get; set; }
        public string ChassisNumber { get; set; }
        public string MotorNumber { get; set; }
        public string Vin { get; set; } 
        public int ManufactoringCountry { get; set; }
    }
    public class LastInsuranceCompanyForMainService
    {
        public int? LastInsuranceCompanyId { get; set; } 
        public long LastInsuranceExpireTime { get; set; }
        public string InsuranceNumber { get; set; }
    }
}
