using System.Linq;
using System.Collections.Generic;

namespace Mediator.Post.AccuratePosition.Models.SubModels
{
    public class AccuratePositionDataModel
    {
        public int? ClientRowID { get; set; }

        public string Postcode { get; set; }

        public bool? Succ { get; set; }

        public long? TraceID { get; set; }

        public EsbResult Result { get; set; }

        public List<EsbError> Errors { get; set; }

        public static AccuratePositionDataModel Set(Data data)
        {
            if (data is null) return null;

            return new AccuratePositionDataModel
            {
                ClientRowID = data.ClientRowID,
                Postcode = data.Postcode,
                Succ = data.Succ,
                TraceID = data.TraceID,
                Result = EsbResult.Set(data.Result),
                Errors = data?.Errors?.Select(EsbError.Set).ToList()
            };
        }
    }
}
