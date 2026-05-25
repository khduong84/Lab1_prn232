using BusinessObjects.Models;
using DataAccessObjects;

namespace Repositories
{
    public class CategoryRepository : ICatergoryRepository
    {
        public List<Category> GetCategories() => CategoryDAO.GetCategories();
    }
}