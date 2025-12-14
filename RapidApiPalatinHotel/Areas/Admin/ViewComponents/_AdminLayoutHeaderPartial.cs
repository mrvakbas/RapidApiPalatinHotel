using Microsoft.AspNetCore.Mvc;

namespace RapidApiPalatinHotel.Areas.Admin.ViewComponents
{
    public class _AdminLayoutHeaderPartial : ViewComponent
    {
		public IViewComponentResult Invoke()
		{
			return View();
		}
	}
}
