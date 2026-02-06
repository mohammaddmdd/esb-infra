using Digital.Test.Unit.Mediators.Pod.Notinou.ChangePrimaryProfiles.Models.InputRequestModel;
using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.ChangePrimaryProfiles.Models.OutputRequestModel
{
    public class OutputPrimaryProfilesTest
    {
        [JsonProperty("primaryId")]
        public string PrimaryId { get; set; }

        [JsonProperty("primaryIdType")]
        public string PrimaryIdType { get; set; }

        public static OutputPrimaryProfilesTest Create(InputPrimaryProfilesTest data)
        {
            if (data == null)
                return null;

            return new OutputPrimaryProfilesTest
            {
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
            };
        }
    }
}
