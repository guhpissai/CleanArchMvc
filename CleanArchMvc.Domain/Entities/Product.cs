using CleanArchMvc.Domain.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace CleanArchMvc.Domain.Entities
{
    public sealed class Product : Entity
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }
        public string Image { get; private set; }

        public Product(string name, string description, decimal price, int stock, string image)
        {
            ValidateDomain(name, description, price, stock, image);
        } 

        public Product(int id, string name, string description, decimal price, int stock, string image)
        {
            DomainExcepptionValidation.When(id < 0, "Invalid Id value");
            ValidateDomain(name, description, price, stock, image);
            Id = id;
        }


        private void ValidateDomain(string name, string description, decimal price, int stock, string image)
        {
            DomainExcepptionValidation.When(string.IsNullOrEmpty(name), "Invalid name. Name is required");
            DomainExcepptionValidation.When(name.Length < 3, "Invalid name, too short, minimum 3 characters");

            DomainExcepptionValidation.When(string.IsNullOrEmpty(description), "Invalid name. Name is required");
            DomainExcepptionValidation.When(description.Length < 5, "Invalid description, too short, minimum 3 characters");

            DomainExcepptionValidation.When(Price < 0, "Invalid price value");

            DomainExcepptionValidation.When(Stock < 0, "Invalid price value");

            DomainExcepptionValidation.When(Image.Length > 250, "Invalid image name, too long, maximum 250 characters");

            Name = name;
            Description = description;
            Price = price;
            Stock = stock;
            Image = image;
        }

        public void Update(string name, string description, decimal price, int stock, string image, int categoryId)
        {
            ValidateDomain(name, description, price, stock, image);
            CategoryId = categoryId;
        }

        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
