using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EPROGRAM.Web.Extensions;
using EPROGRAM.Web.Models.Menu;
using EPROGRAM.Web.Services;

namespace EPROGRAM.Web.ViewComponents
{
    public class SidebarMenuViewComponent : ViewComponent
    {
        private const string MenuSessionKey = "MenuList";
        private const string MenuVersionSessionKey = "MenuListVersion";
        private const string CurrentMenuVersion = "2026-12-07-v2";

        public IViewComponentResult Invoke()
        {
            List<MenuStepOne>? menuList = HttpContext.Session.GetObject<List<MenuStepOne>>(MenuSessionKey);
            string? cachedVersion = HttpContext.Session.GetString(MenuVersionSessionKey);

            if (menuList == null || cachedVersion != CurrentMenuVersion)
            {
                int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
                var service = new MenuService();
                menuList = service.GetMenuStepOne(userId);
                HttpContext.Session.SetObject(MenuSessionKey, menuList);
                HttpContext.Session.SetString(MenuVersionSessionKey, CurrentMenuVersion);
            }

            return View(menuList ?? new List<MenuStepOne>());
        }
    }
}
