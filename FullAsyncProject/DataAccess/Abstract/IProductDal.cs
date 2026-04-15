using FullAsyncProject.Entities;
using FullAsyncProject.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullAsyncProject.DataAccess.Abstract
{
    //Dal => Data Access Layer
    public interface IProductDal:IEntityRepository<Product>
    {
    }
}
