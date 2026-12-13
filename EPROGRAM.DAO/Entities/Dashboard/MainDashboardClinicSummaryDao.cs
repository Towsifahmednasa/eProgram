namespace EPROGRAM.DAO.Entities.Dashboard
{
    public class MainDashboardClinicSummaryDao
    {
        public string ClinicName { get; set; } = string.Empty;
        public int TotalClients { get; set; }
        public decimal TotalRevenue { get; set; }
        public int NewClients { get; set; }
        public decimal LabRevenue { get; set; }
        public decimal AppointmentRevenue { get; set; }
        public decimal ClientGrowth { get; set; }
        public decimal RoutineConsultation { get; set; }
        public decimal SpecialistConsultation { get; set; }
        public decimal PathologicalTest { get; set; }
        public int TotalClientFlow { get; set; }
    }
}
