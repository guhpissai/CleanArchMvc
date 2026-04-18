using CleanArchMvc.Domain.Entities;
using FluentAssertions;
using System;
using Xunit;

namespace CleanArchMvc.Domain.Tests
{
    public class ProductUnitTest1
    {
        [Fact]
        public void CreateProduct_WithValidParameters_ResultObjectValidState()
        {
            Action action = () => new Product(1, "New Product", "Product Description", 9.99M, 99, "someprocutimage");
            action.Should()
                .NotThrow<CleanArchMvc.Domain.Validation.DomainExceptionValidation>();
        }

        [Fact]
        public void CreateProduct_WithInvalidId_DomainExceptionInvalidId()
        {
            Action action = () => new Product(-1, "New Product", "Product Description", 9.99M, 99, "someprocutimage");
            action.Should()
                .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
                .WithMessage("Invalid Id value");
        }

        [Fact]
        public void CreateProduct_WithInvalidNameValue_DomainExceptionInvalidNameValue()
        {
            Action action = () => new Product(1, "Pr", "Product Description", 9.99M, 99, "someprocutimage");
            action.Should()
                .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
                .WithMessage("Invalid name, too short, minimum 3 characters");
        }

        [Fact]
        public void CreateProduct_WithEmptyNameValue_DomainExceptionEmptyNameValue()
        {
            Action action = () => new Product(1, "", "Product Description", 9.99M, 99, "someprocutimage");
            action.Should()
                .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
                .WithMessage("Invalid name. Name is required");
        }

        [Fact]
        public void CreateProduct_WithNullNameValue_DomainExceptionNullValue()
        {
            Action action = () => new Product(1, null, "Product Description", 9.99M, 99, "someprocutimage");
            action.Should()
                .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
                .WithMessage("Invalid name. Name is required");
        }

        [Fact]
        public void CreateProduct_WithInvalidDescriptionValue_DomainExceptionInvalidDescriptionValue()
        {
            Action action = () => new Product(1, "New Product", "Pr", 9.99M, 99, "someprocutimage");
            action.Should()
                .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
                .WithMessage("Invalid description, too short, minimum 3 characters");
        }

        [Fact]
        public void CreateProduct_WithEmptyDescriptionValue_DomainExceptionEmptyDescriptionValue()
        {
            Action action = () => new Product(1, "New Product", "", 9.99M, 99, "someprocutimage");
            action.Should()
                .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
                .WithMessage("Invalid description. Description is required");
        }

        [Fact]
        public void CreateProduct_WithNullDescriptionValue_DomainExceptionNullDescriptionValue()
        {
            Action action = () => new Product(1, "New Product", null, 9.99M, 99, "someprocutimage");
            action.Should()
                .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
                .WithMessage("Invalid description. Description is required");
        }


        [Fact]
        public void CreateProduct_WithNullImageValue_NullImageValue()
        {
            Action action = () => new Product(1, "New Product", "Product Description", 9.99M, 99, null);
            action.Should()
                .NotThrow<CleanArchMvc.Domain.Validation.DomainExceptionValidation>();
        }

        [Fact]
        public void CreateProduct_WithInvalidImageLength_DomainExceptionInvalidImageLength()
        {
            Action action = () => new Product(1, "New Product", "Product Description", 9.99M, 99, new string('a', 251));
            action.Should()
                .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
                .WithMessage("Invalid image name, too long, maximum 250 characters");
        }

        [Fact]
        public void CreateProduct_WithInvalidPriceValue_DomainExceptionInvalidPriceValue()
        {
            Action action = () => new Product(1, "New Product", "Product Description", -1, 99, "someprocutimage");
            action.Should()
                .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
                .WithMessage("Invalid price value");
        }

        [Fact]
        public void CreateProduct_WithInvalidStockValue_DomainExceptionInvalidStockValue()
        {
            Action action = () => new Product(1, "New Product", "Product Description", 9.99M, -1, "someprocutimage");
            action.Should()
                .Throw<CleanArchMvc.Domain.Validation.DomainExceptionValidation>()
                .WithMessage("Invalid stock value");
        }
    }
}
