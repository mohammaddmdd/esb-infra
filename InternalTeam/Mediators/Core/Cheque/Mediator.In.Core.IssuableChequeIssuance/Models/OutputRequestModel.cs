namespace Mediator.In.Core.IssuableChequeIssuance.Models
{
    internal class OutputRequest
    {
        /// OutputModels : amount => Amount, wePodRequestedBranchCode => RequestedBranchCode, wePodPayeeDepositNumber => PayeeDepositNumber
        /// OutputModels : wePodPayeeDepositBillNumber => PayeeDepositBillNumber , causeTypeCode => CauseTypeCode, wePodHolderType =>HolderType,
        /// OutputModels : darVajh => DarVajh,wePodAcquireDepositNumber => AcquireDepositNumber, wePodAcquireDepositBillNumber => AcquireDepositBillNumber
        /// OutputModels : wePodAcquireIban => AcquireIban, wePodCommissionDepositNumber => CommissionDepositNumber, 
        /// OutputModels : wePodCommissionDepositBillNumber => CommissionDepositBillNumber, applicantName=>ApplicantName,applicantLastName=>ApplicantLastName
        /// OutputModels : applicantNationalCode=>ApplicantNationalCode,applicantShahabCode=>ApplicantShahabCode,applicantNationalityIsoCode=>ApplicantNationalityIsoCode
        /// OutputModels : applicantRealCustomer=>ApplicantRealCustomer,lawyerName=>LawyerName,lawyerLastName=>LawyerLastName,lawyerNationalCode=>LawyerNationalCode
        /// OutputModels : lawyerShahabCode => LawyerShahabCode, lawyerNationalityIsoCode=>LawyerNationalityIsoCode,lawyerRealCustomer=>LawyerRealCustomer
        /// OutputModels : wePodIdentifier => Identifier, wePodReturnPayeeDepositBillNumber=>ReturnPayeeDepositBillNumber, acquireInfos=>AcquireInfos
        public static string Create(InputRequest inputRequest, string AcquireInfos, CoreRequestSetting coreRequestSetting)
        {
            string xml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                            <usecases username=""{coreRequestSetting.Username}"" password=""{coreRequestSetting.Password}"" ip=""{coreRequestSetting.IP}"" currentBranch=""{coreRequestSetting.CurrentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                                <usecase name=""api-request-issuable-cheque-issuance"" subsystem=""cheque"" pattern=""api-request-issuable-cheque-issuance.txt"">
                                    <request no=""1"">
                                        <parameter type=""constant"" key=""amount"" value=""{inputRequest.Amount}""/>
                                        <parameter type=""constant"" key=""wePodRequestedBranchCode"" value=""{inputRequest.RequestedBranchCode}""/>
                                        <parameter type=""constant"" key=""wePodPayeeDepositNumber"" value=""{inputRequest.PayeeDepositNumber}""/>
                                        <parameter type=""constant"" key=""wePodPayeeDepositBillNumber"" value=""{inputRequest.PayeeDepositBillNumber}""/>
                                        <parameter type=""constant"" key=""causeTypeCode"" value=""{inputRequest.CauseTypeCode}""/>
                                        <parameter type=""constant"" key=""wePodHolderType"" value=""{inputRequest.HolderType}""/>
                                        <parameter type=""constant"" key=""darVajh"" value=""{inputRequest.DarVajh}""/>
                                        <parameter type=""constant"" key=""wePodAcquireDepositNumber"" value=""{inputRequest.AcquireDepositNumber}""/>
                                        <parameter type=""constant"" key=""wePodAcquireDepositBillNumber"" value=""{inputRequest.AcquireDepositBillNumber}""/>
                                        <parameter type=""constant"" key=""wePodAcquireIban"" value=""{inputRequest.AcquireIban}""/>
                                        <parameter type=""constant"" key=""wePodCommissionDepositNumber"" value=""{inputRequest.CommissionDepositNumber}""/>
                                        <parameter type=""constant"" key=""wePodCommissionDepositBillNumber"" value=""{inputRequest.CommissionDepositBillNumber}""/>
                                        <parameter type=""constant"" key=""applicantName"" value=""{inputRequest.ApplicantName}""/>
                                        <parameter type=""constant"" key=""applicantLastName"" value=""{inputRequest.ApplicantLastName}""/>
                                        <parameter type=""constant"" key=""applicantNationalCode"" value=""{inputRequest.ApplicantNationalCode}""/>
                                        <parameter type=""constant"" key=""applicantShahabCode"" value=""{inputRequest.ApplicantShahabCode}""/>
                                        <parameter type=""constant"" key=""applicantNationalityIsoCode"" value=""{inputRequest.ApplicantNationalityIsoCode}""/>
                                        <parameter type=""constant"" key=""applicantRealCustomer"" value=""{inputRequest.ApplicantRealCustomer}""/>
                                        <parameter type=""constant"" key=""lawyerName"" value=""{inputRequest.LawyerName}""/>
                                        <parameter type=""constant"" key=""lawyerLastName"" value=""{inputRequest.LawyerLastName}""/>
                                        <parameter type=""constant"" key=""lawyerNationalCode"" value=""{inputRequest.LawyerNationalCode}""/>
                                        <parameter type=""constant"" key=""lawyerShahabCode"" value=""{inputRequest.LawyerShahabCode}""/>
                                        <parameter type=""constant"" key=""lawyerNationalityIsoCode"" value=""{inputRequest.LawyerNationalityIsoCode}""/>
                                        <parameter type=""constant"" key=""lawyerRealCustomer"" value=""{inputRequest.LawyerRealCustomer}""/>
                                        <parameter type=""constant"" key=""wePodIdentifier"" value=""{inputRequest.Identifier}""/>
                                        <parameter type=""constant"" key=""wePodReturnPayeeDepositBillNumber"" value=""{inputRequest.ReturnPayeeDepositBillNumber}""/>
                                        <parameter type=""constant"" key=""acquireInfos"" value=""{AcquireInfos}""/>
                                        ";

           
            xml += @"</request>
                     </usecase>
                 </usecases>
             </list>";


            return xml;
        }
    }
}
