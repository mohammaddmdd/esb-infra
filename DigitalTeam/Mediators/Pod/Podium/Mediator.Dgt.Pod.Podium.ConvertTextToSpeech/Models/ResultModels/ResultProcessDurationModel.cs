using Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResultModels;

public class ResultProcessDetail
{
    public string Step { get; set; }

    public long? Duration { get; set; }


    public static ResultProcessDetail Create(ResponseProcessDetail data)
    {
        if (data == null)
            return null;

        return new ResultProcessDetail
        {
            Step = data.Step,
            Duration = data.DurationMs
        };
    }
}
