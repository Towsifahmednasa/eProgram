namespace EPROGRAM.Web.Models.Menu
{
    public class MenuOperation
    {
        public int SL { get; set; }
        public int MenuSL { get; set; }
        public int SubMenuSL { get; set; }
        public int ParentId { get; set; }
        public int MenuStep { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public string? ControllerName { get; set; }
        public string? ActionName { get; set; }
        public string? IconClass { get; set; }
    }
}
