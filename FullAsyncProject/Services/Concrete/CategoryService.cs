using FullAsyncProject.DataAccess.Concrete.EntityFramework;
using FullAsyncProject.Entities;
using FullAsyncProject.Services.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using FullAsyncProject.DataAccess.Abstract;


namespace FullAsyncProject.Services.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryDal _categoryDal;
        public CategoryService(ICategoryDal categoryDal)
        {
            _categoryDal = categoryDal;
        }

        public async Task<Category> AddAsync(Category entity)
        {
            return await _categoryDal.AddAsync(entity);
        }

        public async Task<bool> DeleteAsync(Category entity)
        {
            return await _categoryDal.DeleteAsync(entity);
        }

        public async Task<Category?> GetAsync(Expression<Func<Category, bool>> filter)
        {
            return await _categoryDal.GetAsync(filter);
        }

        public async Task<List<Category>> GetListAsync(Expression<Func<Category, bool>> filter = null)
        {
            return await _categoryDal.GetListAsync(filter);
        }

        public async Task<Category> UpdateAsync(Category entity)
        {
            return await _categoryDal.UpdateAsync(entity);
        }
    }
}
