using System.ComponentModel.DataAnnotations;

namespace SecureAPI_JWT.Models
{
    public class AddRoleModel
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty;
    }
}