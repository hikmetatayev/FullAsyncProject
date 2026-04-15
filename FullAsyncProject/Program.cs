using FullAsyncProject.Data;
using FullAsyncProject.DataAccess.Concrete.EntityFramework;
using FullAsyncProject.Entities;
using FullAsyncProject.Services.Concrete;

namespace FullAsyncProject
{
    internal class Program
    {
        static async Task StartAsync()
        {
            var context = new StepDBContext();
            var productDal = new EFProductDal(context);
            var productService = new ProductService(productDal);

            //var newProduct = new Product
            //{
            //    Name = "IPAD",
            //    Description = "Good Tablet",
            //    Price = 950,
            //    Quantity = 340
            //};

            //await productService.AddAsync(newProduct);

            var products = await productService.GetListAsync();
            foreach (var product in products)
            {
                Console.WriteLine($"{product.Name} - {product.Description} - {product.Price}$");
            }
        }
        static async void Caller()
        {
            await StartAsync();
        }
        static void Main(string[] args)
        {
            Caller();
            Console.ReadLine();
        }
    }
}
