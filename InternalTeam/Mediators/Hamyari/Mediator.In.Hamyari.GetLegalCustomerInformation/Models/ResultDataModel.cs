namespace Mediator.In.Hamyari.GetLegalCustomerInformation.Models
{
    public class ResultDataModel
    {

        public string State { get; set; }
        public string CreateTime { get; set; }
        public string StateTime { get; set; }
        public string Comment { get; set; }
        public string CommentForCustomer { get; set; }
        public string AgentBranchCode { get; set; }
        public string SerialNumber { get; set; }
        public string CreatorPanelType { get; set; }
        public ApproverSupervisorModel ApproverSupervisor { get; set; }
        public ApproverSupervisorModel Project { get; set; }
        public ApproverSupervisorModel Banker { get; set; }
        public ApproverSupervisorModel CreatorKanon { get; set; }
        public ApproverSupervisorModel CreatorHamyar { get; set; }
        public ApproverSupervisorModel CreatorDesk { get; set; }
        public ApproverSupervisorModel ReferenceKanon { get; set; }
        public ApproverSupervisorModel ReferenceHamyar { get; set; }
        public ApproverSupervisorModel ReferenceDesk { get; set; }
        public string RequestVersion { get; set; }
        public string CustomerNumber { get; set; }
        public string RegisterationLocationCity { get; set; }
        public string CustomerType { get; set; }
        public string Country { get; set; }
        public string CompanyType { get; set; }
        public string RegisteryUnit { get; set; }
        public string EconomicalSectionCode { get; set; }
        public string Assets { get; set; }
        public string NationalCode { get; set; }
        public string RegisterationNo { get; set; }
        public string Name { get; set; }
        public AddressModelResult AddressModel { get; set; }
        public string Email { get; set; }
        public string CellphoneNo { get; set; }
        public string ContactNumber { get; set; }
        public List<LegalCustomerRelationModel> LegalCustomerRelationModels { get; set; }


        public class ApproverSupervisorModel
        {
            public string Status { get; set; }
            public string Name { get; set; }
            public string Code { get; set; }
        }

        public class AddressModelResult
        {
            public ProvinceModel Province { get; set; }

            public CityModel City { get; set; }

            public string Street { get; set; }

            public string Alley { get; set; }

            public string Number { get; set; }

            public string Floor { get; set; }

            public string Unit { get; set; }

            public string PostalCode { get; set; }

            public string Phone1 { get; set; }

            public string Phone2 { get; set; }

            public string Fax { get; set; }


        }

        public class ProvinceModel
        {
            public string Id { get; set; }

            public string Name { get; set; }
        }

        public class CityModel
        {
            public string Id { get; set; }

            public string Name { get; set; }

            public string ProvinceId { get; set; }
        }

        public class LegalCustomerRelationModel
        {
            public string CustomerNumber { get; set; }

            public string RelationType { get; set; }

            public string StartDate { get; set; }

            public string EndDate { get; set; }

        }
        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                AgentBranchCode = response.AgentBranchCode,
                Assets = response.Assets,
                CellphoneNo = response.CellphoneNo,
                Comment = response.Comment,
                CommentForCustomer = response.CommentForCustomer,
                CompanyType = response.CompanyType,
                ContactNumber = response.ContactNumber,
                Country = response.Country,
                CreateTime = response.CreateTime,
                CreatorPanelType = response.CreatorPanelType,
                CustomerNumber = response.CustomerNumber,
                CustomerType = response.CustomerType,
                EconomicalSectionCode = response.EconomicalSectionCode,
                Email = response.Email,
                Name = response.Name,
                NationalCode = response.NationalCode,
                RegisterationLocationCity = response.RegisterationLocationCity,
                RegisterationNo = response.RegisterationNo,
                RegisteryUnit = response.RegisteryUnit,
                RequestVersion = response.RequestVersion,
                SerialNumber = response.SerialNumber,
                State = response.State,
                StateTime = response.StateTime,
                AddressModel = new AddressModelResult {
                    Alley = response.AddressModel?.Alley,
                    City = new CityModel { 
                        Id = response.AddressModel?.City?.Id,
                        Name = response.AddressModel?.City?.Name,
                        ProvinceId = response.AddressModel?.City?.ProvinceId,
                    },
                    Province = new ProvinceModel {
                    Id = response.AddressModel?.Province?.Id,
                    Name = response.AddressModel?.Province?.Name
                    },
                    Fax = response.AddressModel?.Fax,
                    Floor = response.AddressModel?.Floor,
                    Number = response.AddressModel?.Number,
                    Phone1 = response.AddressModel?.Phone1,
                   Phone2 = response.AddressModel?.Phone2,
                   PostalCode = response.AddressModel?.PostalCode,
                   Street = response.AddressModel?.Street,
                   Unit = response.AddressModel?.Unit,
                },
                ApproverSupervisor = new ApproverSupervisorModel
                {
                    Code = response.ApproverSupervisor?.Code,
                    Name = response.ApproverSupervisor?.Name,
                    Status = response.ApproverSupervisor?.Status,
                },
                Banker = new ApproverSupervisorModel {
                   
                    Code = response.Banker?.Code,
                    Name = response.Banker?.Name,
                    Status = response.Banker?.Status,
                },
                CreatorDesk = new ApproverSupervisorModel
                {
                    Code = response.CreatorDesk?.Code,
                    Name = response.CreatorDesk?.Name,   
                    Status = response.CreatorDesk?.Status
                },
                CreatorHamyar = new ApproverSupervisorModel
                {
                    Code = response.CreatorHamyar?.Code,
                    Name = response.CreatorHamyar?.Name,
                    Status = response.CreatorHamyar?.Status
                },
                CreatorKanon = new ApproverSupervisorModel
                {
                    Code = response.CreatorKanon?.Code,  
                    Name = response.CreatorKanon?.Name,
                    Status = response.CreatorKanon?.Status,
                },
                Project = new ApproverSupervisorModel
                {
                    Code = response.Project?.Code,
                    Name = response.Project?.Name,
                    Status = response.Project?.Status,
                },
                ReferenceDesk = new ApproverSupervisorModel
                {
                    Code = response.ReferenceDesk?.Code,
                    Name = response.ReferenceDesk?.Name,
                    Status = response.ReferenceDesk?.Status
                },
                ReferenceHamyar = new ApproverSupervisorModel
                {
                    Code = response.ReferenceHamyar?.Code,
                    Name = response.ReferenceHamyar?.Name,
                    Status = response.ReferenceHamyar?.Status
                },
                ReferenceKanon = new ApproverSupervisorModel
                {
                    Code = response.ReferenceKanon?.Code,
                    Name = response.ReferenceKanon?.Name,
                    Status = response.ReferenceKanon?.Status,
                },
                LegalCustomerRelationModels =  response.LegalCustomerRelationModels?.Select(x=> new LegalCustomerRelationModel {
                    CustomerNumber = x?.CustomerNumber,
                    EndDate = x?.EndDate,
                    RelationType = x?.RelationType,
                    StartDate = x?.StartDate
                }).ToList()
            };
        }
    }


}
