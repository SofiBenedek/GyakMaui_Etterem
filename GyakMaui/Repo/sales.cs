using GyakMaui.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GyakMaui.Repo
{
    public class sales
    {
        private readonly List<RestaurantSale> _sales = new()
            {
            new RestaurantSale { Id = 1,  RestaurantName = "Tisza Bistro",        FoodName = "Hamburger",        Quantity = 3, UnitPriceFt = 2800, Date = new DateTime(2026, 1, 10), IsPaid = true  },
            new RestaurantSale { Id = 2,  RestaurantName = "Tisza Bistro",        FoodName = "Sült krumpli",     Quantity = 2, UnitPriceFt = 1200, Date = new DateTime(2026, 1, 10), IsPaid = true  },
            new RestaurantSale { Id = 3,  RestaurantName = "Tisza Bistro",        FoodName = "Cola",             Quantity = 4, UnitPriceFt = 650,  Date = new DateTime(2026, 1, 11), IsPaid = false },
            new RestaurantSale { Id = 4,  RestaurantName = "Tisza Bistro",        FoodName = "Hamburger",        Quantity = 1, UnitPriceFt = 2800, Date = new DateTime(2026, 1, 12), IsPaid = true  },

            new RestaurantSale { Id = 5,  RestaurantName = "Paprika Csárda",      FoodName = "Gulyásleves",      Quantity = 4, UnitPriceFt = 2400, Date = new DateTime(2026, 1, 11), IsPaid = false },
            new RestaurantSale { Id = 6,  RestaurantName = "Paprika Csárda",      FoodName = "Rántott hús",      Quantity = 2, UnitPriceFt = 3900, Date = new DateTime(2026, 1, 12), IsPaid = true  },
            new RestaurantSale { Id = 7,  RestaurantName = "Paprika Csárda",      FoodName = "Túrós csusza",     Quantity = 2, UnitPriceFt = 2900, Date = new DateTime(2026, 1, 13), IsPaid = true  },
            new RestaurantSale { Id = 8,  RestaurantName = "Paprika Csárda",      FoodName = "Limonádé",         Quantity = 5, UnitPriceFt = 900,  Date = new DateTime(2026, 1, 13), IsPaid = false },

            new RestaurantSale { Id = 9,  RestaurantName = "Fekete Macska Café",  FoodName = "Cappuccino",       Quantity = 5, UnitPriceFt = 1100, Date = new DateTime(2026, 1, 12), IsPaid = true  },
            new RestaurantSale { Id = 10, RestaurantName = "Fekete Macska Café",  FoodName = "Sajttorta",        Quantity = 3, UnitPriceFt = 1600, Date = new DateTime(2026, 1, 13), IsPaid = false },
            new RestaurantSale { Id = 11, RestaurantName = "Fekete Macska Café",  FoodName = "Americano",        Quantity = 4, UnitPriceFt = 950,  Date = new DateTime(2026, 1, 14), IsPaid = true  },
            new RestaurantSale { Id = 12, RestaurantName = "Fekete Macska Café",  FoodName = "Croissant",        Quantity = 6, UnitPriceFt = 800,  Date = new DateTime(2026, 1, 14), IsPaid = true  },

            new RestaurantSale { Id = 13, RestaurantName = "Halászlé Műhely",     FoodName = "Halászlé",         Quantity = 6, UnitPriceFt = 4200, Date = new DateTime(2026, 1, 14), IsPaid = true  },
            new RestaurantSale { Id = 14, RestaurantName = "Halászlé Műhely",     FoodName = "Túrós palacsinta", Quantity = 3, UnitPriceFt = 1400, Date = new DateTime(2026, 1, 15), IsPaid = true  },
            new RestaurantSale { Id = 15, RestaurantName = "Halászlé Műhely",     FoodName = "Szódavíz",         Quantity = 8, UnitPriceFt = 350,  Date = new DateTime(2026, 1, 15), IsPaid = false },
            new RestaurantSale { Id = 16, RestaurantName = "Halászlé Műhely",     FoodName = "Harcsapaprikás",   Quantity = 2, UnitPriceFt = 5200, Date = new DateTime(2026, 1, 16), IsPaid = true  },

            new RestaurantSale { Id = 17, RestaurantName = "Rózsa Kert",          FoodName = "Margherita pizza", Quantity = 2, UnitPriceFt = 3300, Date = new DateTime(2026, 1, 10), IsPaid = true  },
            new RestaurantSale { Id = 18, RestaurantName = "Rózsa Kert",          FoodName = "Prosciutto pizza", Quantity = 1, UnitPriceFt = 3900, Date = new DateTime(2026, 1, 11), IsPaid = false },
            new RestaurantSale { Id = 19, RestaurantName = "Rózsa Kert",          FoodName = "Caesar saláta",    Quantity = 3, UnitPriceFt = 2500, Date = new DateTime(2026, 1, 12), IsPaid = true  },
            new RestaurantSale { Id = 20, RestaurantName = "Rózsa Kert",          FoodName = "Ásványvíz",        Quantity = 6, UnitPriceFt = 500,  Date = new DateTime(2026, 1, 12), IsPaid = true  },

            new RestaurantSale { Id = 21, RestaurantName = "Tisza Bistro",        FoodName = "Csirkés wrap",     Quantity = 4, UnitPriceFt = 2600, Date = new DateTime(2026, 1, 15), IsPaid = true  },
            new RestaurantSale { Id = 22, RestaurantName = "Paprika Csárda",      FoodName = "Pörkölt",          Quantity = 3, UnitPriceFt = 4100, Date = new DateTime(2026, 1, 16), IsPaid = true  },
            new RestaurantSale { Id = 23, RestaurantName = "Fekete Macska Café",  FoodName = "Forró csoki",      Quantity = 2, UnitPriceFt = 1200, Date = new DateTime(2026, 1, 16), IsPaid = false },
            new RestaurantSale { Id = 24, RestaurantName = "Rózsa Kert",          FoodName = "Tiramisu",         Quantity = 2, UnitPriceFt = 1800, Date = new DateTime(2026, 1, 16), IsPaid = true  },
            };
        public IReadOnlyList<RestaurantSale> GetAll()
        {
            return _sales;
        }
        public int SaledFoodCount()
        {
            var count = _sales.Sum(x => x.Quantity);
            return count;
        }
        public int AllIncome()
        {
            var income = _sales.Sum(x => x.TotalPriceFt);
            return income;
        }
        public int PaidCount()
        {
            var paidcount = _sales.Where(x => x.IsPaid == true).Count();
            return paidcount;
        }
        public string MaxSaled()
        {
            var max = _sales.Max(x => x.Quantity);
            var maxdata = _sales.Where(x => x.Quantity == max).Select(x => x.RestaurantName);
            return maxdata.First();
        }



    }
}
