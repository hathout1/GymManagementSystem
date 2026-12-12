using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Membership
{
    public class CreateMembershipViewModel
    {
        [Display(Name = "Member")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a member.")]
        public int MemberId { get; set; }
        [Display(Name = "Plan")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a plan.")]
        public int PlanId { get; set; }
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }
    }
}
