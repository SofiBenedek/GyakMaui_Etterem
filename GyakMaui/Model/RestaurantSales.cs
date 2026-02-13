using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GyakMaui.Model
{
    public class RestaurantSale
    {
        public int Id { get; set; }

        /// <summary>
        /// Étterem neve
        /// </summary>
        public string RestaurantName { get; set; } = string.Empty;

        /// <summary>
        /// Eladott étel neve
        /// </summary>
        public string FoodName { get; set; } = string.Empty;

        /// <summary>
        /// Eladott mennyiség (darab)
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Egységár forintban
        /// </summary>
        public int UnitPriceFt { get; set; }

        /// <summary>
        /// Eladás dátuma
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Ki lett-e fizetve
        /// </summary>
        public bool IsPaid { get; set; }

        /// <summary>
        /// Számított összeg (nem tároljuk adatbázisban)
        /// </summary>
        public int TotalPriceFt => Quantity * UnitPriceFt;
    }
}
