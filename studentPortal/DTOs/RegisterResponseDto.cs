namespace studentPortal.DTOs
{
    public class RegisterResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public UserInfoDto User { get; set; } = new UserInfoDto();
    }
}
