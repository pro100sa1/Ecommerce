using Ecommerce.DataAccessLayer.Models;
using System.Text.RegularExpressions;

namespace Project.Models
{
    public class  Category : Entity
    {
        public Category()
        {

        }

        public Category (string CategoryName)
        {
            categoryname = CategoryName;
         
        }
        public string categoryname { get; set; }
        public int categoryprice { get; set; }

       public List<Shirt> shirts = new List<Shirt>();
    }

  

  
    
}
