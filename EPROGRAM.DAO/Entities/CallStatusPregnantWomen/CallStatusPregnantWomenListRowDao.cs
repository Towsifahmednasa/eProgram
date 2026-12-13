namespace EPROGRAM.DAO.Entities.CallStatusPregnantWomen
{
    public class CallStatusPregnantWomenListRowDao
    {
        public int CallStatusPregnantWomenId { get; set; }
        public int? FirstFollowUp { get; set; }
        public int? SecondFollowUp { get; set; }
        public int? ThirdFollowUp { get; set; }
        public int? FourthFollowUp { get; set; }
        public int? FifthFollowUp { get; set; }
        public int? SixthFollowUp { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public int? Year { get; set; }
    }
}
