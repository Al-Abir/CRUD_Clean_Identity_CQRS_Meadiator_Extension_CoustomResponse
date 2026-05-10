using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitectureDemo.Domain.Entities
{
    public class Role :IdentityRole<Guid>
    {

        public string Description { get; set; } = string.Empty;

        public Role() { }

        public Role(string name , string description)
        {
            Name = name;
            NormalizedName =  name.ToUpperInvariant();
            Description = description;
        }
    }
}
