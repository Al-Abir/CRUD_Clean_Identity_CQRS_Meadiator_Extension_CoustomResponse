using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitectureDemo.Domain.Base
{
    public abstract class BaseEntity<T>
    {
        public T Id { get; set; } = default!;

        public DateTime createdAt { get; set; } = DateTime.UtcNow;

        public string CreateBy { get; set; } =string.Empty;


        public DateTime? LastModifiedAt { get; set; }

        public string? LastModifiedBy { get; set; }

    }

    public abstract class BaseAuditableEntity<T> : BaseEntity<T>
    {
        public bool IsDeleted { get; set; } = false;
    }
}
