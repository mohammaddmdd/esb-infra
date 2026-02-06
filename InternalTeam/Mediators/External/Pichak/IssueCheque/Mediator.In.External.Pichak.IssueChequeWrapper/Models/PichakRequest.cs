using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.External.Pichak.IssueChequeWrapper.Models
{
    public class PichakRequest
    {
        public List<Iteam> accountOwners { get; set; }
        public List<Iteam> receivers { get; set; }
        public List<SignerItem> signers { get; set; }
        public string sayadId { get; set; }
        public string serialNo { get; set; }
        public string seriesNo { get; set; }
        public string fromIban { get; set; }
        public long amount { get; set; }
        public string dueDate { get; set; }
        public string description { get; set; }
        public string toIban { get; set; }
        public string reason { get; set; }
        public string bankCode { get; set; }
        public string branchCode { get; set; }
        public int chequeType { get; set; }
        public int chequeMedia { get; set; }
        public int currency { get; set; }

        public static PichakRequest Set(AccountInfoResultData accountInfo, IssueChequeRequest issueChequeReq, string ownerBankCode, string samCode, DispatcherMessage dispatcherMessage)
        {
            if (accountInfo == null || issueChequeReq == null)
                return null;

            var accountOwners = issueChequeReq.AccountOwners ?? accountInfo.CustomerList.Where(c => accountInfo.CustomerPortions.Any(p => p.CustomerNumber == c.CustomerId)).Select(Iteam.Set).ToList();

            var randomRealCustomer = accountInfo.CustomerList.FirstOrDefault(f => f.CustomerType == CustomerType.RealCustomer || f.CustomerType == CustomerType.ForeignRealCustomer);
            var grantor = accountInfo.CustomerList.Where(c => accountInfo.CustomerPortions.Any(p => p.CustomerNumber == c.CustomerId
            && (c.CustomerType == CustomerType.ForeignLegalCustomer || c.CustomerType == CustomerType.LegalCustomer))).FirstOrDefault();

            var signers = issueChequeReq.Signers ?? issueChequeReq.IdentificationNumbersigners.Select(s => SignerItem.Set(accountInfo.CustomerList.FirstOrDefault(f => f.NationalId == s || f.NationalCode == s), randomRealCustomer, grantor)).ToList();

            // حقیقی هست یا حقوقی  از protion 
            // اگر حقوقی هست باید grantor داشته باشد 
            // grantor از 


            return new PichakRequest
            {
                sayadId = issueChequeReq.SayadId,
                serialNo = issueChequeReq.SerialNo,
                seriesNo = issueChequeReq.SeriesNo,
                amount = issueChequeReq.Amount,
                dueDate = issueChequeReq.DueDate,
                toIban = issueChequeReq.ToIban,
                reason = issueChequeReq.Reason,
                description = issueChequeReq.Description,
                currency = dispatcherMessage.ApiOptions["PichakCurrency"].ToSafeInt(),
                chequeType = issueChequeReq.ChequeType,
                chequeMedia = issueChequeReq.ChequeMedia,
                bankCode = ownerBankCode,
                branchCode = samCode,
                fromIban = string.IsNullOrEmpty(issueChequeReq.FromIban) ? accountInfo.Iban : issueChequeReq.FromIban,
                accountOwners = accountOwners,
                receivers = issueChequeReq.Receivers,
                signers = signers
            };
        }

        public static Dictionary<string, object> CalculatRequest(PichakRequest model)
        {
            try
            {

                if (model == null)
                    return null;

                var result = new Dictionary<string, object>
            {
                { "accountOwners",model.accountOwners },
                { "sayadId",model.sayadId},
                { "serialNo",model.serialNo},
                { "seriesNo",model.seriesNo},
                { "fromIban",model.fromIban},
                { "amount",model.amount},
                { "dueDate",model.dueDate},
                { "description",model.description},
                { "bankCode",model.bankCode},
                { "branchCode",model.branchCode},
                { "chequeType",model.chequeType},
                { "chequeMedia",model.chequeMedia},
                { "currency",model.currency}
            };
                var signerList = new List<object>();
                Dictionary<string, object> signer;
                foreach (var obj in model.signers)
                {
                    if (obj != null)
                    {
                        signer = new Dictionary<string, object>
                {
                    {"signer", obj.signer},
                    {"legalStamp", obj.legalStamp}
                };
                        if (obj.signGrantor != null)
                            signer.Add("signGrantor", obj.signGrantor);
                        signerList.Add(signer);
                    }
                }

                if (signerList.Any())
                    result.Add("signers", signerList);

                var recievers = new List<object>();
                foreach (var receiver in model.receivers)
                {
                    if (receiver != null)
                    {
                        var receiverobject = new Dictionary<string, object>
                        {
                            {"name", receiver.name},
                            {"idCode", receiver.idCode},
                            {"idType", receiver.idType}

                        };
                        if (!string.IsNullOrEmpty(receiver.shahabId))
                            receiverobject.Add("shahabId", receiver.shahabId);
                        recievers.Add(receiverobject);
                    }
                }

                if (recievers.Any())
                    result.Add("receivers", recievers);


                if (!string.IsNullOrEmpty(model.toIban))
                    result.Add("toIban", model.toIban);

                if (!string.IsNullOrEmpty(model.reason))
                    result.Add("reason", model.reason);

                return result;
            }
            catch (System.Exception ex)
            {
                throw;
            }
        }
    }

    public class SignerItem
    {
        public Iteam signer { get; set; }
        public Iteam signGrantor { get; set; }
        public int legalStamp { get; set; }

        public static SignerItem Set(Customer signerCustomer, Customer realCustomer, Customer signGrantor = null)
        {
            if (signerCustomer == null)
                return null;

            switch (signerCustomer.CustomerType)
            {
                case CustomerType.ForeignLegalCustomer:
                case CustomerType.LegalCustomer:
                    return SetLegal(signerCustomer, realCustomer);
                case CustomerType.ForeignRealCustomer:
                case CustomerType.RealCustomer:
                    return SetReal(signerCustomer, signGrantor);
                default:
                    return null;
            }
        }

        public static SignerItem SetReal(Customer realCustomer, Customer grantor = null)
        {
            if (grantor != null)
            {
                return new SignerItem
                {
                    signer = Iteam.SetReal(realCustomer),
                    signGrantor = Iteam.SetLegal(grantor),
                    legalStamp = 0
                };
            }
            return new SignerItem
            {
                signer = Iteam.SetReal(realCustomer),
                legalStamp = 0
            };
        }

        public static SignerItem SetLegal(Customer legalCustomer, Customer realCustomer)
        {
            return new SignerItem
            {
                signer = Iteam.SetReal(realCustomer),
                signGrantor = Iteam.SetLegal(legalCustomer),
                legalStamp = 1
            };
        }
    }

}
