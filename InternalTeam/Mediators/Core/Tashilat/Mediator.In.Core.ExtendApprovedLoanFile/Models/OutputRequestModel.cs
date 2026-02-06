using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.ExtendApprovedLoanFile.Models
{
    internal class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch)
        {
            string periodAmount = null, periodInterest = null, periodDate = null;

            if (inputRequest.PeriodAmount.AnyNotNull())
            {
                periodAmount = string.Join('#', inputRequest.PeriodAmount);
            }
            if (inputRequest.PeriodInterest.AnyNotNull())
            {
                periodInterest = string.Join('#', inputRequest.PeriodInterest);
            }
            if (inputRequest.PeriodDate.AnyNotNull())
            {
                periodDate = string.Join('#', inputRequest.PeriodDate);
            }

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""extend-approved-loanFile-wrapper"">
                                        <parameter key=""fileNumber"" value=""{inputRequest.FileNumber}"" />
                                        <parameter key=""extendDuration"" value=""{inputRequest.ExtendDuration}""/>
                                        <parameter key=""periodAmount"" value=""{periodAmount}"" />
                                        <parameter key=""periodInterest"" value=""{periodInterest}"" />
                                        <parameter key=""periodDate"" value=""{periodDate}"" />
                                        <parameter key=""location"" value=""{inputRequest.Location}"" />
                                        <parameter key=""paymentTypeCode"" value=""{inputRequest.PaymentTypeCode}"" />
                                        <parameter key=""approvedInstallmentCount"" value=""{inputRequest.ApprovedInstallmentCount}"" />
                                        <parameter key=""specialSanctionNumber"" value=""{inputRequest.SpecialSanctionNumber}"" />
                                        <parameter key=""serialNumber"" value=""{inputRequest.SerialNumber}"" />
                                        <parameter key=""preferedRate"" value=""{inputRequest.PreferedRate}"" />
                                        <parameter key=""approvalRefrence"" value=""{inputRequest.ApprovalRefrence}"" />
                                        <parameter key=""breakPeriod"" value=""{inputRequest.BreakPeriod}"" />
                                        <parameter key=""description"" value=""{inputRequest.Description}"" />
                                        <parameter key=""lifeInsuranceDepositNumber"" value=""{inputRequest.LifeInsuranceDepositNumber}"" />
                                 </usecase>
                            </usecases>
                        </list>";
        }
    }
}
