using System.ComponentModel.DataAnnotations;

namespace MVC2.ViewModels.SessionViews
{
    public class CreateSessionViewModel
    {

        public int SessionId { get; set; }
        [Required(ErrorMessage = "pls choose a trainer")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }
        [DataType(DataType.DateTime)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }
        [DataType(DataType.DateTime)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }
        [Range(1,25)]
        public int Capacity { get; set; }
        public string Description { get; set; }

    }
}
