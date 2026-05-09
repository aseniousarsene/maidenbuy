using System;
using System.Collections;
using Core.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController: ControllerBase
{
    //  the StoreContext not only defines the structure of the sql database with its dset for each table but also actually bring in the data from the database which gets stored in memory 
    private readonly StoreContext context;

//    the service is injected as the StoreContext is not just a typeof but an object representing the StoreContext
    public ProductsController(StoreContext context)
  {
        this.context = context;
    }


  [HttpGet]

//   Task<T> - The method is asynchronous. that the type for async, then ActionResult<T> - Can return HTTP status codes (200 OK, 404 Not Found, etc.) AND data . can return an object with that , the the data can be - IEnumerable<Product> - Flexible return type (can return List, Array, or any collection)
//   Task<Product>     = "A promise that a Product will arrive in the future"
// Task<List<Product>> = "A promise that a List of Products will arrive in the future"
// Task<int>         = "A promise that an int will arrive in the future"
//  basically ActionResult is like an object blueprint that can have (200 OK, 404 Not Found, etc.) AND data 
//  we are diluting it to return a list of products
  public async Task<ActionResult<IEnumerable<Product>>> GetProducts ()
  {
        //  well product is of type dbset<product> , until it's change to list it's still a querry and has not yet beeen loaded into memery , can aslo be of type Ienumerable which will query on wach iteration
         return await context.Products.ToListAsync();

  }

  [HttpGet("{id:int}")] // the request will look like api/products/3, any request with id will come here . the id in the route attribute can be used in the function, id is a route param 
  
  public async Task<ActionResult<Product>> GetProduct (int id)
    {
        var product = await context.Products.FindAsync(id);

        if (product==null) return NotFound();

        return product;

    }

    [HttpPost]
 
    public async Task<ActionResult<Product>> CreateProduct (Product product)
    {
        context.Products.Add(product);

        await context.SaveChangesAsync();

        return product;
    }

    [HttpPut("{id:int}")]

    public async Task<ActionResult> UpdateProduct (Product product, int id)
    {
    //   couple of checks for pushing modifying the product 
      if (product.Id != id || !ProductExists(id))
        {
            return BadRequest("Cannot update this product");
        }
        // if all is good , we tell context to check the state of this product and that is been modified

        context.Entry(product).State = EntityState.Modified;

        //  then we sync it to the database 
        await context.SaveChangesAsync();

        return NoContent();
    }

    //  this method checks if the id matches any product in the context 


    [HttpDelete("{id:int}")]

    public async Task<ActionResult> DeleteProduct (int id)
    {
       var product = await context.Products.FindAsync(id);

       if (product == null) return NotFound();
       
       context.Products.Remove(product);

        //  then we sync it to the database 
        await context.SaveChangesAsync();


        return NoContent();
    }


    private bool ProductExists (int id)
    {
        // the any method will check any of the product , and in the call back ww can chexk if ids match 
        return context.Products.Any(x=>x.Id==id);

    }
}
