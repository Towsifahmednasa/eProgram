namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class MainDashboardBlueStarAreaDistrictDao
    {
        public string AreaOfficeName { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;
        public string ThanaName { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public int NumberOfBsp { get; set; }
        public int MaleCount { get; set; }
        public int FemaleCount { get; set; }
        public int UrbanCount { get; set; }
        public int RuralCount { get; set; }
    }
}
