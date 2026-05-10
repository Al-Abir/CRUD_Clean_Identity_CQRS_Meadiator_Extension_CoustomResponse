using CleanArchitectureDemo.Domain.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitectureDemo.Domain.Entities
{
    public class Product : BaseAuditableEntity<Guid>
    {

        public string Name { get; private set; } = string.Empty;

        public decimal Price { get; private set; }

        private Product() { }


        public static Product Create(String  name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception("Invaild Name");
            }

            if (price <= 0) {

                throw new Exception("Invaild Price");
            
            }

            return new Product
            {
                Id = Guid.NewGuid(),
                Name = name,
                Price = price,
            };
        }
    }
}
