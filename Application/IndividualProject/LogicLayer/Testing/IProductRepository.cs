using DataAccessLayer;
using DataAccessLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Testing
{
    public interface IProductRepository : IAudioBookDBManager,IBookDBManager,IProductDBManager
    {
    }
}
