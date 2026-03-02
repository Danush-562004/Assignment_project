namespace TimesheetHRAPI.Models
{
    public enum OvertimeCalculationType { Daily, Weekly }

    /// <summary>
    /// Company-wide or department-level overtime policy rules.
    /// </summary>
    public class OvertimeRule
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public OvertimeCalculationType CalculationType { get; set; } = OvertimeCalculationType.Weekly;

        // Thresholds
        public decimal StandardHoursPerDay { get; set; } = 8m;
        public decimal StandardHoursPerWeek { get; set; } = 40m;

        // Multipliers
        public decimal OvertimeMultiplier { get; set; } = 1.5m;
        public decimal DoubleTimeMultiplier { get; set; } = 2.0m;
        public decimal DoubleTimeThresholdHours { get; set; } = 12m;  // hours/day for double time

        // Scope
        public string? ApplicableDepartment { get; set; }  // null = all departments
        public bool IsActive { get; set; } = true;
        public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow;
        public DateTime? EffectiveTo { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
