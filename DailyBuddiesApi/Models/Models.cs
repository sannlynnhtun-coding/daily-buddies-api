namespace DailyBuddiesApi.Models
{
    public class TblFamily
    {
        public string Id { get; set; } = null!;
        public string Name { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int DailyStreakReward { get; set; }
        public int WeeklyStreakReward { get; set; }
        public int MonthlyStreakReward { get; set; }
        public int YearlyStreakReward { get; set; }

        public virtual ICollection<TblUser> Users { get; set; } = new List<TblUser>();
        public virtual ICollection<TblTask> Tasks { get; set; } = new List<TblTask>();
    }

    public class TblUser
    {
        public string Id { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string? Email { get; set; }
        public string PasswordHash { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Role { get; set; } = null!;
        public string? AvatarTone { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? FamilyId { get; set; }
        public string? ParentId { get; set; }

        public virtual TblFamily? Family { get; set; }
        public virtual TblUser? Parent { get; set; }
        public virtual ICollection<TblUser> Children { get; set; } = new List<TblUser>();
        public virtual ICollection<TblTask> TasksCreated { get; set; } = new List<TblTask>();
        public virtual ICollection<TblTaskCompletion> TaskCompletions { get; set; } = new List<TblTaskCompletion>();
    }

    public class TblTask
    {
        public string Id { get; set; } = null!;
        public string FamilyId { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public string ReminderStyle { get; set; } = "FRIENDLY";
        public string Frequency { get; set; } = "DAILY";
        public string? DaysOfWeek { get; set; }
        public int Points { get; set; }
        public bool Active { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string CreatedById { get; set; } = null!;
        public string? RoutineTemplateId { get; set; }

        public virtual TblFamily Family { get; set; } = null!;
        public virtual TblUser CreatedBy { get; set; } = null!;
        public virtual ICollection<TblTaskCompletion> Completions { get; set; } = new List<TblTaskCompletion>();
    }

    public class TblTaskCompletion
    {
        public string Id { get; set; } = null!;
        public string TaskId { get; set; } = null!;
        public string ChildId { get; set; } = null!;
        public DateTime Date { get; set; }
        public string Status { get; set; } = "PENDING";
        public int SeedsEarned { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual TblTask Task { get; set; } = null!;
        public virtual TblUser Child { get; set; } = null!;
    }
}
