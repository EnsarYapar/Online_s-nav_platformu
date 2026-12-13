namespace Online_sınav_platformu.ViewModels
{
    public class UserRoleModel
    {
        public string UserId { get; set; } = string.Empty;
        public string RoleId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public bool IsInRole { get; set; }
    }
}
