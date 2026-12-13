namespace EPROGRAM.DAO.Entities.CounselingAreaTelejiggasha
{
    public class CounselingAreaTelejiggashaListRowDao
    {
        public int CounselingAreaTelejiggashaId { get; set; }
        public string CounselingArea { get; set; } = string.Empty;
        public string MonthName { get; set; } = string.Empty;
        public int? Year { get; set; }
        public int? CounselingCount { get; set; }
    }
}
