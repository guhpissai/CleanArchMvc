using AutoMapper;
using CleanArchMvc.Application.DTOs;
using CleanArchMvc.Application.Interfaces;
using CleanArchMvc.Application.Products.Commands;
using CleanArchMvc.Application.Products.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CleanArchMvc.Application.ProductServices
{
    public class ProductService : IProductService
    {
        private readonly IMapper _mapper;
        private readonly IMediator _meadiator;
        public ProductService(IMapper mapper, IMediator mediator)
        {
            _mapper = mapper;
            _meadiator = mediator;
        }

        public async Task<IEnumerable<ProductDTO>> GetProducts()
        {
            var productsQuery = new GetProductsQuery();

            if (productsQuery == null)
                throw new Exception($"Entity could not be load");

            var productsEntity = await _meadiator.Send(productsQuery);
            return _mapper.Map<IEnumerable<ProductDTO>>(productsEntity);
        }

        public async Task<ProductDTO> GetProductById(int? id)
        {
            var productQuery = new GetProductByIdQuery(id.Value);

            if (productQuery == null)
                throw new Exception("Entity could not be load");

            var result = await _meadiator.Send(productQuery);
            return _mapper.Map<ProductDTO>(result);
        }

        public async Task<ProductDTO> Add(ProductDTO productDTO)
        {
            var productCreateCommand = _mapper.Map<ProductCreateCommand>(productDTO);

            if (productCreateCommand == null)
                throw new Exception($"Entity could not be load");

            var result = _mapper.Map<ProductDTO>(await _meadiator.Send(productCreateCommand));

            return result;
        }

        public async Task Remove(int? id)
        {
            var productCommand = new ProductRemoveCommand(id.Value);

            if (productCommand == null)
                throw new Exception($"Entity could not be load");

            await _meadiator.Send(productCommand);
        }

        public async Task Update(ProductDTO productDTO)
        {
            var productUpdateCommand = _mapper.Map<ProductUpdateCommand>(productDTO);

            if (productUpdateCommand == null)
                throw new Exception($"Entity could not be load");

            await _meadiator.Send(productUpdateCommand);
        }
    }
}
