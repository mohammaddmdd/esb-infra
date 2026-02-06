using Mediator.In.Core.CreateRealCustomerV2.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Helper;


namespace Mediator.In.Core.CreateRealCustomerV2.Common
{
    public static class Helpers
    {
        public static void CheckOptionalConditional(InputRequestModel inputRequestModel)
        {
            var errorItems = new List<ErrorItem>();

            if (string.IsNullOrEmpty(inputRequestModel.Religion) && inputRequestModel.ReligionId == null)
                errorItems.AddRange(new List<ErrorItem>
                {
                    new ErrorItem{Code = 2941, ParamName = "Religion"},
                    new ErrorItem{Code = 2941, ParamName = "ReligionId"},
                });

            if (string.IsNullOrEmpty(inputRequestModel.Title) && inputRequestModel.TitleId == null)
                errorItems.AddRange(new List<ErrorItem>
                {
                    new ErrorItem{Code = 2941, ParamName = "Title"},
                    new ErrorItem{Code = 2941, ParamName = "TitleId"},
                });

            if (string.IsNullOrEmpty(inputRequestModel.CustomerGroup) && inputRequestModel.CustomerGroupId == null)
                errorItems.AddRange(new List<ErrorItem>
                {
                    new ErrorItem{Code = 2941, ParamName = "CustomerGroup"},
                    new ErrorItem{Code = 2941, ParamName = "CustomerGroupId"},
                });

            if (string.IsNullOrEmpty(inputRequestModel.Education) && inputRequestModel.EducationId == null)
                errorItems.AddRange(new List<ErrorItem>
                {
                    new ErrorItem{Code = 2941, ParamName = "Education"},
                    new ErrorItem{Code = 2941, ParamName = "EducationId"},
                });

            //if (string.IsNullOrEmpty(inputRequestModel.Surname) && inputRequestModel.SurnameId == null)
            //    errorItems.AddRange(new List<ErrorItem>
            //    {
            //        new ErrorItem{Code = 2941, ParamName = "Surname"},
            //        new ErrorItem{Code = 2941, ParamName = "SurnameId"},
            //    });

            if (string.IsNullOrEmpty(inputRequestModel.Sex) && inputRequestModel.SexId == null)
                errorItems.AddRange(new List<ErrorItem>
                {
                    new ErrorItem{Code = 2941, ParamName = "Sex"},
                    new ErrorItem{Code = 2941, ParamName = "SexId"},
                });

            if (string.IsNullOrEmpty(inputRequestModel.RegisterLocation) && inputRequestModel.RegisterLocationId == null)
                errorItems.AddRange(new List<ErrorItem>
                {
                    new ErrorItem{Code = 2941, ParamName = "RegisterLocation"},
                    new ErrorItem{Code = 2941, ParamName = "RegisterLocationId"},
                });

            if (string.IsNullOrEmpty(inputRequestModel.BirthLocation) && inputRequestModel.BirthLocationId == null)
                errorItems.AddRange(new List<ErrorItem>
                {
                    new ErrorItem{Code = 2941, ParamName = "BirthLocation"},
                    new ErrorItem{Code = 2941, ParamName = "BirthLocationId"},
                });

            if (string.IsNullOrEmpty(inputRequestModel.Country) && inputRequestModel.CountryId == null)
                errorItems.AddRange(new List<ErrorItem>
                {
                    new ErrorItem{Code = 2941, ParamName = "Country"},
                    new ErrorItem{Code = 2941, ParamName = "CountryId"},
                });

            if (string.IsNullOrEmpty(inputRequestModel.Marriage) && inputRequestModel.MarriageId == null)
                errorItems.AddRange(new List<ErrorItem>
                {
                    new ErrorItem{Code = 2941, ParamName = "Marriage"},
                    new ErrorItem{Code = 2941, ParamName = "MarriageId"},
                });

            if (!inputRequestModel.Addresses.Any())
                errorItems.AddRange(new List<ErrorItem>
                {
                    new ErrorItem{Code = 1038, ParamName = "Addresses"}
                });
            if (!inputRequestModel.Jobs.Any())
                errorItems.AddRange(new List<ErrorItem>
                {
                    new ErrorItem{Code = 1038, ParamName = "Jobs"}
                });

            foreach (var item in inputRequestModel.Addresses.Select((address, index) => new { address, index }))
            {
                if (string.IsNullOrEmpty(item.address.Type) && item.address.TypeId == null)
                    errorItems.AddRange(new List<ErrorItem>
                    {
                        new ErrorItem{Code = 2941, ParamName = $"Type", ParamPath = $"Addresses[{item.index}].Type"},
                        new ErrorItem{Code = 2941, ParamName = $"TypeId", ParamPath = $"Addresses[{item.index}].TypeId"},
                    });

                if (string.IsNullOrEmpty(item.address.State) && item.address.StateId == null)
                    errorItems.AddRange(new List<ErrorItem>
                    {
                        new ErrorItem{Code = 2941, ParamName = $"State", ParamPath = $"Addresses[{item.index}].State"},
                        new ErrorItem{Code = 2941, ParamName = $"StateId", ParamPath = $"Addresses[{item.index}].StateId"},
                    });

                if (string.IsNullOrEmpty(item.address.City) && item.address.CityId == null)
                    errorItems.AddRange(new List<ErrorItem>
                    {
                        new ErrorItem{Code = 2941, ParamName = $"City", ParamPath = $"Addresses[{item.index}].City"},
                        new ErrorItem{Code = 2941, ParamName = $"CityId", ParamPath = $"Addresses[{item.index}].CityId"},
                    });
            }

            foreach (var item in inputRequestModel.Jobs.Select((job, index) => new { job, index }))
            {
                if (string.IsNullOrEmpty(item.job.JobType) && item.job.JobTypeId == null)
                    errorItems.AddRange(new List<ErrorItem>
                    {
                        new ErrorItem{Code = 2941, ParamName = $"JobType", ParamPath = $"Jobs[{item.index}].JobType"},
                        new ErrorItem{Code = 2941, ParamName = $"JobTypeId", ParamPath = $"Jobs[{item.index}].JobTypeId"},
                    });
            }

            if (inputRequestModel.IdentificationDocs != null && inputRequestModel.IdentificationDocs.Any())
            {
                for (int index = 0; index < inputRequestModel.IdentificationDocs.Count; index++)
                {
                    var item = inputRequestModel.IdentificationDocs[index];
                    if (!item.Picture.IsBase64())
                    {
                        errorItems.AddRange(new List<ErrorItem>
                        {
                            new ErrorItem{Code = 1038, ParamName = $"Picture", ParamPath = $"IdentificationDocs[{index}].Picture"}
                        });
                    }
                }
            }

            if (errorItems.Any())
                throw new MediatorException("", 1038, errorItems);
        }

        public static void ValidatePhoneNo(InputRequestModel model, string bankName)
        {
            if (bankName.ToLower() != "sepah")
                return;

            var errorItems = new List<ErrorItem>();

            for (int i = 0; i < model.Addresses.Count; i++)
                if (string.IsNullOrEmpty(model.Addresses[i].PhoneNo) || !model.Addresses[i].PhoneNo.StartsWith("0") || model.Addresses[i].PhoneNo.Length != 11)
                    errorItems.Add(new ErrorItem
                    {
                        Code = 1038,
                        ParamName = "PhoneNo",
                        ParamPath = $"Addresses[{i}].PhoneNo"
                    });

            if (errorItems.Any())
                throw new MediatorException("invalidPhoneNo", 1038, errorItems);

        }
    }
}
