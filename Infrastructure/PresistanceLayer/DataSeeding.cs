using DomainLayer.Contract;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using PresistanceLayer.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PresistanceLayer
{
    public class DataSeeding(StoreDbContext _storeDbContext ) : IDataSeeding
    {
        public void Dataseeding()
        {
           
            if (_storeDbContext.Database.GetPendingMigrations().Any()) 
                _storeDbContext.Database.Migrate();

            if (!_storeDbContext.productBrands.Any()) 
            {
                var ProductBrandsData = File.ReadAllText(@"..\Infrastructure\PresistanceLayer\Data\DataSeeding\brands.json");
                var Brands = JsonSerializer.Deserialize<List<ProductBrand>>(ProductBrandsData);
                if (Brands is not null &&  Brands.Any())
                {
                    _storeDbContext.productBrands.AddRange(Brands);
                }
            
            }

             if (!_storeDbContext.ProductTypes.Any()) 
             {
                var ProductTypesData = File.ReadAllText(@"..\Infrastructure\PresistanceLayer\Data\DataSeeding\types.json");
                var Types = JsonSerializer.Deserialize<List<ProductType>>(ProductTypesData);
                if (Types is not null && Types.Any())
                {
                    _storeDbContext.ProductTypes.AddRange(Types);
                }
            
             }

            if (!_storeDbContext.Products.Any())
            {
                var ProductData = File.ReadAllText(@"..\Infrastructure\PresistanceLayer\Data\DataSeeding\products.json");
                var products = JsonSerializer.Deserialize<List<Product>>(ProductData);
                if (products is not null && products.Any())
                {
                    _storeDbContext.Products.AddRange(products);
                }

            }

             _storeDbContext.SaveChanges();
        }

             
    }
}
