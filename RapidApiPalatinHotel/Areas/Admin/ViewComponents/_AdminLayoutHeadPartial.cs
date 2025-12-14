using Microsoft.AspNetCore.Mvc;

namespace RapidApiPalatinHotel.Areas.Admin.ViewComponents
{
    public class _AdminLayoutHeadPartial : ViewComponent
    {
		public IViewComponentResult Invoke()
		{
			return View();
		}
	}
}
