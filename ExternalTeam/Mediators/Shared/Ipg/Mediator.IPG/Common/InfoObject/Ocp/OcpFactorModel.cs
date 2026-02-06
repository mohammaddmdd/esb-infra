using System;
using System.Collections.Generic;
using System.Linq;

namespace Fanap.IPG.Common.InfoObject.Ocp
{
    /// <summary>
    /// real merchant factor but it is just used in collecting and passing data and finally signing and making factor in cshtml
    /// </summary>
    public class OcpFactorModel
    {

        public List<InstallmentInfoViewModel> Installments { get; set; }
        public long TotalAmount { get; set; }
        public long PrimaryAmount { get; set; }
        public int NumberOfInstallments { get; set; }
        public DateTime InitialPrimaryAmountDate { get; set; }
        public long? TotalInstallmentsValue { get; set; }
        public long InvoiceId { get; set; }
        public List<PreSettlementViewModel> PreSettlements { get; set; }

        public OcpFactorModel()
        {
            this.Installments = new List<InstallmentInfoViewModel>();
            this.PreSettlements = new List<PreSettlementViewModel>();
        }

        public List<PreSettlementViewModel> CreateRandomRelatedPreSettlements()
        {
            for (var index = 0; index < this.Installments.Count; index++)
            {
                decimal? remainingInstallmentSum = Convert.ToDecimal(this.Installments.Where(x => x.InstallmentId > index).Sum(x => x.Amount));
                var psinfo = new PreSettlementViewModel
                {
                    Amount = Math.Floor(remainingInstallmentSum.Value * 0.95m),
                    PaidInstallmentsCount = (byte)index, // it is also equal to (byte)installmentInfo.InstallmentId
                    PreSettlementId = (byte)(index + 1)
                };
                this.PreSettlements.Add(psinfo);
            }

            return this.PreSettlements;
        }
        
        public static OcpFactorModel CreateRandomFactor(long invoiceId, long? TotalAmount = null)
        {
            Random rnd = new Random();

            var smallestUnit = 100;//1 toman 1000000;// 100 hezar toman 

            OcpFactorModel fm = new OcpFactorModel()
            {
                InvoiceId = invoiceId,
                InitialPrimaryAmountDate = DateTime.Now
            };

            //fm.TotalAmount = TotalAmount == null ? rnd.Next(10, 500) * 1000000 : TotalAmount.Value;
            fm.TotalAmount = TotalAmount == null ? rnd.Next(10, 50) : TotalAmount.Value;
            fm.PrimaryAmount = rnd.Next(0,Convert.ToInt32(fm.TotalAmount * 0.5m)); // max ta nesf pish pardakht

            fm.NumberOfInstallments = rnd.Next(2, 6);
            fm.TotalInstallmentsValue = fm.TotalAmount - fm.PrimaryAmount;

            var eachInsValue = fm.TotalInstallmentsValue / fm.NumberOfInstallments;

            fm.TotalAmount = fm.TotalAmount * smallestUnit;
            fm.PrimaryAmount = fm.PrimaryAmount * smallestUnit;
            eachInsValue = eachInsValue * smallestUnit;
           
            int numberOfweeksStart = 1, numberOfweeksEnd = 2; // next date will be randomely selected between these two dates from start
            var selectedNumberOfWeeks = rnd.Next(numberOfweeksStart, numberOfweeksEnd); // it can be random too but being contant is good enough
            for (int i = 0; i < fm.NumberOfInstallments; i++)
            {
                var iiVm = new InstallmentInfoViewModel
                {
                    Amount = Convert.ToDecimal(eachInsValue),
                    Date = fm.InitialPrimaryAmountDate.AddDays(i * selectedNumberOfWeeks ).ToString("yyyy/MM/dd")
                    //note:for making dates sooner which is better for testing we decreased the multiplier value from 7 to 3
                };
                fm.Installments.Add(iiVm);
                //// move slider 4 weeks forward
                //numberOfweeksStart = numberOfweeksEnd;
                //numberOfweeksEnd = numberOfweeksEnd + 4 ; 
            }
            //fix all fractions
            fm.TotalInstallmentsValue = Convert.ToInt64(fm.Installments.Sum(x => x.Amount));
            fm.PrimaryAmount = fm.TotalAmount - fm.TotalInstallmentsValue ?? 0;

            return fm;
        }
    }
}