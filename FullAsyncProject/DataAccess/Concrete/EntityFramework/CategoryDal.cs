using FullAsyncProject.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FullAsyncProject.Entities;
using FullAsyncProject.DataAccess.Abstract;
using FullAsyncProject.Repositories.EntityFramework;

namespace FullAsyncProject.DataAccess.Concrete.EntityFramework
{
    public class CategoryDal:EntityFrameworkRepositoryBase<Category, StepDBContext>, ICategoryDal
    {
        public CategoryDal(StepDBContext context) : base(context)
        {
        }
    }
}
