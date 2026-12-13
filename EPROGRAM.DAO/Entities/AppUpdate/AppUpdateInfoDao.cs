namespace EPROGRAM.DAO.Entities.AppUpdate
{
    public class AppUpdateInfoDao
    {
        public string APK_Name { get; set; } = string.Empty;
        public string VersionName { get; set; } = string.Empty;
        public int VersionCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string DownloadUrl { get; set; } = string.Empty;
        public bool ForceUpdate { get; set; }
    }
}
