using Mediator.In.Insurance.GetCodeShenasehPardakht.Request.Models;
using System.Collections.Generic;
using Xunit;

namespace MediatorTests.Public.Insurance.GetCodeShenasehPardakht
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                     AddEmptyModel(),
                     AddEmptyStartDate(),
                     AddNotDateFormatStartDate(),
                     AddEmptyEndDate(),
                     AddNotDateFormatEndDate(),
                     AddEmptyCommitmentAmount(),
                     AddNonNumericCommitmentAmount(),
                     AddEmptyUsageCode(),
                     AddEmptyInsuranceUnitId(),
                     AddNonNumericInsuranceUnitId(),
                     AddEmptyDriversList(),
                     AddEmptyDriversListMainPerson(),
                     AddEmptyDriversListOwner(),
                     AddEmptyDriversListBirthDate(),
                     AddEmptyDriversListNationality(),
                     AddNonNumricDriversListNationality(),
                     AddNonNumricDriversListCity(),
                     AddEmptyDriversListLicenseCondition(),
                     AddEmptyDriversListLicenseExpirationId(),
                     AddEmptyDriversListIssueDate(),
                     AddEmptyDriversListFirstIssueDate(),
                     AddNonNumricDriversListLicenseCondition(),
                     AddNonNumricDriversListLicenseType(),
                     AddNonNumricDriversListLicenseNumber(),
                     AddNonNumricDriversListLicenseExpirationId(),
                     AddEmptyDriversListLicenseType(),
                     AddEmptyDriversListLicenseNumber(),
                     AddEmptyDriversListNationalCode(),
                     AddNonNumericDriversListNationalCode(),
                     AddEmptyDriversListCity(),
                     AddEmptyContarctList(),
                     AddEmptyContarctListRealCustomer(),
                     AddNonNumricContarctListRealCustomer(),
                     AddEmptyContarctListMainPerson(),
                     AddEmptyContarctListNationalCode(),
                     AddEmptyContarctListNationality(),
                     AddNonNumricContarctListNationalCode(),
                     AddNonNumricContarctListNationality(),
                     AddEmptyContarctListBirthDate(),
                     AddEmptyAddressMobileNumber(),
                     AddEmptyAddressNeshani(),
                     AddEmptyAddressPostalCode(),
                     AddEmptyAddressCityID(),
                     AddEmptyVehicleTypeId(),
                     AddEmptyVehicleColorId(),
                     AddEmptyVehiclePlaqueType(),
                     AddEmptyVehiclePleaqueSerialId(),
                     AddNonNumricVehicleTypeId(),
                     AddNonNumricVehicleColorId(),
                     AddNonNumricVehiclePlaqueType(),
                     AddNonNumricVehiclePleaqueSerialId(),
             };
                return data;
            }
        }
        private static RequestModel AddEmptyModel()
        {
            return new RequestModel
            {
            };
        }
        private static RequestModel AddEmptyStartDate()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNotDateFormatStartDate()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyEndDate()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNotDateFormatEndDate()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyCommitmentAmount()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumericCommitmentAmount()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "a",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyUsageCode()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyInsuranceUnitId()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumericInsuranceUnitId()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "a",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyDriversList()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyDriversListMainPerson()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyDriversListOwner()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyDriversListBirthDate()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyDriversListNationalCode()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumericDriversListNationalCode()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "a",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyDriversListLicenseNumber()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "a",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyDriversListLicenseType()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyDriversListIssueDate()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyDriversListFirstIssueDate()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumricDriversListLicenseCondition()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "a",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumricDriversListLicenseType()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "a",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumricDriversListLicenseExpirationId()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "a",
                          Nationality = "29",
                          City = "701", 
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumricDriversListLicenseNumber()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "a",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyDriversListLicenseCondition()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyDriversListLicenseExpirationId()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyDriversListNationality()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyDriversListCity()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumricDriversListNationality()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "a",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumricDriversListCity()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "a",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyContarctList()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyContarctListRealCustomer()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumricContarctListRealCustomer()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                      
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "a",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyContarctListMainPerson()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyContarctListNationalCode()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumricContarctListNationalCode()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "a",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyContarctListNationality()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumricContarctListNationality()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "a",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyContarctListBirthDate()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyAddressMobileNumber()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyAddressNeshani()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyAddressPostalCode()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyAddressCityID()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = ""
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyVehicleTypeId()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyVehicleColorId()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyVehiclePlaqueType()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddEmptyVehiclePleaqueSerialId()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumricVehicleTypeId()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "a",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumricVehicleColorId()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "a",
                    PlaqueType = "1",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumricVehiclePlaqueType()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "a",
                    PleaqueSerialId = "1",
                    ManufactoringCountry = 1
                },
            };
        }
        private static RequestModel AddNonNumricVehiclePleaqueSerialId()
        {
            return new RequestModel
            {
                UniqueCode = "123",
                StartDate = "1401/09/15 06:00:00:000",
                EndDate = "1401/09/15 06:00:00:000",
                CommitmentAmount = "160000000",
                UsageCode = "1",
                InsuranceUnitId = "4849",
                Driver = 
                      new Driver {
                          MainPerson = true,
                          Owner = false,
                          BirthDate = "1373/09/30 10:00:00:000",
                          NationalCode = "2063470782",
                          LicenseNumber = "9856312547",
                          LicenseType = "2",
                          IssueDate = "1373/09/30 10:00:00:000",
                          FirstIssueDate = "1373/09/30 10:00:00:000",
                          LicenseCondition = "3",
                          LicenseExpirationId = "3",
                          Nationality = "29",
                          City = "701",
                  },
                Contarct = 
                new Contarct{
                      RealCustomer = "0",
                      MainPerson = false,
                      NationalCode = "2063470782",
                      Nationality = "29",
                      BirthDate = "1373/09/30 10:00:00:000",
                  },
                ContactDetails = new ContactDetails
                {
                    MobileNumber = "09354606986",
                    Address = "ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17",
                    PostalCode = "3193647975",
                    CityID = "701"
                },
                Vehicle = new Vehicle
                {
                    TypeId = "158",
                    ColorId = "21",
                    PlaqueType = "1",
                    PleaqueSerialId = "a",
                    ManufactoringCountry = 1
                },
            };
        }
    }
}