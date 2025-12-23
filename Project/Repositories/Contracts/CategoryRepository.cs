using Ecommerce.DataAccessLayer.DataBase;
using Project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Ecommerce.DataAccessLayer.Repositories.Contracts
{
    public class CategoryRepository : ICategoryRepository
    {
        public void Add(Category entity)
        {
           Add(entity); 
        }

        public void Delete(int id)
        {
            var group = GetByID(id);

            if (group is not null)
            {
                Database.Category.Remove(group);
                return; 
            }
            throw new Exception("Category not found ");

        }

        public List<Category> GetAll()
        {
            return Database.Category;
        }

        public Category? GetByID(int id)
        {
            var group = Database.Category.SingleOrDefault(g => g.Id == id);
            return group;
        }

        public List<Category> GetCategories()
        {
            var categories = Database.Category;
            foreach ( var category in categories)
            {
                if (category.categoryname.id == category.Id)
                {
                    category.categoryprice.Add
                }
            }
        }
        public void Update(int id, Category entity)
        {
            var existingGroup = GetByID(id);
            if (existingGroup is not null)
            {
                existingGroup.categoryname = entity.categoryname;
                return; 
            }
            throw new Exception("Group not found");
        }
    }



}
