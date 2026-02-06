namespace Mediator.Dgt.PodDgt.GetShebaInfo.Models.ResultModels
{
    public class ResultAccountOwner
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        internal static ResultAccountOwner Create(ResponseAccountOwner data)
        {
            if (data == null)
                return null;
            return new ResultAccountOwner()
            {
                FirstName = data.FirstName,
                LastName = data.LastName
            };
        }
    }
}
