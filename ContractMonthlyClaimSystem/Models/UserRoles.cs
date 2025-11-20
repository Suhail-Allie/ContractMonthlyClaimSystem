namespace ContractMonthlyClaimSystem.Models
{
    public static class UserRoles
    {
        public const string Lecturer = "Lecturer";
        public const string Coordinator = "Coordinator";
        public const string Manager = "Manager";
        public const string HR = "HR";
        public const string Admin = "Admin";
    }

    public class ApplicationUser
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class LecturerProfile
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public decimal DefaultHourlyRate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}