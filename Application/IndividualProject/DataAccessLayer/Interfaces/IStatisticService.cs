using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interfaces
{
    public interface IStatisticService
    {
        Dictionary<Product, int> GetTop5PopularBooksAndSoldCount();
        Dictionary<Product, int> GetTop5PopularAudioBooksAndSoldCount();
        int GetTotalOrderedBooks();
        int GetTotalOrderedAudiobooks();
    }
}
