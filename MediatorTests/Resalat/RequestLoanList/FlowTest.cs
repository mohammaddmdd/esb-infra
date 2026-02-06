using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.RequestLoanList
{
    public class FlowTest : MediatorInitializer<Mediator.Hamyari.RequestLoanList.Mediator>
    {
        [Fact]
        public async Task Mediator_WithValidData_ReturnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""FromDate"": ""1399/11/02"",
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""CustomerNum"":""401078"",
                                                                    ""PageNumber"":1,
                                                                    ""PageSize"":10,
                                                                    }");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.EndPointResponse = @"[
{""customer"":{""name"":""یوزر خفن"",""number"":""401078""},""coreLoanType"":{""status"":0,""name"":""303030"",""code"":""3030""},""breakPeriod"":30,""coreEconomicSectionType"":{""status"":0,""name"":""ازدواج"",""code"":""4-4""},""amount"":""20000000"",""depositNumber"":""223.8000.2595.1"",""reasonId"":""1"",""duration"":1,""swiftCode"":""IRR"",""coreResourceType"":null,""sectionId"":""0"",""description"":""api test"",""installmentCount"":1,""installmentPeriod"":1,""ruleDepositNumber"":"""",""grantDepositNumber"":""888.204.139612.1"",""rate"":""0"",""bonusRate"":""0"",""manualCode"":""122"",""grantConditionType"":2,""loanScoreType"":2,""validationCode"":""123"",""loanWagePercent"":""0"",""requirementMoneyPercent"":""0"",""signatureDate"":null,""signaturyIp"":null,""lifeInsurance"":true,""depositToOther"":true,""coreState"":""Unknown"",""state"":25,""createTime"":""1399/11/18 - 12:34:39"",""stateTime"":""1399/11/18 - 12:34:39"",""comment"":null,""agentBranchCode"":""2"",""serialNumber"":""2102/118394"",""creatorPanelType"":""EsbCustomerPishkhan"",""approverSupervisor"":null,""project"":{""status"":0,""name"":""توسعه کتابخوانی"",""code"":""1000""},""banker"":null,""creatorKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""creatorHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""creatorDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""referenceKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""referenceHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""referenceDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""requestVersion"":475235},{""customer"":{""name"":""یوزر خفن"",""number"":""401078""},""coreLoanType"":{""status"":0,""name"":""303030"",""code"":""3030""},""breakPeriod"":12,""coreEconomicSectionType"":{""status"":0,""name"":""خرید کالای اساسی"",""code"":""4-3""},""amount"":""100"",""depositNumber"":""223.8000.2595.1"",""reasonId"":""10"",""duration"":12,""swiftCode"":""IRR"",""coreResourceType"":{""status"":0,""name"":""آقاي آرمينی محمدی351003"",""code"":""1111""},""sectionId"":""0"",""description"":""test"",""installmentCount"":12,""installmentPeriod"":1,""ruleDepositNumber"":""319.100.2599.3"",""grantDepositNumber"":""888.204.139612.1"",""rate"":""35"",""bonusRate"":""2"",""manualCode"":""2"",""grantConditionType"":1,""loanScoreType"":1,""validationCode"":""1212"",""loanWagePercent"":""1"",""requirementMoneyPercent"":""1"",""signatureDate"":null,""signaturyIp"":null,""lifeInsurance"":false,""depositToOther"":false,""coreState"":""Unknown"",""state"":29,""createTime"":""1399/11/18 - 08:44:08"",""stateTime"":""1399/11/18 - 08:57:54"",""comment"":""لغو توسط مشتری"",""agentBranchCode"":""2"",""serialNumber"":""2102/118392"",""creatorPanelType"":""EsbCustomerPishkhan"",""approverSupervisor"":null,""project"":{""status"":0,""name"":""توسعه کتابخوانی"",""code"":""1000""},""banker"":null,""creatorKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""creatorHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""creatorDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""referenceKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""referenceHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""referenceDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""requestVersion"":475233},{""customer"":{""name"":""یوزر خفن"",""number"":""401078""},""coreLoanType"":{""status"":0,""name"":""303030"",""code"":""3030""},""breakPeriod"":12,""coreEconomicSectionType"":{""status"":0,""name"":""خرید کالای اساسی"",""code"":""4-3""},""amount"":""100"",""depositNumber"":""223.8000.2595.1"",""reasonId"":""10"",""duration"":12,""swiftCode"":""IRR"",""coreResourceType"":{""status"":0,""name"":""آقاي آرمينی محمدی351003"",""code"":""1111""},""sectionId"":""0"",""description"":""test1"",""installmentCount"":12,""installmentPeriod"":1,""ruleDepositNumber"":""319.100.2599.3"",""grantDepositNumber"":""888.204.139612.1"",""rate"":""35"",""bonusRate"":""2"",""manualCode"":""2"",""grantConditionType"":1,""loanScoreType"":1,""validationCode"":""1212"",""loanWagePercent"":""1"",""requirementMoneyPercent"":""1"",""signatureDate"":null,""signaturyIp"":null,""lifeInsurance"":false,""depositToOther"":false,""coreState"":""Unknown"",""state"":27,""createTime"":""1399/11/18 - 08:29:16"",""stateTime"":""1399/11/19 - 23:46:19"",""comment"":null,""agentBranchCode"":""2"",""serialNumber"":""2102/118389"",""creatorPanelType"":""EsbCustomerPishkhan"",""approverSupervisor"":null,""project"":{""status"":0,""name"":""توسعه کتابخوانی"",""code"":""1000""},""banker"":{""status"":0,""name"":""نعمت اله کلانتري"",""code"":""300""},""creatorKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""creatorHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""creatorDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""referenceKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""referenceHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""referenceDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""requestVersion"":475271},{""customer"":{""name"":""یوزر خفن"",""number"":""401078""},""coreLoanType"":{""status"":0,""name"":""303030"",""code"":""3030""},""breakPeriod"":30,""coreEconomicSectionType"":{""status"":0,""name"":""ازدواج"",""code"":""4-4""},""amount"":""20000000"",""depositNumber"":""223.8000.2595.1"",""reasonId"":""1"",""duration"":1,""swiftCode"":""IRR"",""coreResourceType"":{""status"":0,""name"":""آقاي آرمينی محمدی351003"",""code"":""1111""},""sectionId"":""0"",""description"":""api test"",""installmentCount"":1,""installmentPeriod"":1,""ruleDepositNumber"":"""",""grantDepositNumber"":""888.204.139612.1"",""rate"":""0"",""bonusRate"":""0"",""manualCode"":""122"",""grantConditionType"":2,""loanScoreType"":2,""validationCode"":""123"",""loanWagePercent"":""0"",""requirementMoneyPercent"":""0"",""signatureDate"":""2021-02-03T09:15:49.763"",""signaturyIp"":""10.20.152.35"",""lifeInsurance"":true,""depositToOther"":true,""coreState"":""Unknown"",""state"":29,""createTime"":""1399/11/14 - 16:26:30"",""stateTime"":""1399/11/15 - 17:59:50"",""comment"":""sign or cancel"",""agentBranchCode"":""2"",""serialNumber"":""2102/118387"",""creatorPanelType"":""EsbCustomerPishkhan"",""approverSupervisor"":null,""project"":{""status"":0,""name"":""توسعه کتابخوانی"",""code"":""1000""},""banker"":{""status"":0,""name"":""نعمت اله کلانتري"",""code"":""300""},""creatorKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""creatorHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""creatorDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""referenceKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""referenceHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""referenceDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""requestVersion"":475216},{""customer"":{""name"":""یوزر خفن"",""number"":""401078""},""coreLoanType"":{""status"":0,""name"":""303030"",""code"":""3030""},""breakPeriod"":30,""coreEconomicSectionType"":{""status"":0,""name"":""ازدواج"",""code"":""4-4""},""amount"":""20000000"",""depositNumber"":""223.8000.2595.1"",""reasonId"":""1"",""duration"":1,""swiftCode"":""IRR"",""coreResourceType"":{""status"":0,""name"":""آقاي آرمينی محمدی351003"",""code"":""1111""},""sectionId"":""0"",""description"":""api test"",""installmentCount"":1,""installmentPeriod"":1,""ruleDepositNumber"":"""",""grantDepositNumber"":""888.204.139612.1"",""rate"":""0"",""bonusRate"":""0"",""manualCode"":""122"",""grantConditionType"":2,""loanScoreType"":2,""validationCode"":""123"",""loanWagePercent"":""0"",""requirementMoneyPercent"":""0"",""signatureDate"":""2021-02-03T09:20:23.183"",""signaturyIp"":""10.20.152.35"",""lifeInsurance"":true,""depositToOther"":true,""coreState"":""ApproveLoan"",""state"":2,""createTime"":""1399/11/14 - 16:26:29"",""stateTime"":""1399/11/26 - 16:42:46"",""comment"":null,""agentBranchCode"":""2"",""serialNumber"":""2102/118386"",""creatorPanelType"":""EsbCustomerPishkhan"",""approverSupervisor"":null,""project"":{""status"":0,""name"":""توسعه کتابخوانی"",""code"":""1000""},""banker"":{""status"":0,""name"":""نعمت اله کلانتري"",""code"":""300""},""creatorKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""creatorHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""creatorDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""referenceKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""referenceHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""referenceDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""requestVersion"":491071},{""customer"":{""name"":""یوزر خفن"",""number"":""401078""},""coreLoanType"":{""status"":0,""name"":""303030"",""code"":""3030""},""breakPeriod"":30,""coreEconomicSectionType"":{""status"":0,""name"":""ازدواج"",""code"":""4-4""},""amount"":""20000000"",""depositNumber"":""223.8000.2595.1"",""reasonId"":""1"",""duration"":1,""swiftCode"":""IRR"",""coreResourceType"":{""status"":0,""name"":""آقاي آرمينی محمدی351003"",""code"":""1111""},""sectionId"":""0"",""description"":""api test"",""installmentCount"":1,""installmentPeriod"":1,""ruleDepositNumber"":"""",""grantDepositNumber"":""888.204.139612.1"",""rate"":""0"",""bonusRate"":""0"",""manualCode"":""122"",""grantConditionType"":2,""loanScoreType"":2,""validationCode"":""123"",""loanWagePercent"":""0"",""requirementMoneyPercent"":""0"",""signatureDate"":""2021-02-03T14:29:55.82"",""signaturyIp"":""10.20.152.35"",""lifeInsurance"":true,""depositToOther"":true,""coreState"":""Unknown"",""state"":29,""createTime"":""1399/11/14 - 16:26:28"",""stateTime"":""1399/11/15 - 17:57:51"",""comment"":""sign or cancel"",""agentBranchCode"":""2"",""serialNumber"":""2102/118385"",""creatorPanelType"":""EsbCustomerPishkhan"",""approverSupervisor"":null,""project"":{""status"":0,""name"":""توسعه کتابخوانی"",""code"":""1000""},""banker"":{""status"":0,""name"":""نعمت اله کلانتري"",""code"":""300""},""creatorKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""creatorHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""creatorDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""referenceKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""referenceHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""referenceDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""requestVersion"":475215},{""customer"":{""name"":""یوزر خفن"",""number"":""401078""},""coreLoanType"":{""status"":0,""name"":""303030"",""code"":""3030""},""breakPeriod"":30,""coreEconomicSectionType"":{""status"":0,""name"":""ازدواج"",""code"":""4-4""},""amount"":""20000000"",""depositNumber"":""223.8000.2595.1"",""reasonId"":""1"",""duration"":1,""swiftCode"":""IRR"",""coreResourceType"":{""status"":0,""name"":""آقاي آرمينی محمدی351003"",""code"":""1111""},""sectionId"":""0"",""description"":""api test"",""installmentCount"":1,""installmentPeriod"":1,""ruleDepositNumber"":"""",""grantDepositNumber"":""888.204.139612.1"",""rate"":""0"",""bonusRate"":""0"",""manualCode"":""122"",""grantConditionType"":2,""loanScoreType"":2,""validationCode"":""123"",""loanWagePercent"":""0"",""requirementMoneyPercent"":""0"",""signatureDate"":null,""signaturyIp"":null,""lifeInsurance"":true,""depositToOther"":true,""coreState"":""Unknown"",""state"":30,""createTime"":""1399/11/14 - 16:26:27"",""stateTime"":""1399/11/16 - 10:25:17"",""comment"":null,""agentBranchCode"":""2"",""serialNumber"":""2102/118384"",""creatorPanelType"":""EsbCustomerPishkhan"",""approverSupervisor"":null,""project"":{""status"":0,""name"":""توسعه کتابخوانی"",""code"":""1000""},""banker"":{""status"":0,""name"":""نعمت اله کلانتري"",""code"":""300""},""creatorKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""creatorHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""creatorDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""referenceKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""referenceHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""referenceDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""requestVersion"":475218},{""customer"":{""name"":""یوزر خفن"",""number"":""401078""},""coreLoanType"":{""status"":0,""name"":""303030"",""code"":""3030""},""breakPeriod"":30,""coreEconomicSectionType"":{""status"":0,""name"":""ازدواج"",""code"":""4-4""},""amount"":""20000000"",""depositNumber"":""223.8000.2595.1"",""reasonId"":""1"",""duration"":1,""swiftCode"":""IRR"",""coreResourceType"":{""status"":0,""name"":""آقاي آرمينی محمدی351003"",""code"":""1111""},""sectionId"":""0"",""description"":""api test"",""installmentCount"":1,""installmentPeriod"":1,""ruleDepositNumber"":"""",""grantDepositNumber"":""888.204.139612.1"",""rate"":""0"",""bonusRate"":""0"",""manualCode"":""122"",""grantConditionType"":2,""loanScoreType"":2,""validationCode"":""123"",""loanWagePercent"":""0"",""requirementMoneyPercent"":""0"",""signatureDate"":null,""signaturyIp"":null,""lifeInsurance"":true,""depositToOther"":true,""coreState"":""Unknown"",""state"":30,""createTime"":""1399/11/14 - 16:26:25"",""stateTime"":""1399/11/16 - 10:25:17"",""comment"":null,""agentBranchCode"":""2"",""serialNumber"":""2102/118383"",""creatorPanelType"":""EsbCustomerPishkhan"",""approverSupervisor"":null,""project"":{""status"":0,""name"":""توسعه کتابخوانی"",""code"":""1000""},""banker"":{""status"":0,""name"":""نعمت اله کلانتري"",""code"":""300""},""creatorKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""creatorHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""creatorDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""referenceKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""referenceHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""referenceDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""requestVersion"":475217},{""customer"":{""name"":""یوزر خفن"",""number"":""401078""},""coreLoanType"":{""status"":0,""name"":""303030"",""code"":""3030""},""breakPeriod"":30,""coreEconomicSectionType"":{""status"":0,""name"":""ازدواج"",""code"":""4-4""},""amount"":""20000000"",""depositNumber"":""223.8000.2595.1"",""reasonId"":""1"",""duration"":1,""swiftCode"":""IRR"",""coreResourceType"":{""status"":0,""name"":""آقاي آرمينی محمدی351003"",""code"":""1111""},""sectionId"":""0"",""description"":""api test"",""installmentCount"":1,""installmentPeriod"":1,""ruleDepositNumber"":"""",""grantDepositNumber"":""888.204.139612.1"",""rate"":""0"",""bonusRate"":""0"",""manualCode"":""122"",""grantConditionType"":2,""loanScoreType"":2,""validationCode"":""123"",""loanWagePercent"":""0"",""requirementMoneyPercent"":""0"",""signatureDate"":null,""signaturyIp"":null,""lifeInsurance"":true,""depositToOther"":true,""coreState"":""Unknown"",""state"":3,""createTime"":""1399/11/13 - 14:12:17"",""stateTime"":""1399/11/14 - 08:16:15"",""comment"":"""",""agentBranchCode"":""2"",""serialNumber"":""2102/118382"",""creatorPanelType"":""EsbCustomerPishkhan"",""approverSupervisor"":null,""project"":{""status"":0,""name"":""توسعه کتابخوانی"",""code"":""1000""},""banker"":{""status"":0,""name"":""نعمت اله کلانتري"",""code"":""300""},""creatorKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""creatorHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""creatorDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""referenceKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""referenceHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""referenceDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""requestVersion"":475181},{""customer"":{""name"":""یوزر خفن"",""number"":""401078""},""coreLoanType"":{""status"":0,""name"":""303030"",""code"":""3030""},""breakPeriod"":30,""coreEconomicSectionType"":{""status"":0,""name"":""ازدواج"",""code"":""4-4""},""amount"":""20000000"",""depositNumber"":""223.8000.2595.1"",""reasonId"":""1"",""duration"":1,""swiftCode"":""IRR"",""coreResourceType"":{""status"":0,""name"":""آقاي آرمينی محمدی351003"",""code"":""1111""},""sectionId"":""0"",""description"":""api test"",""installmentCount"":1,""installmentPeriod"":1,""ruleDepositNumber"":"""",""grantDepositNumber"":""888.204.139612.1"",""rate"":""0"",""bonusRate"":""0"",""manualCode"":""122"",""grantConditionType"":2,""loanScoreType"":2,""validationCode"":null,""loanWagePercent"":""0"",""requirementMoneyPercent"":""0"",""signatureDate"":null,""signaturyIp"":null,""lifeInsurance"":true,""depositToOther"":true,""coreState"":""Unknown"",""state"":3,""createTime"":""1399/11/13 - 14:06:51"",""stateTime"":""1399/11/13 - 14:11:52"",""comment"":"""",""agentBranchCode"":""2"",""serialNumber"":""2102/118381"",""creatorPanelType"":""EsbCustomerPishkhan"",""approverSupervisor"":null,""project"":null,""banker"":{""status"":0,""name"":""نعمت اله کلانتري"",""code"":""300""},""creatorKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""creatorHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""creatorDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""referenceKanon"":{""status"":1,""name"":""اداره آب منطقه2"",""code"":""1566""},""referenceHamyar"":{""status"":1,""name"":""ایلامی"",""code"":""1566""},""referenceDesk"":{""status"":1,""name"":""000-مرکز"",""code"":""300""},""requestVersion"":475152}
                                                    ]";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_WithEmptyPanelType_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""PanelType"":"""",
                                                                    ""CustomerNum"":""401078"",
                                                                    ""PageNumber"":1,
                                                                    ""PageSize"":10,
                                                                    }");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithEmptyCustomerNum_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""CustomerNum"":"""",
                                                                    ""PageNumber"":1,
                                                                    ""PageSize"":10,
                                                                    }");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithEmptyPageNumber_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""CustomerNum"":""401078"",
                                                                    ""PageNumber"":,
                                                                    ""PageSize"":10,
                                                                    }");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithEmptyPageSize_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""CustomerNum"":""401078"",
                                                                    ""PageNumber"":1,
                                                                    ""PageSize"":,
                                                                    }");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithInvalidFromeDateStructure_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""FromDate"": ""0000/11/02"",
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""CustomerNum"":""401078"",
                                                                    ""PageNumber"":1,
                                                                    ""PageSize"":10
                                                                    }");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithInvalidToDateStructure_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""ToDate"": ""0000/11/02"",
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""CustomerNum"":""401078"",
                                                                    ""PageNumber"":1,
                                                                    ""PageSize"":,
                                                                    }");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithInvalidFromDateFormat_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""ToDate"": ""99/11/02"",
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""CustomerNum"":""401078"",
                                                                    ""PageNumber"":1,
                                                                    ""PageSize"":,
                                                                    }");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithInvalidToDateFormat_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""ToDate"": ""99/11/02"",
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""CustomerNum"":""401078"",
                                                                    ""PageNumber"":1,
                                                                    ""PageSize"":,
                                                                    }");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithOutOfRangeData_ReturnUnSuccessfullResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""FromDate"": ""1399/11/02"",
                                                                    ""PanelType"":""InternetBankPanel"",
                                                                    ""CustomerNum"":""401078"",
                                                                    ""PageNumber"":1,
                                                                    ""PageSize"":1000,
                                                                    }");
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            DispatcherMessage.EndPointResponse = @"{    
                                            ""modelStateErrors"":{""ToDate"":[],""FromDate"":[],""PageSize"":[""'تعداد نمایش' باید بین 1 و 100 باشد. اما مقدار وارد شده (1000) در این محدوده نیست.""],""PageNumber"":[],""SerialNumber"":[],""CustomerNumber"":[]},""errorCode"":5,""message"":""لطفا اطلاعات درخواست را به صورت صحیح و کامل وارد کنید.""
                                                    }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
