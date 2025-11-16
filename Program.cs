using Delegate.Models;
using Delegate.Service;

CategoryService categoryService = new CategoryService();
ProductService productService = new ProductService();

categoryService.Add(new Category("Cars", DateTime.Now));
productService.Add(new Product("Bmw", 2300, 45000, "Qara", "Canavardi qaqam", DateTime.Now));
productService.Add(new Product("Mercedec", 2500, 32000, "Ag", "2.2CDI", DateTime.Now));

Console.WriteLine("AllCategories");
foreach (var category in categoryService.GetAll())
{
    Console.WriteLine(category);

}

Console.WriteLine("AllProduct");
foreach (var product in productService.GetAll())
{
    Console.WriteLine(product);
}

//categoryService.Delete(2);
//Console.WriteLine("Deleted successfully");

//productService.Delete(2);

//Console.WriteLine("Find category(ById):");

