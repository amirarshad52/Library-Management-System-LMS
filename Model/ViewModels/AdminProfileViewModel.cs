namespace Model.ViewModels
{
    public class AdminProfileViewModel
    {
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Role { get; set; } = "Admin";

        public DateTime CreatedAt { get; set; }

        public bool IsActive { get; set; }

        public bool IsGoogleLinked { get; set; }
    }
}