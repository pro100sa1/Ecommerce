using Project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Ecommerce.DataAccessLayer.DataBase
{
    public class Database
    {
        public static List<Shirt> Shirts { get; set; }
        public static List<Category> Category { get; set; }

        static Database()
        {

            var shirt1 = new Shirt { Id = 1, name = "Black", price = 50 };
            var shirt2 = new Shirt { Id = 2, name = "White", price = 60 };
            var shirt3 = new Shirt { Id = 3, name = "Orange", price = 70 };
            

            var Category = new Category { Id = 4, categoryname = "Clothes", categoryprice = 50 };


        }
        
       
    }
}
