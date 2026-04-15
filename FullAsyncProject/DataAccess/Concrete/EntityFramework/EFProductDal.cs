using FullAsyncProject.Data;
using FullAsyncProject.DataAccess.Abstract;
using FullAsyncProject.Entities;
using FullAsyncProject.Repositories.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullAsyncProject.DataAccess.Concrete.EntityFramework
{
    public class EFProductDal:EntityFrameworkRepositoryBase<Product,StepDBContext>,IProductDal
    {
        public EFProductDal(StepDBContext context)
            :base(context)
        {
        }
    }
}
