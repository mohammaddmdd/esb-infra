using Mediator.In.ModernBanking.CreateCollateral.Helpers;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.ModernBanking.CreateCollateral.Models
{
    public class OutputRequestModel
    {
        [JsonProperty(PropertyName = "branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty(PropertyName = "nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty(PropertyName = "businessId")]
        public int BusinessId { get; set; }

        [JsonProperty(PropertyName = "expireDate")]
        public string ExpireDate { get; set; }

        [JsonProperty(PropertyName = "description")]
        public string Description { get; set; }

        [JsonProperty(PropertyName = "primaryRequirement")]
        public Requirement PrimaryRequirement { get; set; }

        [JsonProperty(PropertyName = "guarantorRequirements")]
        public List<Requirement> GuarantorRequirements { get; set; }

        public class Requirement
        {
            [JsonProperty(PropertyName = "trackingCode")]
            public long? TrackingCode { get; set; }

            [JsonProperty(PropertyName = "returnUri")]
            public string ReturnUri { get; set; }

            [JsonProperty(PropertyName = "description")]
            public string Description { get; set; }

            [JsonProperty(PropertyName = "cheques")]
            public List<Cheque> Cheques { get; set; }

            [JsonProperty(PropertyName = "documents")]
            public List<Document> Documents { get; set; }

            [JsonProperty(PropertyName = "promissories")]
            public List<Promissory> Promissories { get; set; }
        }

        public class Cheque
        {
            [JsonProperty(PropertyName = "amount")]
            public string Amount { get; set; }

            [JsonProperty(PropertyName = "chequeDate")]
            public string ChequeDate { get; set; }

            [JsonProperty(PropertyName = "receiverName")]
            public string ReceiverName { get; set; }

            [JsonProperty(PropertyName = "receiverIdCode")]
            public string ReceiverIdCode { get; set; }

            [JsonProperty(PropertyName = "receiverIdType")]
            public int ReceiverIdType { get; set; }

            [JsonProperty(PropertyName = "receiverIban")]
            public string ReceiverIban { get; set; }

            [JsonProperty(PropertyName = "description")]
            public string Description { get; set; }
        }

        public class Document
        {
            [JsonProperty(PropertyName = "uniqueNumber")]
            public long UniqueNumber { get; set; }

            [JsonProperty(PropertyName = "description")]
            public string Description { get; set; }
        }

        public class Promissory
        {
            [JsonProperty(PropertyName = "amount")]
            public string Amount { get; set; }

            [JsonProperty(PropertyName = "guarantorCount")]
            public int? GuarantorCount { get; set; }

            [JsonProperty(PropertyName = "dueDate")]
            public string DueDate { get; set; }

            [JsonProperty(PropertyName = "receiverName")]
            public string ReceiverName { get; set; }

            [JsonProperty(PropertyName = "receiverIdCode")]
            public string ReceiverIdCode { get; set; }

            [JsonProperty(PropertyName = "receiverIdType")]
            public int ReceiverIdType { get; set; }

            [JsonProperty(PropertyName = "receiverContactNumber")]
            public string ReceiverContactNumber { get; set; }

            [JsonProperty(PropertyName = "description")]
            public string Description { get; set; }
        }

        public static byte[] Create(InputRequestModel inputRequestModel)
        {
            if (!string.IsNullOrEmpty(inputRequestModel.ExpireDate))
            {
                var date = inputRequestModel.ExpireDate.Split('T').FirstOrDefault().ToGregorianDateString();
                var time = inputRequestModel.ExpireDate.Split('T').Last();
                inputRequestModel.ExpireDate = $"{date}T{time}";
            }

            if (inputRequestModel.PrimaryRequirement.Cheques != null && inputRequestModel.PrimaryRequirement.Cheques.Any())
            {
                inputRequestModel.PrimaryRequirement.Cheques.ForEach(cheque => cheque.ChequeDate = cheque.ChequeDate.Split('T').FirstOrDefault().ToGregorianDateString());
            }

            if (inputRequestModel.PrimaryRequirement.Promissories != null && inputRequestModel.PrimaryRequirement.Promissories.Any())
            {
                inputRequestModel.PrimaryRequirement.Promissories.ForEach(promissory => promissory.DueDate = !string.IsNullOrEmpty(promissory.DueDate) ? promissory.DueDate?.Split('T').FirstOrDefault().ToGregorianDateString(): promissory.DueDate);
            }

            if (inputRequestModel.GuarantorRequirements != null && inputRequestModel.GuarantorRequirements.Any())
            {
                foreach (var guarantorRequirement in inputRequestModel.GuarantorRequirements)
                {
                    if (guarantorRequirement.Cheques != null && guarantorRequirement.Cheques.Any())
                    {
                        foreach (var cheque in guarantorRequirement.Cheques)
                        {
                            cheque.ChequeDate = cheque.ChequeDate.Split('T').FirstOrDefault().ToGregorianDateString();
                        }
                    }

                    if (guarantorRequirement.Promissories != null && guarantorRequirement.Promissories.Any())
                    {
                        foreach (var promissory in guarantorRequirement.Promissories)
                        {
                            promissory.DueDate = !string.IsNullOrEmpty(promissory.DueDate) ? promissory.DueDate.Split('T').FirstOrDefault().ToGregorianDateString() : promissory.DueDate;
                        }
                    }
                }
            }

            return new OutputRequestModel
            {
                BranchCode = inputRequestModel.BranchCode,
                NationalCode = inputRequestModel.NationalCode,
                BusinessId = inputRequestModel.BusinessId,
                ExpireDate = inputRequestModel.ExpireDate,
                Description = inputRequestModel.Description,
                PrimaryRequirement = new Requirement
                {
                    TrackingCode = inputRequestModel.PrimaryRequirement?.TrackingCode,
                    ReturnUri = inputRequestModel.PrimaryRequirement?.ReturnUri,
                    Description = inputRequestModel.PrimaryRequirement?.Description,
                    Cheques = inputRequestModel.PrimaryRequirement?.Cheques?
                    .Select(cheque => new Cheque
                    {
                        Amount = cheque.Amount,
                        ChequeDate = cheque.ChequeDate,
                        ReceiverName = cheque.ReceiverName,
                        ReceiverIdCode = cheque.ReceiverIdCode,
                        ReceiverIdType = cheque.ReceiverIdType,
                        ReceiverIban = cheque.ReceiverIban,
                        Description = cheque.Description
                    }).ToList(),
                    Documents = inputRequestModel.PrimaryRequirement?.Documents?
                    .Select(document => new Document
                    {
                        UniqueNumber = document.UniqueNumber,
                        Description = document.Description
                    }).ToList(),
                    Promissories = inputRequestModel.PrimaryRequirement?.Promissories?
                    .Select(promissory => new Promissory
                    {
                        Amount = promissory.Amount,
                        GuarantorCount = promissory.GuarantorCount,
                        DueDate = promissory.DueDate,
                        ReceiverName = promissory.ReceiverName,
                        ReceiverIdCode = promissory.ReceiverIdCode,
                        ReceiverIdType = promissory.ReceiverIdType,
                        ReceiverContactNumber = promissory.ReceiverContactNumber,
                        Description = promissory.Description
                    }).ToList()
                },
                GuarantorRequirements = inputRequestModel.GuarantorRequirements?
                .Select(requirement => new Requirement
                {
                    TrackingCode = requirement.TrackingCode,
                    ReturnUri = requirement.ReturnUri,
                    Description = requirement.Description,
                    Cheques = requirement.Cheques?
                    .Select(cheque => new Cheque
                    {
                        Amount = cheque.Amount,
                        ChequeDate = cheque.ChequeDate,
                        ReceiverName = cheque.ReceiverName,
                        ReceiverIdCode = cheque.ReceiverIdCode,
                        ReceiverIdType = cheque.ReceiverIdType,
                        ReceiverIban = cheque.ReceiverIban,
                        Description = cheque.Description
                    }).ToList(),
                    Documents = requirement.Documents?
                    .Select(document => new Document
                    {
                        UniqueNumber = document.UniqueNumber,
                        Description = document.Description
                    }).ToList(),
                    Promissories = requirement.Promissories?
                    .Select(promissory => new Promissory
                    {
                        Amount = promissory.Amount,
                        GuarantorCount = promissory.GuarantorCount,
                        DueDate = promissory.DueDate,
                        ReceiverName = promissory.ReceiverName,
                        ReceiverIdCode = promissory.ReceiverIdCode,
                        ReceiverIdType = promissory.ReceiverIdType,
                        ReceiverContactNumber = promissory.ReceiverContactNumber,
                        Description = promissory.Description
                    }).ToList()
                })
                .ToList()
            }.ToJson().ConvertToBytes();
        }
    }
}
