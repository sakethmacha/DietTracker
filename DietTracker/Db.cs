using System.Configuration;
using System.Data.SqlClient;

namespace DietTracker
{
    public static class Db
    {
        public static SqlConnection Open()
        {
            var cs = ConfigurationManager.ConnectionStrings["DietTrackerDb"];
            if (cs == null) throw new ConfigurationErrorsException("Missing DietTrackerDb connection string.");
            var connection = new SqlConnection(cs.ConnectionString);
            connection.Open();
            return connection;
        }
    }
}
