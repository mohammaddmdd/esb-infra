using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.IranNara.PrepareChequeInfoPrint
{
    public interface IResultModel
    {

    }
    public class ResultModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public IEnumerable<IResultModel> ResultData { get; set; }

        public static ResultModel Set(Message message, IEnumerable<IResultModel> models)
        {
            return new ResultModel
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == 1,
                ResultData = models
            };
        }
    }
    public class SuccessResultModel : IResultModel
    {
        public string RequestBranchName { get; set; }
        public string RequestBranchCode { get; set; }
        public string TransfereeBranchName { get; set; }
        public string TransfereeBranchCode { get; set; }
        public string RequestCode { get; set; }
        public string RequestDate { get; set; }
        public string CustomerBranchName { get; set; }
        public string CustomerBranchCode { get; set; }
        public string CustomerBranchAddress { get; set; }
        public string ChequeBookType { get; set; }
        public string SheetCount { get; set; }
        public int CustomerType { get; set; }
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public List<IAccountOwner> AccountOwners { get; set; }
        public List<ChequeSheet> ChequeSheets { get; set; }
        public string QRString { get; set; }
        public string TransactionCode { get; set; }
        public static SuccessResultModel Set(ChequeBookInfo model, string tranCode = null)
        {
            if (model == null)
            {
                return null;
            }
            else
            {
                return new SuccessResultModel
                {
                    RequestCode = model.RequestCode,
                    RequestDate = model.RequestDate,
                    CustomerBranchName = model.CustomerBranchName,
                    CustomerBranchCode = model.CustomerBranchCode,
                    CustomerBranchAddress = model.CustomerBranchAddress,
                    ChequeBookType = model.ChequeBookType,
                    SheetCount = model.SheetCount,
                    CustomerType = model.CustomerType,
                    DepositNumber = model.DepositNumber,
                    Iban = model.Iban,
                    AccountOwners = model.AccountOwners.AccountOwner.Select(ResponseAccountOwner.Set).ToList(),
                    ChequeSheets = model.ChequeSheets.ChequeSheet,
                    QRString = model.QRString,
                    TransactionCode = tranCode,
                    RequestBranchCode = model.RequestBranchCode,
                    RequestBranchName = model.RequestBranchName,
                    TransfereeBranchCode= model.TransfereeBranchCode,
                    TransfereeBranchName = model.TransfereeBranchName
                };
            }
        }
    }
    public interface IAccountOwner
    {
        string NationalCode { get; set; }
        bool IsMainCustomer { get; set; }
    }
    public class ResponseAccountOwner : IAccountOwner
    {
        public string NationalCode { get; set; }
        public bool IsMainCustomer { get; set; }
        public string FullName { get; set; }
        public static IAccountOwner Set(AccountOwner model)
        {
            if (model == null)
                return null;
            return new ResponseAccountOwner
            {
                NationalCode = model.NationalCode,
                IsMainCustomer = model.IsMainCustomer,
                FullName = string.IsNullOrEmpty(model.Name) ? model.FirstName + " " + model.LastName : model.Name
            };
        }
    }

}

