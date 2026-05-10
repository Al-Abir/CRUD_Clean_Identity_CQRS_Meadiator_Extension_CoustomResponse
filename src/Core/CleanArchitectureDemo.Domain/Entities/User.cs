using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitectureDemo.Domain.Entities
{
    public class User : IdentityUser<Guid>
    {
        public string FullName { get; set; } = string.Empty;

        public UserStatus status { get; set; }  = UserStatus.Active;

        public ICollection<Role> UsersRoles { get; set; } = new List<Role>();

    }

    public enum UserStatus { Active,InActive,Suspend}

}
