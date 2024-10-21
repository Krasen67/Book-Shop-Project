using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interfaces
{
    public interface ICartDBManager
    {
        public void InsertToCart(int userId, int productId);
        public List<int> GetProductsByUserId(int userId);
        public void RemoveProductFromCart(int userId, int productId);
    }
}
