namespace EPROGRAM.DAO.Entities.Provider
{
    public class UserWiseProviderAssignedProviderDao
    {
        public int ProviderId { get; set; }
        public int UserId { get; set; }
        public int UserWiseProviderAssignMasterId { get; set; }
        public string UserName { get; set; } = string.Empty;
    }
}
