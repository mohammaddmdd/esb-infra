
namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIdNo.Models.SubModels
{
    public class ResultData
    {
        public long? Amount { get; set; }

        public string BnkCD { get; set; }

        public string BnkName { get; set; }

        public string BrDT { get; set; }

        public string BrLoc { get; set; }

        public string BrNo { get; set; }

        public string CityCD { get; set; }

        public string CityName { get; set; }

        public long? CstmrID { get; set; }

        public string Description { get; set; }

        public string Message { get; set; }

        public string FName { get; set; }

        public string Father { get; set; }

        public string GhrDT { get; set; }

        public string IDNo { get; set; }

        public string IDNo2 { get; set; }

        public long? IsarST { get; set; }

        public string IsarSTEstlmTime { get; set; }

        public string IsarSTResult { get; set; }

        public string IsarSTResultCode { get; set; }

        public string LName { get; set; }

        public string MarrDT { get; set; }

        public string MobileNo { get; set; }

        public string ModifyDT { get; set; }

        public string RegionCD { get; set; }

        public string Rejects { get; set; }

        public long? Sex { get; set; }

        public string ShbCD { get; set; }

        public string ShbDate { get; set; }

        public string ShbReceptionDT { get; set; }

        public string StateCD { get; set; }

        public string StateName { get; set; }

        public long? Status { get; set; }

        public string SuggShb { get; set; }

        public string TehST { get; set; }

        public string TelNo { get; set; }

        public string TraceCD { get; set; }

        public string ZipCD { get; set; }

        public string Address { get; set; }

        public string CDate { get; set; }

        public string CTime { get; set; }

        public static ResultData Create(GetCustomerInfoByIDNoData response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                Address = response.Address,
                Amount = response.Amount,
                BnkCD = response.BnkCD,
                BnkName = response.BnkName,
                BrDT = response.BrDT,
                BrLoc = response.BrLoc,
                BrNo = response.BrNo,
                CDate = response.CDate,
                CityCD = response.CityCD,
                CityName = response.CityName,
                CstmrID = response.CstmrID,
                CTime = response.CTime,
                Description = response.Description,
                Message = response.ErrorMsg,
                Father = response.Father,
                FName = response.FName,
                GhrDT = response.GhrDT,
                IDNo = response.IDNo,
                IDNo2 = response.IDNo2,
                IsarST = response.IsarST,
                IsarSTEstlmTime = response.IsarSTEstlmTime,
                IsarSTResult = response.IsarSTResult,
                IsarSTResultCode = response.IsarSTResultCode,
                LName = response.LName,
                MarrDT = response.MarrDT,
                MobileNo = response.MobileNo,
                ModifyDT = response.ModifyDT,
                RegionCD = response.RegionCD,
                Rejects = response.Rejects,
                Sex = response.Sex,
                ShbCD = response.ShbCD,
                ShbDate = response.ShbDate,
                ShbReceptionDT = response.ShbReceptionDT,
                StateCD = response.StateCD,
                StateName = response.StateName,
                Status = response.Status,
                SuggShb = response.SuggShb,
                TehST = response.Teh_ST,
                TelNo = response.TelNo,
                TraceCD = response.TraceCD,
                ZipCD = response.ZipCD
            };
        }
    }
}
