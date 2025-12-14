using Microsoft.AspNetCore.Mvc;

namespace RapidApiPalatinHotel.Areas.Admin.ViewComponents
{
    public class _AdminLayoutSidebarPartial : ViewComponent
	{
		public IViewComponentResult Invoke()
		{
			return View();
		}
	}
}
