using CleanArchMvc.Application.DTOs;
using CleanArchMvc.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanArchMVC.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            this._productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> Get()
        {
            var products = await _productService.GetProducts();

            if (products == null || !products.Any())
            {
                return NotFound("Products not found");
            }

            return Ok(products);
        }

        [HttpGet("{id:int}", Name = "GetProduct")]
        public async Task<ActionResult<ProductDTO>> Get(int id)
        {
            var product = await _productService.GetProductById(id);

            if (product == null) return NotFound("Product not found");

            return Ok(product);
        }

        [HttpPut]
        public async Task<ActionResult<ProductDTO>> Post([FromBody] ProductDTO product)
        {
            if (product == null) return BadRequest("Invalid Data");

            var productResult = await _productService.Add(product);

            return new CreatedAtRouteResult("GetProduct", new { id = productResult.Id }, product);
        }

        [HttpPut("id:int")]
        public async Task<ActionResult<ProductDTO>> Put(int id, ProductDTO product)
        {
            if (id != product.Id) return BadRequest();

            if(product == null) return BadRequest("Invalid Data");

            await _productService.Update(product);

            return Ok(product);
        }

        [HttpDelete("id:int")]
        public async Task<ActionResult<ProductDTO>> Delete(int id)
        {
            var product = _productService.GetProductById(id);

            if (product == null) return NotFound("Product not found");

            await _productService.Remove(id);

            return NoContent();
        }
    }
}
