using CleanArchMvc.Domain.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchMvc.Domain.Entities
{
    public sealed class Category : Entity
    {
        public string Name { get; private set; }

        public Category(string name)
        {
            ValidateDomain(name);
        }

        public Category(int id, string name)
        {
            DomainExcepptionValidation.When(id < 0, "Invalid Id value");
            Id = id;
            ValidateDomain(name);
        }
        public ICollection<Product> Products { get; set; }
        private void ValidateDomain(string name)
        {
            DomainExcepptionValidation.When(string.IsNullOrEmpty(name), "Invalid name. Name is required");
            DomainExcepptionValidation.When(name.Length < 3, "Invalid name, too short, minimum 3 characters");

            Name = name;
        }

        public void Update(string name)
        {
            ValidateDomain(name);
        }
    }
}
