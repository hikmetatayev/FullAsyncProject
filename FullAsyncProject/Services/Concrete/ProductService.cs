using FullAsyncProject.DataAccess.Abstract;
using FullAsyncProject.Entities;
using FullAsyncProject.Services.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace FullAsyncProject.Services.Concrete
{
    public class ProductService : IProductService
    {
        private readonly IProductDal _productDal;

        public ProductService(IProductDal productDal)
        {
            _productDal = productDal;
        }

        public async Task<Product> AddAsync(Product entity)
        {
            return await _productDal.AddAsync(entity);
        }

        public async Task<bool> DeleteAsync(Product entity)
        {
            return await _productDal.DeleteAsync(entity);
        }

        public async Task<Product?> GetAsync(Expression<Func<Product, bool>> filter)
        {
            return await _productDal.GetAsync(filter);
        }

        public async Task<List<Product>> GetListAsync(Expression<Func<Product, bool>> filter = null)
        {
            return await _productDal.GetListAsync(filter);
        }

        public async Task<Product> UpdateAsync(Product entity)
        {
            return await _productDal.UpdateAsync(entity);
        }
    }
}
