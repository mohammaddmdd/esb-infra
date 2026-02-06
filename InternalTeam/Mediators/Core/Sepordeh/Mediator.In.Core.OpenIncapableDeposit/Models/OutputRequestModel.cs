using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace Mediator.In.Core.OpenIncapableDeposit.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, string transactionId)
        {
            var stringBuilder = new StringBuilder();

            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            stringBuilder.Append($@"<?xml version=""1.0"" encoding=""UTF-8""?>
            <list>
                <usecases username=""{username}"" password=""{password}"" currentBranch=""{currentBranch}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                    <usecase pattern=""open-simple-incapable-deposit.txt"" subsystem=""deposit"" name=""open-simple-incapable-deposit"" transactionId=""{transactionId}"">
                    <request no=""1""/>");

            for (int i = 0; i < inputRequestModel.CustomerInfo.Count(); i++)
            {
                stringBuilder.Append(@$"<request no=""2"">
                    <parameter key=""customerNumber"" value=""{inputRequestModel.CustomerInfo[i].CustomerNumber}"" type=""constant""/>
                    <parameter key=""portion"" value=""{inputRequestModel.CustomerInfo[i].Portion}"" type=""constant""/>
                    <parameter key=""relationType"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = '{inputRequestModel.CustomerInfo[i].RelationType}'"" type=""query""/>
                    </request>");
            }

            if (inputRequestModel.SignInfo.AnyNotNull())
            {
                for (int i = 0; i < inputRequestModel.SignInfo.Count(); i++)
                {
                    var customer = inputRequestModel.CustomerInfo.FirstOrDefault(c => c.CustomerNumber == inputRequestModel.SignInfo[i].NewSignatures);

                    stringBuilder.Append(@$"<request no=""2"">
                        <parameter key=""signType"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = '{inputRequestModel.SignInfo[i].SignType}'"" type=""query""/>
                        <parameter key=""customerNumber"" value=""{inputRequestModel.SignInfo[i].NewSignatures}"" type=""constant""/>
                        <parameter key=""newSignatures"" value=""select max(idf.id) from Customer c left outer join c.identificationDocs idf where idf.identificationDocsType=(select id from ConstantCategoryElement where code='SIGNATURE_AND_STAMP') and c.customerNumber={inputRequestModel.SignInfo[i].NewSignatures}"" type=""query""/>
                        <parameter key=""portion"" value=""{customer?.Portion.ToSafeInt()}"" type=""constant""/>
                        <parameter key=""relationType"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = '{inputRequestModel.SignInfo[i].RelationType ?? "depositSignerRelationType"}'"" type=""query""/>
                        </request>");
                }
            }

            if (!inputRequestModel.DesDepositInfo.AnyNotNull())
            {
                stringBuilder.Append(@$"<request no=""3"">
                <parameter key=""depositType"" value=""{inputRequestModel.DepositType}"" type=""constant""/>   
                <parameter key=""currency"" value=""select c.id from Currency as c where c.swiftInfo.swiftCode='{inputRequestModel.Currency}'"" type=""query""/> 
                <parameter key=""withdrawTool"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = '{inputRequestModel.WithdrawTool}'"" type=""query""/> 
                <parameter key=""currencyIsoCode"" value=""select s.isoCode from SwiftInfo as s where s.swiftCode='{inputRequestModel.CurrencyIsoCode}'"" type=""query""/>"); 

                if (inputRequestModel.InterestDepositDay != null)
                    stringBuilder.Append(@$"<parameter key=""interestDepositDay"" value=""{inputRequestModel.InterestDepositDay}"" type=""constant""/>");

                if (!string.IsNullOrEmpty(inputRequestModel.SourceDeposit))
                    stringBuilder.Append(@$"<parameter key=""sourceDeposit"" value=""{inputRequestModel.SourceDeposit}"" type=""constant""/>"); 

                if (!string.IsNullOrEmpty(inputRequestModel.Amount))
                    stringBuilder.Append(@$"<parameter key=""amount"" value=""{inputRequestModel.Amount}"" type=""constant""/>"); 

                if (!string.IsNullOrEmpty(inputRequestModel.OpenerBranch))
                    stringBuilder.Append(@$"<parameter key=""openerBranch"" value=""{inputRequestModel.OpenerBranch}"" type=""constant""/>");

                if (!string.IsNullOrEmpty(inputRequestModel.CauseTypeCode))
                    stringBuilder.Append($@"<parameter key=""causeTypeCode"" value=""{inputRequestModel.CauseTypeCode}"" type=""constant""/>");

                stringBuilder.Append($@"</request>");
            }

            else if (inputRequestModel.DesDepositInfo.AnyNotNull())
            {
                stringBuilder.Append(@$"<request no=""3"">
                      <parameter key=""depositType"" value=""{inputRequestModel.DepositType}"" type=""constant""/>
                      <parameter key=""currency"" value=""select c.id from Currency as c where c.swiftInfo.swiftCode='{inputRequestModel.Currency}'"" type=""query""/>
                      <parameter key=""withdrawTool"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = '{inputRequestModel.WithdrawTool}'"" type=""query""/>
                      <parameter key=""currencyIsoCode"" value=""select s.isoCode from SwiftInfo as s where s.swiftCode='{inputRequestModel.CurrencyIsoCode}'"" type=""query""/>");

                if (inputRequestModel.InterestDepositDay != null)
                    stringBuilder.Append(@$"<parameter key=""interestDepositDay"" value=""{inputRequestModel.InterestDepositDay}"" type=""constant""/>");

                if (!string.IsNullOrEmpty(inputRequestModel.SourceDeposit))
                    stringBuilder.Append(@$"<parameter key=""sourceDeposit"" value=""{inputRequestModel.SourceDeposit}"" type=""constant""/>");

                if (!string.IsNullOrEmpty(inputRequestModel.Amount))
                    stringBuilder.Append(@$"<parameter key=""amount"" value=""{inputRequestModel.Amount}"" type=""constant""/>");

                if (!string.IsNullOrEmpty(inputRequestModel.OpenerBranch))
                    stringBuilder.Append(@$"<parameter key=""openerBranch"" value=""{inputRequestModel.OpenerBranch}"" type=""constant""/>");

                if (!string.IsNullOrEmpty(inputRequestModel.CauseTypeCode))
                    stringBuilder.Append($@"<parameter key=""causeTypeCode"" value=""{inputRequestModel.CauseTypeCode}"" type=""constant""/>");

                if (inputRequestModel.DesDepositInfo.All(x=> !string.IsNullOrEmpty(x.DestinationEntity)))
                    stringBuilder.Append($@"<parameter key=""destinationEntity"" value=""{string.Join("#", inputRequestModel.DesDepositInfo.Select(t => t.DestinationEntity)).TrimEnd('#')}"" type=""constant""/>"); 

                if (inputRequestModel.DesDepositInfo.All(x => !string.IsNullOrEmpty(x.DestinationTypeCode)))
                    stringBuilder.Append($@"<parameter key=""destinationTypeCode"" value=""{string.Join("#", inputRequestModel.DesDepositInfo.Select(t=>t.DestinationTypeCode)).TrimEnd('#')}"" type=""constant""/>"); 

                if (inputRequestModel.DesDepositInfo.All(x => !string.IsNullOrEmpty(x.InterestDepositPercent)))
                    stringBuilder.Append($@"<parameter key=""interestDepositPercent"" value=""{string.Join("#", inputRequestModel.DesDepositInfo.Select(t => t.InterestDepositPercent)).TrimEnd('#')}"" type=""constant""/>"); 

                if (inputRequestModel.DesDepositInfo.All(x => !string.IsNullOrEmpty(x.CloseDestDepositNumber)))
                    stringBuilder.Append($@"<parameter key=""closeDestDepositNumber"" value=""{string.Join("#", inputRequestModel.DesDepositInfo.Select(t => t.CloseDestDepositNumber)).TrimEnd('#')}"" type=""constant""/>"); 

                if (inputRequestModel.DesDepositInfo.All(x => !string.IsNullOrEmpty(x.CloseDepositPercent)))
                    stringBuilder.Append($@"<parameter key=""closeDepositPercent"" value=""{string.Join("#", inputRequestModel.DesDepositInfo.Select(t => t.CloseDepositPercent)).TrimEnd('#')}"" type=""constant""/>"); 

                if (inputRequestModel.DesDepositInfo.All(x => !string.IsNullOrEmpty(x.InterestDestDepositNumber)))
                    stringBuilder.Append($@"<parameter key=""interestDestDepositNumber"" value=""{string.Join("#", inputRequestModel.DesDepositInfo.Select(t => t.InterestDestDepositNumber)).TrimEnd('#')}"" type=""constant""/>"); 


                stringBuilder.Append($@"</request>");
             
            }
                
                stringBuilder.Append($@"</usecase>
                            </usecases>
                        </list>");
                return stringBuilder.ToString();
            }

            //private static string CreateCustomerInfoRequestNo(InputRequestModel inputRequestModel, InputRequestModel inputRequest)
            //{

            //    return result;
            //}

            //private static string CreateSignInfoRequestNo(InputRequestModel inputRequestModel, InputRequestModel inputRequest)
            //{
            //    var result = $@"";
            //    if (inputRequest.SignInfo == null || inputRequest.SignInfo.Any())
            //        return result;

            //    for (int i = 0; i < inputRequest.SignInfo.Count(); i++)
            //    {
            //        result += @$"<request no=""2"">
            //        <parameter key=""signType"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = '{inputRequest.SignInfo[i].SignType}'"" type=""query""/>
            //        <parameter key=""customerNumber"" value=""{inputRequest.SignInfo[i].NewSignatures}"" type=""constant""/>
            //        <parameter key=""newSignatures"" value=""select max(idf.id) from Customer c left outer join c.identificationDocs idf where idf.identificationDocsType=(select id from ConstantCategoryElement where code='SIGNATURE_AND_STAMP') and c.customerNumber={inputRequest.SignInfo[i].NewSignatures}"" type=""query""/>
            //        <parameter key=""portion"" value=""0"" type=""constant""/>
            //        <parameter key=""relationType"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = 'depositSignerRelationType'"" type=""query""/>
            //    </request>";
            //    }
            //    return result;
            //}

            //private static string CreateOtherRequestNo(InputRequestModel inputRequestModel, InputRequestModel inputRequest)
            //{
            //    var result = $@"";
            //    if (inputRequest.DesDepositInfo == null || !inputRequest.DesDepositInfo.Any())
            //        return result += @$"<request no=""3"">
            //    <parameter key=""depositType"" value=""{inputRequestModel.DepositType}"" type=""constant""/>
            //    <parameter key=""currency"" value=""select c.id from Currency as c where c.swiftInfo.swiftCode='{inputRequestModel.Currency}'"" type=""query""/>
            //    <parameter key=""withdrawTool"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = '{inputRequestModel.WithdrawTool}'"" type=""query""/>
            //    <parameter key=""currencyIsoCode"" value=""select s.isoCode from SwiftInfo as s where s.swiftCode='{inputRequestModel.CurrencyIsoCode}'"" type=""query""/>
            //    <parameter key=""interestDepositDay"" value=""{inputRequestModel.InterestDepositDay}"" type=""constant""/>
            //    <parameter key=""sourceDeposit"" value=""{inputRequest.SourceDeposit}"" type=""constant""/>
            //    <parameter key=""amount"" value=""{inputRequest.Amount}"" type=""constant""/>
            //    <parameter key=""openerBranch"" value=""{inputRequest.OpenerBranch}"" type=""constant""/>            
            //</request>";

            //    for (int i = 0; i < inputRequest.DesDepositInfo.Count(); i++)
            //    {
            //        result += @$"<request no=""3"">
            //    <parameter key=""depositType"" value=""{inputRequestModel.DepositType}"" type=""constant""/>
            //    <parameter key=""currency"" value=""select c.id from Currency as c where c.swiftInfo.swiftCode='{inputRequestModel.Currency}'"" type=""query""/>
            //    <parameter key=""withdrawTool"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = '{inputRequestModel.WithdrawTool}'"" type=""query""/>
            //    <parameter key=""currencyIsoCode"" value=""select s.isoCode from SwiftInfo as s where s.swiftCode='{inputRequestModel.CurrencyIsoCode}'"" type=""query""/>
            //    <parameter key=""destinationEntity"" value=""{inputRequestModel.DesDepositInfo[i].DestinationEntity}"" type=""constant""/>
            //    <parameter key=""destinationTypeCode"" value=""{inputRequestModel.DesDepositInfo[i].DestinationTypeCode}"" type=""constant""/>
            //    <parameter key=""interestDepositPercent"" value=""{inputRequestModel.DesDepositInfo[i].InterestDepositPercent}"" type=""constant""/>
            //    <parameter key=""interestDepositDay"" value=""{inputRequestModel.InterestDepositDay}"" type=""constant""/>
            //    <parameter key=""closeDestDepositNumber"" value=""{inputRequestModel.DesDepositInfo[i].CloseDestDepositNumber}"" type=""constant""/>
            //    <parameter key=""closeDepositPercent"" value=""{inputRequestModel.DesDepositInfo[i].CloseDepositPercent}"" type=""constant""/>
            //    <parameter key=""interestDestDepositNumber"" value=""{inputRequest.DesDepositInfo[i].InterestDestDepositNumber}"" type=""constant""/>
            //    <parameter key=""sourceDeposit"" value=""{inputRequest.SourceDeposit}"" type=""constant""/>
            //    <parameter key=""amount"" value=""{inputRequest.Amount}"" type=""constant""/>
            //    <parameter key=""openerBranch"" value=""{inputRequest.OpenerBranch}"" type=""constant""/>            
            //</request>";
            //    }
            //    return result;
            //}
        }
    }
