namespace BookDemo.Models.VO
{
    public class LoginResultVO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? NickName { get; set; }
    }
}
