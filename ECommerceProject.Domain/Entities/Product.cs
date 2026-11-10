using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceProject.Domain.Entities
{
    public class Product:BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string PictureUrl { get; set; } = null!;
        public decimal Price { get; set; }
        public Guid ProductBrandId { get; set; }
        public ProductBrand ProductBrand { get; set; } = null!;
        public Guid ProductTypeId { get; set; }
        public ProductType ProductType { get; set; } = null!;
    }
}
