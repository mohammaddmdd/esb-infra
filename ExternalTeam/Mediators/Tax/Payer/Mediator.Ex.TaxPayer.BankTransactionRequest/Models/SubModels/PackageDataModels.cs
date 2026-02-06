using Mediator.Ex.TaxPayer.BankTransactionRequest.Shares;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Dapper;
using System;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.TaxPayer.BankTransactionRequest.Models.SubModels
{
    public class PackageData
    {
        public static List<object> Create(InputRequest inputRequest, string referenceNumber,string rid)
        {        
            //Ch
            var packageDataList = new List<object>();
            foreach (var item in inputRequest?.Data)
            {
                var packageData = new DynamicParameters();                
                packageData.Add($"REFERENCE_NUMBER", referenceNumber.ToSafeString(), DbType.String);
                packageData.Add($"NATIONAL_ID", item.NationalId, DbType.String);
                packageData.Add($"FROM_DATE", !string.IsNullOrWhiteSpace(item.FromDate) ? item.FromDate.Replace("/","") : null, DbType.String);
                packageData.Add($"TO_DATE", !string.IsNullOrWhiteSpace(item.ToDate) ? item.ToDate.Replace("/", "") : null, DbType.String);
                packageData.Add($"NOTIFICATION_DATE", !string.IsNullOrWhiteSpace(inputRequest.Nd) ? PersianDateTimeHelper.ParseShort(inputRequest.Nd).ToDateTime() : null  , DbType.DateTime);
                packageData.Add($"DUE_DATE", !string.IsNullOrWhiteSpace(inputRequest.Dd) ? PersianDateTimeHelper.ParseShort(inputRequest.Dd).ToDateTime() : null , DbType.DateTime);            
                packageData.Add($"IDENTITY_NUMBER", item.Id, DbType.Int64);
                packageData.Add($"PERSON_TYPE", !string.IsNullOrWhiteSpace(item.PersonType) ? item.PersonType : null, DbType.Int32);
                packageData.Add($"REQUEST_ID", rid, DbType.String);
                packageData.Add($"FULL_NAME", !string.IsNullOrWhiteSpace(item.NameFamily) ? item.NameFamily : null, DbType.String);
                packageData.Add($"STATE", item.RsCode == (int)RsCodeType.SuccessResult && item.Data != null ? (int)PackageState.Register : item.RsCode == (int)RsCodeType.SuccessResult && item.Data == null ? (int)PackageState.NotFound : (int)PackageState.WrongInputData, DbType.Int32);
                packageData.Add($"STATE_TEXT", item.RsCode == (int)RsCodeType.SuccessResult && item.Data != null ? PackageState.Register.ToSafeString() : item.RsCode == (int)RsCodeType.RecordNotFoundGeneral && item.Data == null ? PackageState.NotFound.ToSafeString() : PackageState.WrongInputData.ToSafeString(), DbType.String);
                packageData.Add($"MESSAGE", item.Message, DbType.String);
                packageData.Add($"RS_CODE", item.RsCode, DbType.Int32);
                packageData.Add($"IS_SUCCESS", item.RsCode == (int)RsCodeType.SuccessResult || item.RsCode == (int)RsCodeType.RecordNotFoundGeneral ? 1 : 0, DbType.Int32);
                packageData.Add($"TOTAL_COUNT", item.TotalCount, DbType.Int64);
                packageData.Add($"INSERT_DATE", DateTime.Now, DbType.DateTime);
                packageData.Add($"LAST_UPDATE", DateTime.Now, DbType.DateTime);                

                packageDataList.Add(packageData);
            }
            return packageDataList;
        }

        public static List<object> CreateInvalidPackage(InputRequest inputRequest, ResultDetail resultDetail, string referenceNumber)
        {
            var packageDataList = new List<object>();
            var packageData = new DynamicParameters();
            packageData.Add($":REFERENCE_NUMBER", referenceNumber.ToSafeString());
            packageData.Add($":NOTIFICATION_DATE", !string.IsNullOrWhiteSpace(inputRequest.Nd.ToString()) ? inputRequest.Nd : string.Empty);
            packageData.Add($":DUE_DATE", !string.IsNullOrWhiteSpace(inputRequest.Dd.ToString()) ? inputRequest.Dd : string.Empty);            
            
            var message = new StringBuilder();
            var messageId = new StringBuilder();
            foreach (var item in resultDetail.Dsc)
            {
                message.Append($"{item.msg},");
                messageId.Append($"{item.mid},");
            }

            packageData.Add($":MESSAGE", message.ToSafeString());
            packageData.Add($":MESSAGE_CODES", messageId.ToSafeString());
            packageData.Add($":INSERT_DATE", DateTime.Now);

            packageDataList.Add(packageData);
            return packageDataList;
        }
    }
}