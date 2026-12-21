using QWQ.Web.BLL;
using QWQ.Web.ViewModels.Statistics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace QWQ.Web.Controllers
{
    [Authorize]
    public class StatisticsController : Controller
    {
        private readonly IStatisticsBLL statisticsBLL;

        public StatisticsController(IStatisticsBLL statisticsBLL)
        {
            this.statisticsBLL = statisticsBLL;
        }

        /// <summary>
        /// 顯示目前使用者的收支統計
        /// </summary>
        /// <param name="startDate">開始日期</param>
        /// <param name="endDate">結束日期</param>
        public IActionResult Index(DateTime? startDate, DateTime? endDate)
        {
            string? userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdValue))
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(userIdValue);
            DateTime today = DateTime.Today;
            DateTime selectedStartDate = startDate ?? new DateTime(today.Year, today.Month, 1);
            DateTime selectedEndDate = endDate ?? today;

            if (selectedStartDate.Date > selectedEndDate.Date)
            {
                StatisticsViewModel errorVM = new StatisticsViewModel
                {
                    StartDate = selectedStartDate,
                    EndDate = selectedEndDate,
                    ErrorMessage = "開始日期不可晚於結束日期"
                };

                return View(errorVM);
            }

            StatisticsViewModel statisticsVM = statisticsBLL.GetStatisticsByDateRange(
                userId,
                selectedStartDate,
                selectedEndDate);

            return View(statisticsVM);
        }
    }
}