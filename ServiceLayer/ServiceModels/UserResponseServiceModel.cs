namespace ServiceLayer.ServiceModels
{
    public class UserResponseServiceModel
    {
        public string Email { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int SellerId { get; set; }
    }
}
