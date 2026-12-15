using MVC2.Entities.Enums;

namespace MVC2.ViewModels.SessionViews
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public string TrainerName { get; set; }
        public TimeOnly TimeRangeDisplay {  get; set; }
        public TimeSpan Duration { get; set; }
        public SessionStatus Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
    }
}
