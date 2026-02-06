using Oracle.ManagedDataAccess.Client;
using System.Data.SqlClient;

namespace SmsNotifStatusContradiction.Models
{
    public class SmsNotifStatus
    {
        public Guid Id { get; set; }
        public string RequestId { get; set; }
        public DateTime InsertDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public string Zone { get; set; }
        public int ClientId { get; set; }
        public string MobileNumber { get; set; }
        public bool IsActiveSms { get; set; }
        public bool IsActiveNotif { get; set; }
        
        public static SmsNotifStatus CreateFromSql(SqlDataReader dataReader)
        {
            return new SmsNotifStatus
            {
                Id = Guid.Parse(dataReader[0].ToString()),
                RequestId = dataReader[1].ToString(),
                InsertDate = Convert.ToDateTime(dataReader[2]),
                UpdateDate = Convert.ToDateTime(dataReader[3]),
                Zone = dataReader[4].ToString(),
                ClientId = Convert.ToInt32(dataReader[5]),
                MobileNumber = dataReader[6].ToString(),
                IsActiveSms = Convert.ToBoolean(dataReader[7]),
                IsActiveNotif = Convert.ToBoolean(dataReader[8]),
            };
        }
        public static SmsNotifStatus CreateFromOracle(OracleDataReader dataReader)
        {
            return new SmsNotifStatus
            {
                Id = Guid.Parse(dataReader[0].ToString()),
                RequestId = dataReader[1].ToString(),
                InsertDate = Convert.ToDateTime(dataReader[2]),
                UpdateDate = Convert.ToDateTime(dataReader[3]),
                Zone = dataReader[4].ToString(),
                ClientId = Convert.ToInt32(dataReader[5]),
                MobileNumber = dataReader[6].ToString(),
                IsActiveSms = Convert.ToBoolean(dataReader[7]),
                IsActiveNotif = Convert.ToBoolean(dataReader[8]),
            };
        }
    }
}
