using EPROGRAM.DAO.Entities.ProjectionTarget;

namespace EPROGRAM.DAO.Entities.NewProjectionTarget
{
    public class NewProjectionTargetDao : ProjectionTargetDao
    {
        public int AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
    }

    public class NewProjectionTargetListDao : ProjectionTargetListDao
    {
        public int AreaOfficeId { get; set; }
        public string AreaOfficeName { get; set; } = string.Empty;
        public string BaseUnit { get; set; } = string.Empty;
        public decimal UnitPriceTP { get; set; }
    }

    public class NewProjectionTargetDetailDao : ProjectionTargetDetailDao
    {
    }
}
