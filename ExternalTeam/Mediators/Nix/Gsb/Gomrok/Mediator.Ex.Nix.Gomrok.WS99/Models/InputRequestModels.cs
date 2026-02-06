namespace Mediator.Ex.Nix.Gomrok.WS99.Models;

public class InputRequest
{
    /// <summary>
    /// شماره ضمانت نامه گمرک
    /// </summary>
    public string BankGuaranteeNo { get; set; }

    /// <summary>
    /// تاریخ سررسید جدید
    /// </summary>
    public string ExpirationDate { get; set; }

    /// <summary>
    /// شماره حساب ذینفع
    /// </summary>
    public string PayeeAccountNumber { get; set; }

    /// <summary>
    /// شناسه ملی ضمانت خواه 
    /// </summary>
    public string GoodsOwnerNationalNo { get; set; }

    /// <summary>
    /// مبلغ ضمانت
    /// </summary>
    public double? TotalAmount { get; set; }

    /// <summary>
    /// شماره منحصر به فرد سیام 
    /// </summary>
    public string UniqueSEPAMNumber { get; set; }

    /// <summary>
    /// شماره سریال ضمانت از نظر بانک صادر کننده
    /// </summary>
    public string IssuingBankGuaranteeSerialNumber { get; set; }
}
