namespace BookDemo.Models.VO
{
    public class UserDetailVO
    {
        public int Id { get; private set; }
        public string UserName { get; set; } = string.Empty;

        public string Nickname { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? AvatarPath { get; set; }
    }
}
