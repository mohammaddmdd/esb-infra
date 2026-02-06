using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Samsonite.IssueDocument.Models.Helper
{
    public static  class Validator
    {
        public static void ValidateSourceAccount(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            var sourceAccountAndPersonnelCodeList = inputRequestModel.DocumentItem != null && inputRequestModel.DocumentItem.Any() ?
                            inputRequestModel.DocumentItem.Where(a => a.IsDeptor == true).SelectMany(a => new List<string> { a.PersonnelCode, a.AccountNumber }).ToList() :
                            new List<string> { inputRequestModel.PersonnelCode, inputRequestModel.SourceAccount };

            var validAccounts = dispatcherMessage.ValidAccounts.Split(',');

            if (!string.IsNullOrWhiteSpace(dispatcherMessage.ValidAccounts) && validAccounts.Any()
                && !sourceAccountAndPersonnelCodeList.Where(x => !string.IsNullOrEmpty(x)).All(item => validAccounts.Any(a => a == item)))
                throw new MediatorException("Forbiden SourceAccount", 2122);
        }
        public static void ValidateIsDebtor(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            if (inputRequestModel.DocumentItem != null && inputRequestModel.DocumentItem.Any())
            {
                foreach (var documentItem in inputRequestModel.DocumentItem)
                {
                    if (documentItem.IsDebtor == null && documentItem.IsDeptor == null)
                    {
                        throw new MediatorException("InvalidPersonnelCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "IsDebtor" } });
                    }
                    if (documentItem.IsDebtor != null && documentItem.IsDeptor == null)
                    {
                        documentItem.IsDeptor = documentItem.IsDebtor.Value;
                    }
                }
            }
        }

        public static void GeneralValidation(InputRequestModel inputRequestModel)
        {

            if (string.IsNullOrEmpty(inputRequestModel.DocumentTitle))
                throw new MediatorException("InvalidDocumentTitle", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "DocumentTitle" } });

            if (!inputRequestModel.DocumentItem.Any() || inputRequestModel.DocumentItem == null)
                throw new MediatorException("InvalidDocumentItem", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "DocumentItem" } });

            if (string.IsNullOrEmpty(inputRequestModel.TransactionId))
                throw new MediatorException("InvalidTransactionId", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "TransactionId" } });

            var totalDebtor = inputRequestModel.DocumentItem.Where(x => x.IsDeptor == true).Sum(d => d.Amount);
            var totalCreditor = inputRequestModel.DocumentItem.Where(x => x.IsDeptor == false).Sum(d => d.Amount);
            if (totalDebtor != totalCreditor)
                throw new MediatorException("InvalidInputSpecialIssueDoc", 4642);

            for (int i = 0; i < inputRequestModel.DocumentItem.Count; i++)
            {
                var item = inputRequestModel.DocumentItem[i];
                if (string.IsNullOrEmpty(item.DocumentItemType))
                    throw new MediatorException("InvalidDocumentItem.DocumentItemType", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].DocumentItemType" } });

                if (!Enum.IsDefined(typeof(ItemTypes), item.DocumentItemType))
                    throw new MediatorException("InvalidDocumentItem.DocumentItemType", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = $"DocumentItem[{i}].DocumentItemType" } });

                if (string.IsNullOrEmpty(item.Comment))
                    throw new MediatorException("InvalidDocumentItem.Comment", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].Comment" } });

                if (!string.IsNullOrEmpty(item.IsoCode) && string.IsNullOrEmpty(item.ItemSOC))
                    throw new MediatorException("InvalidDocumentItem.ItemSOC", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].ItemSOC" } });

                if (item.ItemUserMetaData != null && item.ItemUserMetaData.Any())
                {
                    for (int j = 0; j < item.ItemUserMetaData.Count; j++)
                    {
                        if (string.IsNullOrEmpty(item.ItemUserMetaData[j].Key))
                            throw new MediatorException("InvalidDocumentItem.ItemUserMetaData.Key", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].ItemUserMetaData[{j}].Key" } });

                        if (string.IsNullOrEmpty(item.ItemUserMetaData[j].Value))
                            throw new MediatorException("InvalidDocumentItem.ItemUserMetaData.Value", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].ItemUserMetaData[{j}].Value" } });
                    }
                }

                if (item.SystemMetaData != null && item.SystemMetaData.Any())
                {
                    for (int j = 0; j < item.SystemMetaData.Count; j++)
                    {
                        if (string.IsNullOrEmpty(item.SystemMetaData[j].Key))
                            throw new MediatorException("InvalidDocumentItem.SystemMetaData.Key", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].SystemMetaData[{j}].Key" } });
                    }
                }

                if (item.DocumentItemType == ItemTypes.VIRTUALBOX.ToString())
                {
                    if (string.IsNullOrEmpty(item.PersonnelCode))
                        throw new MediatorException("InvalidDocumentItem.PersonnelCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].PersonnelCode" } });

                    if (string.IsNullOrEmpty(item.BranchCode))
                        throw new MediatorException("InvalidDocumentItem.BranchCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].BranchCode" } });
                }
                else
                {
                    if (item.DocumentItemType != ItemTypes.BOX.ToString() && string.IsNullOrEmpty(item.AccountNumber))
                        throw new MediatorException("InvalidDocumentItem.AccountNumber", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].AccountNumber" } });

                    if (item.DocumentItemType == ItemTypes.TOPIC.ToString() && string.IsNullOrEmpty(item.BranchCode))
                        throw new MediatorException("InvalidDocumentItem.BranchCode", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = $"DocumentItem[{i}].BranchCode" } });
                }
            }

            if (!string.IsNullOrWhiteSpace(inputRequestModel.IssueType) && !Enum.IsDefined(typeof(TransferType), inputRequestModel.IssueType))
            {
                throw new MediatorException("Invalid IssueType", 1038, new List<ErrorItem> { new() { Code = 1038, ParamName = "IssueType" } });
            }
        }
    }
}
