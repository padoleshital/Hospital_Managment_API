using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Managment.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set;  } = Guid.NewGuid();
        public string FirstName { get; set; } = null!;
        public string MiddleName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        
        public string Role { get; set; } // e.g., Admin, Doctor, Nurse, Receptionist

        public List<RefreshToken> RefreshTokens { get; set; } = new();
    }
}
