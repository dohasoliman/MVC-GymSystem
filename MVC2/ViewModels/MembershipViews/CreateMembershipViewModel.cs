using System.ComponentModel.DataAnnotations;

namespace MVC2.ViewModels.MembershipViews
{
    public class CreateMembershipViewModel
    {
        [Required(ErrorMessage ="pls choose a plan")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }
        [Required(ErrorMessage = "pls choose a member")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }
        [DataType(DataType.DateTime)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }
    }
}
