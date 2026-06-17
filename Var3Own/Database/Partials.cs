using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Var3Own.Database
{
    internal class Partials
    {
    }
    public partial class Product
    {
        public bool hasDiscount => discount > 0;
        public bool highDiscount => discount > 12;
        public bool outOfStock => inStock == 0;
        public decimal finalPrice => (decimal)(price * (1 - discount / 100m));
        public string imagePath
        {
            get
            {
                if (!string.IsNullOrEmpty(photo))
                {
                    string path = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "Assets",
                        photo);

                    if (File.Exists(path))
                        return path;
                }
                return Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Assets",
                    "picture.png");
            }

        }
    }
    public partial class PickupPoint
    {
        public string FullAdress => $"{Street.City.name}, {Street.name}, {houseNumber}";
    }
     //public Product()
     //   {
     //       this.ProductOrder = new HashSet<ProductOrder>();
     //   }

     //   public int id { get; set; }
     //   public string article { get; set; }
     //   public string name { get; set; }
     //   public Nullable<int> unitId { get; set; }
     //   public Nullable<decimal> price { get; set; }
     //   public Nullable<int> supplierId { get; set; }
     //   public Nullable<int> manufacturerId { get; set; }
     //   public Nullable<int> categoryId { get; set; }
     //   public Nullable<int> discount { get; set; }
     //   public Nullable<int> inStock { get; set; }
     //   public string description { get; set; }
     //   public string photo { get; set; }

     //   public virtual Manufacturer Manufacturer { get; set; }
     //   public virtual ProductCategory ProductCategory { get; set; }
     //   public virtual Supplier Supplier { get; set; }
     //   public virtual Unit Unit { get; set; }
     //   public virtual ICollection<ProductOrder> ProductOrder { get; set; }
    }
