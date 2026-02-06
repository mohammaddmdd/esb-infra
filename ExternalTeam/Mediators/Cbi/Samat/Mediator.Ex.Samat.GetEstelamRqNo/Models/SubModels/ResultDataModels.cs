using Mediator.Ex.Samat.GetEstelamRqNo.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Samat.GetEstelamRqNo.Models.SubModels;
public interface IResultData { }
public class NewResultData: IResultData
{
    public string BadHesabiDate { get; set; }

    public string CustomerType { get; set; }

    public string DateEstlm { get; set; }

    public string FName { get; set; }

    public string LName { get; set; }

    public string LegalId { get; set; }

    public string NationalCd { get; set; }

    public string ShenaseEstlm { get; set; }

    public string ShenaseRes { get; set; }

    public List<NewEstelamAsliRowResult> EstelamAsliRows { get; set; }

    public static NewResultData Create(ReturnValueNewResponse response)
    {
        if (response is null) return null;

        return new NewResultData
        {
            BadHesabiDate = response.BadHesabiDate.ToNull(),
            CustomerType = response.CustomerType.ToNull(),
            DateEstlm = response.DateEstlm.ToNull(),
            FName = response.FName.ToNull(),
            LName = response.LName.ToNull(),
            LegalId = response.LegalId.ToNull(),
            NationalCd = response.NationalCd.ToNull(),
            EstelamAsliRows = response.EstelamAsliRows?.EstelamAsliRow != null && response.EstelamAsliRows.EstelamAsliRow.Any() ? response.EstelamAsliRows.EstelamAsliRow.Select(NewEstelamAsliRowResult.Set).ToList() : null,
            ShenaseEstlm = response.ShenaseEstlm.ToNull(),
            ShenaseRes = response.ShenaseRes.ToNull()
        };
    }
}
public class OldResultData : IResultData
{
    public string BadHesabiDate { get; set; }

    public string CustomerType { get; set; }

    public string DateEstlm { get; set; }

    public string FName { get; set; }

    public string LName { get; set; }

    public string LegalId { get; set; }

    public string NationalCd { get; set; }

    public string ShenaseEstlm { get; set; }

    public string ShenaseRes { get; set; }

    public string Country { get; set; }

    public List<OldEstelamAsliRowResult> EstelamAsliRows { get; set; }

    public static OldResultData Create(ReturnValueOldResponse response)
    {
        if (response is null) return null;

        return new OldResultData
        {
            BadHesabiDate = response.BadHesabiDate.ToNull(),
            CustomerType = response.CustomerType.ToNull(),
            DateEstlm = response.DateEstlm.ToNull(),
            FName = response.FName.ToNull(),
            LName = response.LName.ToNull(),
            LegalId = response.LegalId.ToNull(),
            NationalCd = response.NationalCd.ToNull(),
            EstelamAsliRows = response.EstelamAsliRows?.EstelamAsliRow != null && response.EstelamAsliRows.EstelamAsliRow.Any() ? response.EstelamAsliRows.EstelamAsliRow.Select(OldEstelamAsliRowResult.Set).ToList() : null,
            ShenaseEstlm = response.ShenaseEstlm.ToNull(),
            ShenaseRes = response.ShenaseRes.ToNull(),
            Country = response.Country.ToNull()
        };
    }
}
