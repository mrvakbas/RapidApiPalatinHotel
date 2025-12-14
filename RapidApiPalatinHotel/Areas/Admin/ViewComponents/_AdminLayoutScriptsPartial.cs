using Microsoft.AspNetCore.Mvc;

namespace RapidApiPalatinHotel.Areas.Admin.ViewComponents
{
    public class _AdminLayoutScriptsPartial : ViewComponent
	{
		public IViewComponentResult Invoke()
		{
			return View();
		}
	}
}
