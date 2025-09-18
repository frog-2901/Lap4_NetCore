using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace YourProject.Areas.Admin.Controllers
{
	[Area("Admin")]
	public class BaseAdminController : Controller
	{
		public BaseAdminController()
		{
			// Set layout mặc định cho tất cả admin controllers
			ViewData["Layout"] = "~/Views/Shared/_AdminLayout.cshtml";
		}

		// Helper methods
		protected void SetSuccessMessage(string message)
		{
			TempData["SuccessMessage"] = message;
		}

		protected void SetErrorMessage(string message)
		{
			TempData["ErrorMessage"] = message;
		}

		protected void SetInfoMessage(string message)
		{
			TempData["InfoMessage"] = message;
		}

		protected void SetWarningMessage(string message)
		{
			TempData["WarningMessage"] = message;
		}
	}
}