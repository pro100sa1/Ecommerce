using Ecommerce.DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Project.Models
{
  
    public class Shirt : Entity
    {
        
        

        public string name { get; set;  }

        public int price { get; set; }

  

       public  Category category { get; set; }  

    }

  

  
    
}
