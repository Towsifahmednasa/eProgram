using System;

namespace EPROGRAM.DAL.DataAccess
{
    // Set these environment variables before running; never commit real credentials.
    public static class SqlUserAccess
    {
        public static string DataSource = Environment.GetEnvironmentVariable("EPROGRAM_DB_SERVER") ?? ".";
        public static string UserName = Environment.GetEnvironmentVariable("EPROGRAM_DB_USER") ?? "";
        public static string PassWord = Environment.GetEnvironmentVariable("EPROGRAM_DB_PASSWORD") ?? "";
    }
}
