namespace Mediator.Dgt.Pod.Medad.GetNestedInputs.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public object Inputs { get; set; }

        public static ResultData Create(Response data)
        {
            if (data == null)
                return null;

            return new ResultData
            {
                Inputs = data.Data?.Inputs,
                ReferenceNumber = data.ReferenceNumber
            };
        }
    }
}
