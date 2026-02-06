using System.Collections.Generic;

namespace IPG.CommonLibrary.InfoObject
{
    public class UserSession
    {
        private List<string> _cards = new List<string>(5);
        public long Tick { get; set; }
        public string Username { get; set; }
        public List<string> Cards {get { return _cards;}}
    }
}
