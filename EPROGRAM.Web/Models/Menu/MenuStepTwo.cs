using System.Collections.Generic;

namespace EPROGRAM.Web.Models.Menu
{
    public class MenuStepTwo
    {
        public int SL { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public string? ControllerName { get; set; }
        public string? ActionName { get; set; }

        public List<MenuStepThree> MenuStepThreeList { get; set; } = new();
    }
}
