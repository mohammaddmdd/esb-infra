using Mediator.In.Insurance.EstelamBadaneh.Models;
using Xunit;

namespace MediatorTests.Public.Insurance.EstelamBadaneh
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
                   AddEmptyInsuranceType(),
                   AddNonNumericInsuranceType(),
                   AddEmptyStartDate(),
                   AddNotDateFormatStartDate(),
                   AddEmptyEndDate(),
                   AddNotDateFormatEndDate(),
                   AddEmptyZeroKilometer(),
                   AddNonNumericZeroKilometer(),
                   AddNotDateFormatBuyDate(),
                   AddNotDateFormatDeliverDate(),
                   AddEmptyTypeId(),
                   AddNonNumericTypeId(),
                   AddEmptyUsedType(),
                   AddNoneNumericUsedType(),
                   AddNonNumericTruckId(),
                   AddEmptyPlaqueType(),
                   AddNonNumericPlaqueType(),
                   AddEmptyManufactoringCalenderType(),
                   AddNonNumericManufactoringCalenderType(),
                   AddEmptyManufactoringYear(),
                   AddNonNumericManufactoringYear(),
                   AddEmptyEquipmentValue(),
                   AddNonNumericEquipmentValue(),
                   AddEmptyVehicleValue(),
                   AddNonNumericVehicleValue(),
                   AddEmptyNonDamagedDiscount(),
                   AddNonNumericNonDamagedDiscount(),
                   AddEmptyMainCover(),
                   AddNonNumericMainCover(),
                   AddEmptyFeranchise(),
                   AddNonNumericFeranchise(),
                   AddNonNumericAggreementCode(),
                   AddEmptySupplementaryCoverage(),
                   AddEmptyNonDamagedDiscountOfSupplementary(),
                   AddNonNumericNonDamagedDiscountOfSupplementary(),
                   AddNonNumericSubjectOfDiscount(),
                   AddEmptySupplementaryCoverageId(),
                   AddNonNumericSupplementaryCoverageId(),
                   AddEmptyExtraEquipment(),
                   AddEmptyExtraEquipmentId(),
                   AddNonNumericExtraEquipmentId(),
                   AddEmptyValue(),
                   AddNonNumericValue(),
                   AddEmptyFabric(),
                   AddNonNumericFabric()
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
        private static RequestModel AddEmptyInsuranceType()
        {
            return new RequestModel
            {
                InsuranceType = "",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate ="1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "158",
                UsedType = "24",
                TruckId = "",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise ="1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() { 
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericInsuranceType()
        {
            return new RequestModel
            {
                InsuranceType = "a",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "158",
                UsedType = "24",
                TruckId = "",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyStartDate()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "158",
                UsedType = "24",
                TruckId = "",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNotDateFormatStartDate()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "4444/33/22",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "158",
                UsedType = "24",
                TruckId = "",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyEndDate()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "158",
                UsedType = "24",
                TruckId = "",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNotDateFormatEndDate()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "4444/22/33",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "158",
                UsedType = "24",
                TruckId = "",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyZeroKilometer()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "158",
                UsedType = "24",
                TruckId = "",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericZeroKilometer()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "a",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "158",
                UsedType = "24",
                TruckId = "",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNotDateFormatBuyDate()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "158",
                UsedType = "24",
                TruckId = "",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNotDateFormatDeliverDate()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30",
                TypeId = "158",
                UsedType = "24",
                TruckId = "",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyTypeId()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "",
                UsedType = "24",
                TruckId = "",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericTypeId()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "a",
                UsedType = "24",
                TruckId = "",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyUsedType()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "",
                TruckId = "",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNoneNumericUsedType()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "a",
                TruckId = "",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericTruckId()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "a",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyPlaqueType()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericPlaqueType()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "a",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyManufactoringCalenderType()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericManufactoringCalenderType()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "a",
                ManufactoringYear = "1400",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyManufactoringYear()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericManufactoringYear()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "a",
                Feranchise = "1",
                EquipmentValue = "0",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyEquipmentValue()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericEquipmentValue()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "a",
                VehicleValue = "3000000000",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyVehicleValue()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericVehicleValue()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "a",
                NonDamagedDiscount = "49935",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyNonDamagedDiscount()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericNonDamagedDiscount()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "a",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyMainCover()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericMainCover()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "a",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyFeranchise()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericFeranchise()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "a",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericAggreementCode()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "49935",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "a",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptySupplementaryCoverage()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {1324335 }
            };
        }
        private static RequestModel AddEmptyNonDamagedDiscountOfSupplementary()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericNonDamagedDiscountOfSupplementary()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "a",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericSubjectOfDiscount()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "3434",
                        SubjectOfDiscount = "a",
                        SupplementaryCoverageId = "32"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptySupplementaryCoverageId()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "3434",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = ""
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericSupplementaryCoverageId()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "3434",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "a"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "16",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyExtraEquipment()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "3434",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "1"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>(){},
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyExtraEquipmentId()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "3434",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "1"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericExtraEquipmentId()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "3434",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "1"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "a",
                         Value = "10000000",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyValue()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "3434",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "1"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "1",
                         Value = "",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericValue()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "3434",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "1"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "1",
                         Value = "a",
                         Description = "",
                         Fabric = "1"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddEmptyFabric()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "3434",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "1"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "1",
                         Value = "1",
                         Description = "",
                         Fabric = ""
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
        private static RequestModel AddNonNumericFabric()
        {
            return new RequestModel
            {
                InsuranceType = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                ZeroKilometer = "25",
                BuyDate = "1400/10/30 12:00:00:000",
                DeliverDate = "1400/10/30 12:00:00:000",
                TypeId = "1",
                UsedType = "11",
                TruckId = "1",
                PlaqueType = "1",
                ManufactoringCalenderType = "0",
                ManufactoringYear = "1399",
                Feranchise = "1",
                EquipmentValue = "1",
                VehicleValue = "1",
                NonDamagedDiscount = "123",
                MainCover = "1",
                SupplementaryCoverage = new System.Collections.Generic.List<SupplementaryCoverage>() {
                   new SupplementaryCoverage() {
                        NonDamagedDiscountOfSupplementary = "3434",
                        SubjectOfDiscount = "",
                        SupplementaryCoverageId = "1"
                }},
                ExtraEquipment = new System.Collections.Generic.List<ExtraEquipment>() {
                   new ExtraEquipment{
                         ExtraEquipmentId = "1",
                         Value = "1",
                         Description = "",
                         Fabric = "a"
                    }
                },
                AggreementCode = "",
                IssuancePlanList = new System.Collections.Generic.List<long>
                {10644586 }
            };
        }
    }
}
