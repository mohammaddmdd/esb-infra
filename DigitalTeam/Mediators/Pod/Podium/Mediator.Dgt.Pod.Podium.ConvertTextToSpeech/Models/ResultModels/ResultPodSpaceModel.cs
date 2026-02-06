using Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Helpers;
using Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResultModels;

public class ResultPodSpace
{
    public string Hash { get; set; }

    public long? Size { get; set; }

    public string Extension { get; set; }

    public string UpdateDate { get; set; }


    public static ResultPodSpace Create(ResponsePodSpace data)
    {
        if (data == null)
            return null;

        return new ResultPodSpace
        {
            Hash = data.Hash,
            Extension = data.Extension,
            Size = data.Size,
            UpdateDate = data.UpdateDate.ToPersianDate()
        };
    }
}