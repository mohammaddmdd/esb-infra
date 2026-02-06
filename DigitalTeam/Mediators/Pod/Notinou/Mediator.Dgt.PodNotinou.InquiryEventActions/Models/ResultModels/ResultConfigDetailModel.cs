namespace Mediator.Dgt.PodNotinou.InquiryEventActions.Models.ResponseModels
{
    public class ResultConfigDetail
    {
        public string AppId { get; set; }

        public string Name { get; set; }

        public long? Id { get; set; }

        public string PanelNumber { get; set; }

        public string Provider { get; set; }

        public string EmailAddress { get; set; }

        public static ResultConfigDetail Create(ResponseConfigDetail data)
        {
            if (data == null)
                return null;

            return new ResultConfigDetail()
            {
                AppId = data.AppId,
                Name = data.Name,
                Id = data.Id,
                PanelNumber = data.PanelNumber,
                Provider = data.Provider,
                EmailAddress = data.EmailAddress,
            };
        }
    }
}
