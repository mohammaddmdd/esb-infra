using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.AddChequeAssurance.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            string outputRequest = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""add-cheque-assurance"">
                                    <parameter key=""customerNo"" value=""{inputRequest.CustomerNumber}""/>
                                    <parameter key=""assuranceTypeCode"" value=""{inputRequest.AssuranceTypeCode}""/>
                                    <parameter key=""price"" value=""{inputRequest.Amount}""/>
                                    <parameter key=""mortgageDuration"" value=""{inputRequest.MortgageDuration}""/>
                                    <parameter key=""mortgageStartDate"" value=""{inputRequest.MortgageStartDate}""/>
                                    <parameter key=""branchCode"" value=""{inputRequest.BranchCode}""/>
                                    <parameter key=""chequeNumber"" value=""{inputRequest.ChequeNumber}""/>
                                    <parameter key=""chequeUsableAmount"" value=""{inputRequest.ChequeUsableAmount}""/>
                                    <parameter key=""bankCode"" value=""{inputRequest.BankCode}""/>
                                    {GenerateRelatedFileNumber(inputRequest.RelatedFileNumber)}
                                    {GenerateIsSpecial(inputRequest.IsSpecial)}
                                    {GenerateAttCode(inputRequest.AttCode)}
                                    {GenerateAttValue(inputRequest.AttValue)}
                                    {GenerateOwners(inputRequest.Owners)}
                                    {GenerateEndorsers(inputRequest.Endorsers)}
                                    {GenerateSigners(inputRequest.Signers)} 
                                    {GenerateUniqueTrackingCode(inputRequest.UniqueTrackingCode)}
                                </usecase>
                            </usecases>
                        </list>";

            return outputRequest;
        }
        private static string GenerateRelatedFileNumber(string relatedFileNumber)
        {
            if (string.IsNullOrEmpty(relatedFileNumber))
                return string.Empty;
            return $@"<parameter key=""relatedFileNumber"" value=""{relatedFileNumber}""/>";
        }
        private static string GenerateUniqueTrackingCode(string UniqueTrackingCode)
        {
            if (string.IsNullOrEmpty(UniqueTrackingCode))
                return string.Empty;
            return $@"<parameter key=""uniqueTrackingCode"" value=""{UniqueTrackingCode}""/>";
        }
        private static string GenerateIsSpecial(bool? isSpecial)
        {
            if (!isSpecial.HasValue)
                return string.Empty;
            return $@"<parameter key=""isSpecial"" value=""{isSpecial.ToString()?.ToLower()}""/>";
        }
        private static string GenerateAttCode(List<string> attCode)
        {
            if (attCode == null || !attCode.Any())
                return string.Empty;
            return $@"<parameter key=""attCode"" value=""{string.Join("#", attCode)}""/>";
        }
        private static string GenerateAttValue(List<string> attValue)
        {
            if (attValue == null || !attValue.Any())
                return string.Empty;
            return $@"<parameter key=""attValue"" value=""{string.Join("#", attValue)}""/>";
        }
        private static string GenerateOwners(List<Detail> owners)
        {
            if (owners == null || !owners.Any())
                return string.Empty;

            return $@"<parameter key=""ownerCustomerNumber"" value=""{string.Join("#", owners.Select(x => x.CustomerNumber)).ToSafeString()}""/>
                      <parameter key=""ownerFullName"" value=""{string.Join("#", owners.Select(x => x.FullName)).ToSafeString()}""/>
                      <parameter key=""ownerFatherName"" value=""{string.Join("#", owners.Select(x => x.FatherName)).ToSafeString()}""/>
                      <parameter key=""ownerBirthDate"" value=""{string.Join("#", owners.Select(x => x.BirthDate)).ToSafeString()}""/>
                      <parameter key=""ownerIdentityNumber"" value=""{string.Join("#", owners.Select(x => x.IdentityNumber)).ToSafeString()}""/>
                      <parameter key=""ownerRegistrationPlace"" value=""{string.Join("#", owners.Select(x => x.RegistrationPlace)).ToSafeString()}""/>
                      <parameter key=""ownerNationalCode"" value=""{string.Join("#", owners.Select(x => x.NationalCode)).ToSafeString()}""/>
                      <parameter key=""ownerJob"" value=""{string.Join("#", owners.Select(x => x.Job)).ToSafeString()}""/>
                      <parameter key=""ownerPostalCode"" value=""{string.Join("#", owners.Select(x => x.PostalCode)).ToSafeString()}""/>
                      <parameter key=""ownerAddress"" value=""{string.Join("#", owners.Select(x => x.Address)).ToSafeString()}""/>";
        }

        private static string GenerateSigners(List<Detail> signers)
        {
            if (signers == null || !signers.Any())
                return string.Empty;

            return $@"<parameter key=""chequeSignatoryCustomerNumber"" value=""{string.Join("#", signers.Select(x => x.CustomerNumber)).ToSafeString()}""/>
                      <parameter key=""chequeSignatoryFullName"" value=""{string.Join("#", signers.Select(x => x.FullName)).ToSafeString()}""/>
                      <parameter key=""chequeSignatoryFatherName"" value=""{string.Join("#", signers.Select(x => x.FatherName)).ToSafeString()}""/>
                      <parameter key=""chequeSignatoryBirthDate"" value=""{string.Join("#", signers.Select(x => x.BirthDate)).ToSafeString()}""/>
                      <parameter key=""chequeSignatoryIdentityNumber"" value=""{string.Join("#", signers.Select(x => x.IdentityNumber)).ToSafeString()}""/>
                      <parameter key=""chequeSignatoryRegistrationPlace"" value=""{string.Join("#", signers.Select(x => x.RegistrationPlace)).ToSafeString()}""/>
                      <parameter key=""chequeSignatoryNationalCode"" value=""{string.Join("#", signers.Select(x => x.NationalCode)).ToSafeString()}""/>
                      <parameter key=""chequeSignatoryAddress"" value=""{string.Join("#", signers.Select(x => x.Address)).ToSafeString()}""/>
                      <parameter key=""chequeSignatoryPostalCode"" value=""{string.Join("#", signers.Select(x => x.PostalCode)).ToSafeString()}""/>
                      <parameter key=""chequeSignatoryJob"" value=""{string.Join("#", signers.Select(x => x.Job)).ToSafeString()}""/>";
        }

        private static string GenerateEndorsers(List<Detail> endorsers)
        {
            if (endorsers == null || !endorsers.Any())
                return string.Empty;

            return $@"<parameter key=""chequeEndorserCustomerNumber"" value=""{string.Join("#", endorsers.Select(x => x.CustomerNumber)).ToSafeString()}""/>
                      <parameter key=""chequeEndorserFullName"" value=""{string.Join("#", endorsers.Select(x => x.FullName)).ToSafeString()}""/>
                      <parameter key=""chequeEndorserFatherName"" value=""{string.Join("#", endorsers.Select(x => x.FatherName)).ToSafeString()}""/>
                      <parameter key=""chequeEndorserBirthDate"" value=""{string.Join("#", endorsers.Select(x => x.BirthDate)).ToSafeString()}""/>
                      <parameter key=""chequeEndorserIdentityNumber"" value=""{string.Join("#", endorsers.Select(x => x.IdentityNumber)).ToSafeString()}""/>
                      <parameter key=""chequeEndorserRegistrationPlace"" value=""{string.Join("#", endorsers.Select(x => x.RegistrationPlace)).ToSafeString()}""/>
                      <parameter key=""chequeEndorserNationalCode"" value=""{string.Join("#", endorsers.Select(x => x.NationalCode)).ToSafeString()}""/>
                      <parameter key=""chequeEndorserAddress"" value=""{string.Join("#", endorsers.Select(x => x.Address)).ToSafeString()}""/>
                      <parameter key=""chequeEndorserPostalCode"" value=""{string.Join("#", endorsers.Select(x => x.PostalCode)).ToSafeString()}""/>
                      <parameter key=""chequeEndorserJob"" value=""{string.Join("#", endorsers.Select(x => x.Job)).ToSafeString()}""/>";
        }
    }
}
