using Mediator.In.Core.CreateLegalCustomer.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Mediator.In.Core.CreateLegalCustomer.Common
{
    public class Helpers
    {
        public static void ValidateRequest(InputRequestModel requestItem)
        {
            var errorItems = new List<ErrorItem>();

            if (requestItem.IdentificationDocs != null && requestItem.IdentificationDocs.Any())
            {
                for (int index = 0; index < requestItem.IdentificationDocs.Count; index++)
                {
                    var item = requestItem.IdentificationDocs[index];
                    if (string.IsNullOrEmpty(item.Picture) || !item.Picture.IsBase64())
                    {
                        errorItems.AddRange(new List<ErrorItem>
                        {
                            new ErrorItem{Code = 3064, ParamName = $"Picture", ParamPath = $"IdentificationDocs[{index}].Picture"}
                        });
                    }
                    if (string.IsNullOrEmpty(item.IdentificationDocsType))
                    {
                        errorItems.AddRange(new List<ErrorItem>
                        {
                            new ErrorItem{Code = 3064, ParamName = $"IdentificationDocsType", ParamPath = $"IdentificationDocs[{index}].IdentificationDocsType"},
                        });
                    }
                }
            }
            if (requestItem.Addresses != null && !requestItem.Addresses.Any())
            {
                errorItems.AddRange(new List<ErrorItem>
                {
                            new ErrorItem{Code = 3064, ParamName = $"Addresses", ParamPath = "Addresses"},
                });

            }

            if (requestItem.Relations != null && requestItem.Relations.Any())
            {
                for (int index = 0; index < requestItem.Relations.Count; index++)
                {
                    var item = requestItem.Relations[index];
                    if (string.IsNullOrEmpty(item.CustomerNumber))
                    {
                        errorItems.AddRange(new List<ErrorItem>
                        {
                            new ErrorItem{Code = 3064, ParamName = $"CustomerNumber", ParamPath = $"Relations[{index}].CustomerNumber"},
                        });
                    }
                    if (string.IsNullOrEmpty(item.RelationType))
                    {
                        errorItems.AddRange(new List<ErrorItem>
                        {
                            new ErrorItem{Code = 3064, ParamName = $"RelationType", ParamPath = $"Relations[{index}].RelationType"},
                        });
                    }
                    if (string.IsNullOrEmpty(item.StartDate))
                    {
                        errorItems.AddRange(new List<ErrorItem>
                        {
                            new ErrorItem{Code = 3064, ParamName = $"StartDate", ParamPath = $"Relations[{index}].StartDate"},
                        });
                    }
                    if (string.IsNullOrEmpty(item.EndDate))
                    {
                        errorItems.AddRange(new List<ErrorItem>
                        {
                            new ErrorItem{Code = 3064, ParamName = $"EndDate", ParamPath = $"Relations[{index}].EndDate"},
                        });
                    }
                }
            }

            if (requestItem.Commerce != null)
            {
                if (string.IsNullOrEmpty(requestItem.Commerce.CardNumber))
                {
                    errorItems.AddRange(new List<ErrorItem>
                        {
                            new ErrorItem{Code = 3064, ParamName = $"CardNumber", ParamPath = $"Commerce.CardNumber"},
                        });
                }
                if (string.IsNullOrEmpty(requestItem.Commerce.EndDate))
                {
                    errorItems.AddRange(new List<ErrorItem>
                        {
                            new ErrorItem{Code = 3064, ParamName = $"EndDate", ParamPath = $"Commerce.EndDate"},
                        });
                }
                if (string.IsNullOrEmpty(requestItem.Commerce.RegisterLocation))
                {
                    errorItems.AddRange(new List<ErrorItem>
                        {
                            new ErrorItem{Code = 3064, ParamName = $"RegisterLocation", ParamPath = $"Commerce.RegisterLocation"},
                        });
                }
                if (string.IsNullOrEmpty(requestItem.Commerce.RelatedCustomerNumber))
                {
                    errorItems.AddRange(new List<ErrorItem>
                        {
                            new ErrorItem{Code = 3064, ParamName = $"RelatedCustomerNumber", ParamPath = $"Commerce.RelatedCustomerNumber"},
                        });
                }
            }

            if (errorItems.Any())
                throw new MediatorException("Invalid input", 1038, errorItems);
        }
    }
}
