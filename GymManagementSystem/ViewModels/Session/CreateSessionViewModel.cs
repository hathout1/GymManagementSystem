using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Session
{
    public class CreateSessionViewModel
    {
        [Required(ErrorMessage = "Description is required!")]
        [StringLength(200, MinimumLength = 2)]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Start Date is required!")]
        [DataType(DataType.DateTime)]
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "End Date is required!")]
        [DataType(DataType.DateTime)]
        public DateTime? EndDate { get; set; }

        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25.")]
        public int Capacity { get; set; }

        [Display(Name = "Trainer")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a trainer.")]
        public int TrainerId { get; set; }
    }
}
