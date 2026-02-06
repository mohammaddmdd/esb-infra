using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.IPG.DbLayer.Commands;
using System.Text.RegularExpressions;
using Fanap.IPG.Common.Exceptions;
using Fanap.IPG.Common;
using Mediator.IPG.Shareds;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Globalization;
using Apache.NMS.ActiveMQ;
using IPG.CommonLibrary.InfoObject;
using IPG.CommonLibrary;

namespace Mediator.IPG.Helper
{
    public class UtilityManagments
    {
        private readonly ILogger logger;
        private readonly DispatcherMessage dispatcherMessage;
        private readonly IRequestManager requestManager;
        private readonly IBackendCacheService cacheService;
        private readonly BankBinServices bankBinServices;

        public UtilityManagments(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService)
        {
            logger = _logger;
            dispatcherMessage = _dispatcherMessage;
            requestManager = _requestManager;
            cacheService = _cacheService;
            bankBinServices = new BankBinServices(_dispatcherMessage, _logger, _requestManager, _cacheService);
        }

        public async Task CheckCardValues(string cardNumber, string pin2, string cvv2, int expireMonth, int expireYear, ulong loadCard, ModernTerminal terminal)
        {
            try
            {
                var regex = new Regex(@"^989\d{9}$");
                if (regex.IsMatch(cardNumber)) return;

                if (!await CheckCardNumber(cardNumber))
                    throw new MediatorException("CardInvalid", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.NotApproval, "SourceCardnumber", cardNumber));

                if (loadCard == 0)
                {
                    var minPin2LengthSettings = dispatcherMessage.ApiOptions[SettingConst.MinPin2Length].ToSafeInt();
                    regex = new Regex(@"^[0-9]{1,12}$");
                    if (pin2 == "" || !regex.IsMatch(pin2))
                        throw new MediatorException("Pin2 is wrong", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.IncorrectPin, "Pin2", pin2));

                    var minPin2Length = minPin2LengthSettings == 0 ? 4 : minPin2LengthSettings;
                    if (pin2.Length < minPin2Length)
                        throw new MediatorException($"Pin2 len is wrong {minPin2LengthSettings}/{pin2.Length}", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.IncorrectPin, "Pin2", pin2));

                    if (terminal != ModernTerminal.Telephone && GetSwitchTerminalType(terminal) != (int)SwitchTerminalType.Mobile)
                    {
                        if (cvv2 == "")
                            throw new MediatorException("Empty cvv2", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.Cvv2IsEmpty, "Cvv2", cvv2));

                        if (expireMonth > 12 || expireMonth < 1)
                            throw new MediatorException("Wrong expire month", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.ExpMonthIsInvalid, "ExpireMonth", expireMonth));

                        if (expireYear > 99 || expireYear < 0)
                            throw new MediatorException("Wrong expire year", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.ExpYearIsInvalid, "ExpireYear", expireYear));

                        regex = new Regex(@"^[0-9]{3,4}$");
                        if (!regex.IsMatch(cvv2))
                            throw new MediatorException("Cvv2 is wrong", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.Cvv2IsWrong, "Cvv2", cvv2));
                    }
                }
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw;
            }
        }
        public async Task<bool> CheckCardNumber(string cardNumber, bool checkBin = true)
        {
            var regex = new Regex(@"^(\d{16})$");
            if (cardNumber == "" || !regex.IsMatch(cardNumber))
                return false;
            if (checkBin && await GetBank(cardNumber.Substring(0, 6)) == null)
                return false;
            return true;
        }

        public async Task<bool> CheckTranck2(string track2)
        {
            try
            {
                if (!track2.Contains('=')) throw new LocalException("Incorrect track2", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);
                string[] trck2 = track2.ToSafeString().Split('=');
                if (!await CheckCardNumber(trck2[0])) throw new LocalException("CardNumber is wrong", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex, "CheckTrak2 Function");
                throw;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "checkTrack2");
                return false;
            }
            return true;
        }

        private async Task<string> GetBank(string bankKey)
        {
            return (await bankBinServices.GetBankByBin(bankKey.ToSafeInt()))?.Name;
        }

        public int GetSwitchTerminalType(ModernTerminal modernTerminal)
        {
            var terminalType = SwitchTerminalType.Internet;
            switch (modernTerminal)
            {
                case ModernTerminal.Internet:
                case ModernTerminal.ESB:
                case ModernTerminal.Pod:
                case ModernTerminal.PayPal:
                case ModernTerminal.PayPalTV:
                case ModernTerminal.Internal:
                case ModernTerminal.MobileWAP:
                case ModernTerminal.MobileBankGPRS:
                case ModernTerminal.MobileGPRS:
                case ModernTerminal.PayMakers:
                case ModernTerminal.Kiosk:
                case ModernTerminal.EpayPayPal:
                case ModernTerminal.InternetBank:
                case ModernTerminal.Finix:
                    terminalType = SwitchTerminalType.Internet;
                    break;
                case ModernTerminal.Mobile:
                case ModernTerminal.MobileBank:
                case ModernTerminal.MobileBankSMS:
                case ModernTerminal.MobileSMS:
                case ModernTerminal.USSD:
                case ModernTerminal.PayPalSMS:
                case ModernTerminal.PayPalUSSD:
                    terminalType = SwitchTerminalType.Mobile;
                    break;
                case ModernTerminal.ATM:
                    terminalType = SwitchTerminalType.ATM;
                    break;
                case ModernTerminal.PinPad:
                    terminalType = SwitchTerminalType.PinPad;
                    break;
                case ModernTerminal.Pos:
                    terminalType = SwitchTerminalType.Pos;
                    break;
                case ModernTerminal.Telephone:
                case ModernTerminal.PayPalTelephone:
                    terminalType = SwitchTerminalType.Telephone;
                    break;
                case ModernTerminal.KioskCard:
                    terminalType = SwitchTerminalType.KioskCard;
                    break;

                default:
                    logger.LogError($"Terminal: {modernTerminal} doesnt exist");
                    break;
            }
            return (int)terminalType;
        }

        public static string ToFormatedString(DateTime dt)
        {
            return dt.ToString("yyyy/MM/dd HH:mm:ss", DateTimeFormatInfo.InvariantInfo);
        }

        public static string ToClearCardNumber(string cardNumber, string TDESKey)
        {
            return cardNumber.Length < 20 ? cardNumber : cardNumber.Decrypt3DES(TDESKey);
        }

        public long GetVoucherType(long voucherType, decimal cardAmount)
        {
            long voucherCompany = voucherType;
            if (dispatcherMessage.ApiOptions[SettingConst.ChangeCompanyToFanapIC].ToSafeBool())
                if (voucherType == (long)ChargeCompany.Irancell)
                    voucherCompany = (long)ChargeCompany.FanapIC;

            if (voucherType == (long)ChargeCompany.Mci && cardAmount == (long)ChargeCardAmount.CC1000)
            {
                if (dispatcherMessage.ApiOptions[SettingConst.ChangeMCI1000Company].ToSafeBool())
                    voucherCompany = (long)ChargeCompany.Jiring1000;//9913
            }
            return voucherCompany;
        }
    }
}
