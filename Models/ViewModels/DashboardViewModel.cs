// Models/ViewModels/DashboardViewModel.cs
namespace Lap4.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public decimal Revenue { get; set; }
    }
}