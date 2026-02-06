using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Sinap.InsertDailySituation.Models
{
    public class RequestModel
    {
        [Description("لیست اقلام پشتیبان خودپرداز")]
        public List<ATMBackup> ATMBackupList { get; set; }

        [Description("ته دست")]
        public long BankNoteTahtast { get; set; }

        [Description("کد شعبه / خزانه")]
        public string BranchCode { get; set; }

        [Description("پرداخت نقدی روز")]
        public long CashPayment { get; set; }

        [Description("دریافت نقدی روز")]
        public long CashReception { get; set; }

        [Description("مسکوک")]
        public long CoinTahdast { get; set; }

        [Description("لیست اقلام سیتواسیون")]
        public List<DailySituationDetails> DailySituationDetailsList { get; set; }

        [Description("موجودی پایان روز")]
        public long EndSituation { get; set; }

        [Description("موجودی روز قبل")]
        public long FirstSituation { get; set; }

        [Description("تاریخ عملکرد")]
        public string FunctionDate { get; set; }

        [Description("لیست اقلام پرداختی به شرکتهای پولرسان ")]
        public List<MoneyDispatcherPay> MoneyDispatcherPayList { get; set; }

        [Description("لیست اقلام دریافتی از شرکتهای پولرسان")]
        public List<MoneyDispatcherReceive> MoneyDispatcherReceivesList { get; set; }
    }

    public class DailySituationDetails
    {
        public long? Amount { get; set; }
        public int? Packet { get; set; }
        public int? Piece { get; set; }
        public string MoneyUnit { get; set; }
        public string MoneyStatus { get; set; }

    }
    public class ATMBackup
    {
        public string MoneyUnit { get; set; }
        public int Piece { get; set; }
    }

    public class MoneyDispatcherPay
    {
        public string MoneyUnit { get; set; }
        public int Piece { get; set; }
    }

    public class MoneyDispatcherReceive
    {
        public string MoneyUnit { get; set; }
        public int Piece { get; set; }
    }
    public enum MoneyUnit
    {
        [Description("اسکناس یکصد ریالی")]
        B100r,
        [Description("اسکناس دویست ریالی")]
        B200r,
        [Description("اسکناس پانصد ریالی")]
        B500r,
        [Description("اسکناس هزار ریالی")]
        B1Kr,
        [Description("اسکناس دو هزار ریالی")]
        B2kr,
        [Description("اسکناس پنج هزار ریالی")]
        B5kr,
        [Description("اسکناس ده هزار ریالی")]
        B10Kr,
        [Description("اسکناس بیست هزار ریالی")]
        B20Kr,
        [Description("اسکناس پنجاه هزار ریالی")]
        B50Kr,
        [Description("اسکناس یکصد هزار ریالی")]
        B100Kr,
        [Description("ایران چک پانصد هزار ریالی")]
        B500Kr,
        [Description("ایران چک یک میلیون ریالی")]
        B1Mr,
        [Description("مسکوک")]
        CoinSum
    }

    public enum MoneyStatus
    {
        [Description("قابل مصرف : کلیه وجوه رایج نو، مستعمل و پاک سازی شده")]
        Usable,
        [Description("فرسوده : کلیه وجوه رایج فرسوده و غیر قابل مصرف")]
        Overused,
        [Description("منسوخه و غیر قابل خرج : کلیه وجوه غیر رایج که از سوی بانک مرکزی فاقد اعتبار اعلام گردیده است")]
        Useless,
        [Description("تکه و ناقص : کلیه وجوه رایج آسیب دیده")]
        Incomplete
    }
}
