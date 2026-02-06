using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Hamyari.GetAllRealCustomerRequests.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }

        public static ResultDataModel Set(List<Response> responseModel)
        {
            if (responseModel == null || !responseModel.Any())
            {
                return null;
            }
            return new ResultDataModel
            {
                Result = responseModel.Select(responseModel => new Result
                {
                    FaName = responseModel.FaName,
                    FaLastName = responseModel.FaLastName,
                    EnName = responseModel.EnName,
                    EnLastName = responseModel.EnLastName,
                    FatherName = responseModel.FatherName,
                    ShomarehShenasnameh = responseModel.ShomarehShenasnameh,
                    BirthPlace = responseModel.BirthPlace,
                    BirthDate = responseModel.BirthDate,
                    NationalCode = responseModel.NationalCode,
                    SodoorShenasnameh = responseModel.SodoorShenasnameh,
                    SerialShenasnameh = responseModel.SerialShenasnameh,
                    HozehShenasnameh = responseModel.HozehShenasnameh,
                    Nationality = responseModel.Nationality,
                    Religion = responseModel.Religion.ToString(),
                    SerialNationalCard = responseModel.SerialShenasnameh,
                    Occupation = responseModel.Occupation,
                    IsWoman = responseModel.IsWoman,
                    IsMarried = responseModel.IsMarried,
                    IsMoghim = responseModel.IsMoghim,
                    Education = responseModel.Education,
                    Mobile = responseModel.Mobile,
                    Email = responseModel.Email,
                    ReferenceNumber = responseModel.ReferenceNumber,
                    CustomerNumber = responseModel.CustomerNumber,
                    BranchCode = responseModel.BranchCode,
                    JobDescription = responseModel.JobDescription,
                    NoeShenasnameh = responseModel.NoeShenasnameh.ToString(),

                    HomeAddressModel = responseModel.HomeAddressModel == null ? null : new HomeaddressmodelResult
                    {
                        City = responseModel.HomeAddressModel.City == null ? null : new CityResult
                        {
                            Id = responseModel.HomeAddressModel.City.Id,
                            Name = responseModel.HomeAddressModel.City.Name,
                            ProvinceId = responseModel.HomeAddressModel.City.ProvinceId
                        },
                        Province = responseModel.HomeAddressModel.Province == null ? null : new ProvinceResult
                        {
                            Id = responseModel.HomeAddressModel.Province.Id,
                            Name = responseModel.HomeAddressModel.Province.Name
                        },
                        Street = responseModel.HomeAddressModel.Street,
                        Alley = responseModel.HomeAddressModel.Alley,
                        Number = responseModel.HomeAddressModel.Number,
                        Floor = responseModel.HomeAddressModel.Floor,
                        Unit = responseModel.HomeAddressModel.Unit,
                        PostalCode = responseModel.HomeAddressModel.PostalCode,
                        Phone1 = responseModel.HomeAddressModel.Phone1,
                        Phone2 = responseModel.HomeAddressModel.Phone2,
                        Fax = responseModel.HomeAddressModel.Fax
                    },
                    WorkAddressModel = responseModel.WorkAddressModel == null ? null : new WorkaddressmodelResult
                    {
                        City = responseModel.WorkAddressModel.City == null ? null : new CityResult
                        {
                            Id = responseModel.WorkAddressModel.City.Id,
                            Name = responseModel.WorkAddressModel.City.Name,
                            ProvinceId = responseModel.WorkAddressModel.City.ProvinceId
                        },
                        Province = responseModel.WorkAddressModel.Province == null ? null : new ProvinceResult
                        {
                            Id = responseModel.WorkAddressModel.Province.Id,
                            Name = responseModel.WorkAddressModel.Province.Name
                        },
                        Street = responseModel.WorkAddressModel.Street,
                        Alley = responseModel.WorkAddressModel.Alley,
                        Number = responseModel.WorkAddressModel.Number,
                        Floor = responseModel.WorkAddressModel.Floor,
                        Unit = responseModel.WorkAddressModel.Unit,
                        PostalCode = responseModel.WorkAddressModel.PostalCode,
                        Phone1 = responseModel.WorkAddressModel.Phone1,
                        Phone2 = responseModel.WorkAddressModel.Phone2,
                        Fax = responseModel.WorkAddressModel.Fax

                    },

                    State = responseModel.State,
                    CreateTime = responseModel.CreateTime,
                    StateTime = responseModel.StateTime,
                    Comment = responseModel.Comment,
                    CommentForCustomer = responseModel.CommentForCustomer,
                    AgentBranchCode = responseModel.AgentBranchCode,
                    SerialNumber = responseModel.SerialNumber,
                    CreatorPanelType = responseModel.CreatorPanelType.ToString(),
                    ApproverSupervisor = responseModel.ApproverSupervisor == null ? null : new BaseClassResult
                    {
                        Code = responseModel.ApproverSupervisor.Code,
                        Name = responseModel.ApproverSupervisor.Name,
                        Status = responseModel.ApproverSupervisor.Status
                    },
                    Project = responseModel.Project == null ? null : new BaseClassResult
                    {
                        Code = responseModel.Project.Code,
                        Name = responseModel.Project.Name,
                        Status = responseModel.Project.Status

                    },
                    Banker = responseModel.Banker == null ? null : new BaseClassResult
                    {
                        Code = responseModel.Banker.Code,
                        Name = responseModel.Banker.Name,
                        Status = responseModel.Banker.Status

                    },
                    CreatorKanon = responseModel.CreatorKanon == null ? null : new BaseClassResult
                    {
                        Code = responseModel.CreatorKanon.Code,
                        Name = responseModel.CreatorKanon.Name,
                        Status = responseModel.CreatorKanon.Status

                    },
                    CreatorHamyar = responseModel.CreatorHamyar == null ? null : new BaseClassResult
                    {
                        Code = responseModel.CreatorHamyar.Code,
                        Name = responseModel.CreatorHamyar.Name,
                        Status = responseModel.CreatorHamyar.Status

                    },
                    CreatorDesk = responseModel.CreatorDesk == null ? null : new BaseClassResult
                    {
                        Code = responseModel.CreatorDesk.Code,
                        Name = responseModel.CreatorDesk.Name,
                        Status = responseModel.CreatorDesk.Status

                    },
                    ReferenceKanon = responseModel.ReferenceKanon == null ? null : new BaseClassResult
                    {
                        Code = responseModel.ReferenceKanon.Code,
                        Name = responseModel.ReferenceKanon.Name,
                        Status = responseModel.ReferenceKanon.Status

                    },
                    ReferenceHamyar = responseModel.ReferenceHamyar == null ? null : new BaseClassResult
                    {
                        Code = responseModel.ReferenceHamyar.Code,
                        Name = responseModel.ReferenceHamyar.Name,
                        Status = responseModel.ReferenceHamyar.Status

                    },
                    ReferenceDesk = responseModel.ReferenceDesk == null ? null : new BaseClassResult
                    {
                        Code = responseModel.ReferenceDesk.Code,
                        Name = responseModel.ReferenceDesk.Name,
                        Status = responseModel.ReferenceDesk.Status

                    },
                    RequestVersion = responseModel.RequestVersion
                }).ToList()
            };
        }
    }
    public class Result
    {
        public string FaName { get; set; }
        public string FaLastName { get; set; }
        public string EnName { get; set; }
        public string EnLastName { get; set; }
        public string FatherName { get; set; }
        public string ShomarehShenasnameh { get; set; }
        public string BirthPlace { get; set; }
        public string BirthDate { get; set; }
        public string NationalCode { get; set; }
        public string SodoorShenasnameh { get; set; }
        public string SerialShenasnameh { get; set; }
        public string HozehShenasnameh { get; set; }
        public string Nationality { get; set; }
        public string Religion { get; set; }
        public string SerialNationalCard { get; set; }
        public string Occupation { get; set; }
        public bool? IsWoman { get; set; }
        public bool? IsMarried { get; set; }
        public bool? IsMoghim { get; set; }
        public string Education { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string ReferenceNumber { get; set; }
        public string CustomerNumber { get; set; }
        public string BranchCode { get; set; }
        public string JobDescription { get; set; }
        public string NoeShenasnameh { get; set; }
        public HomeaddressmodelResult HomeAddressModel { get; set; }
        public WorkaddressmodelResult WorkAddressModel { get; set; }
        public string State { get; set; }
        public string CreateTime { get; set; }
        public string StateTime { get; set; }
        public string Comment { get; set; }
        public string CommentForCustomer { get; set; }
        public string AgentBranchCode { get; set; }
        public string SerialNumber { get; set; }
        public string CreatorPanelType { get; set; }
        public BaseClassResult ApproverSupervisor { get; set; }
        public BaseClassResult Project { get; set; }
        public BaseClassResult Banker { get; set; }
        public BaseClassResult CreatorKanon { get; set; }
        public BaseClassResult CreatorHamyar { get; set; }
        public BaseClassResult CreatorDesk { get; set; }
        public BaseClassResult ReferenceKanon { get; set; }
        public BaseClassResult ReferenceHamyar { get; set; }
        public BaseClassResult ReferenceDesk { get; set; }
        public string RequestVersion { get; set; }
    }
    public class HomeaddressmodelResult
    {
        public ProvinceResult Province { get; set; }
        public CityResult City { get; set; }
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
    public class ProvinceResult
    {
        public int? Id { get; set; }
        public string Name { get; set; }
    }
    public class CityResult
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public int? ProvinceId { get; set; }
    }
    public class WorkaddressmodelResult
    {
        public ProvinceResult Province { get; set; }
        public CityResult City { get; set; }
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
    public class BaseClassResult
    {
        public int? Status { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
    }
}
