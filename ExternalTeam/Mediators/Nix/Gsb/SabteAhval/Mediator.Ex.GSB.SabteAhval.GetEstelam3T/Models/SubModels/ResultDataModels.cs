namespace Mediator.Ex.GSB.SabteAhval.GetEstelam3T.Models.SubModels
{
    public interface IResultData { }

    public class SuccessResultData : IResultData
    {
        public string BirthDate { get; set; }

        public string BookNo { get; set; }

        public List<string> BookRow { get; set; }

        public List<string> DeathStatus { get; set; }

        public string Family { get; set; }

        public string FatherName { get; set; }

        public string Gender { get; set; }

        public string Name { get; set; }

        public string Nin { get; set; }

        public string OfficeCode { get; set; }

        public string OfficeName { get; set; }

        public string ShenasnameNo { get; set; }

        public string ShenasnameSeri { get; set; }

        public string ShenasnameSerial { get; set; }

        public string DeathDate { get; set; }

        public string ResponseTime { get; set; }

        public string ConversationId { get; set; }

        public string Signature { get; set; }

        public object Exception { get; set; }

        public string TraceId { get; set; }

        public static SuccessResultData Set(Return response, object exception, string traceId = null)
        {
            if (response is null && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new SuccessResultData
            {
                Nin = response?.EstelamPersonInfo?.Nin,
                Name = response?.EstelamPersonInfo?.Name,
                Family = response?.EstelamPersonInfo?.Family,
                FatherName = response?.EstelamPersonInfo?.FatherName,
                ShenasnameNo = response?.EstelamPersonInfo?.ShenasnameNo,
                ShenasnameSeri = response?.EstelamPersonInfo?.ShenasnameSeri,
                ShenasnameSerial = response?.EstelamPersonInfo?.ShenasnameSerial,
                BirthDate = response?.EstelamPersonInfo?.BirthDate,
                Gender = response?.EstelamPersonInfo?.Gender,
                OfficeCode = response?.EstelamPersonInfo?.OfficeCode,
                OfficeName = response?.EstelamPersonInfo?.OfficeName,
                BookNo = response?.EstelamPersonInfo?.BookNo,
                BookRow = response?.EstelamPersonInfo?.BookRow,
                DeathStatus = response?.EstelamPersonInfo?.DeathStatus,
                ResponseTime = response?.TrackingInfo?.ResponseTime,
                ConversationId = response?.TrackingInfo?.ConversationId,
                Signature = response?.TrackingInfo?.Signature,
                DeathDate = response?.EstelamPersonInfo?.DeathDate,
                Exception = exception,
                TraceId = traceId
            };
        }
    }

    public class UnsuccessResultData : IResultData
    {
        public string TraceId { get; set; }

        public static UnsuccessResultData Set(string traceId = null)
        {
            if (string.IsNullOrWhiteSpace(traceId))
                return null;

            return new UnsuccessResultData
            {
                TraceId = traceId
            };
        }
    }
}
