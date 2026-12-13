using System.Collections.Generic;

namespace EPROGRAM.Web.Models.Menu
{
    public class MenuStepOne
    {
        public int SL { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public string? ControllerName { get; set; }
        public string? ActionName { get; set; }
        public string? IconClass { get; set; }

        public List<MenuStepTwo> MenuStepTwoList { get; set; } = new();
    }
}
