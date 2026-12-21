using System.ComponentModel.DataAnnotations;

namespace QWQ.Web.ViewModels.AI
{
    public class AIChatViewModel
    {
        [Required(ErrorMessage = "請輸入問題")]
        [MaxLength(500, ErrorMessage = "問題不可超過 500 個字")]
        [Display(Name = "想詢問的問題")]
        public string Question { get; set; } = "";

        public string? Answer { get; set; }
    }
}