using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Managers
{
    public class StatisticService
    {
        IStatisticService statisticService;
        public StatisticService(IStatisticService statisticService) 
        {
            this.statisticService = statisticService;
        }

        public Dictionary<string, int> GetTop5PopularBooksAndSoldCount()
        {
            var topBooks = statisticService.GetTop5PopularBooksAndSoldCount();
            Dictionary<string, int> chartData = new Dictionary<string, int>();

            foreach (var book in topBooks)
            {
                chartData[book.Key.GetTitle()] = book.Value;
            }

            return chartData;
        }
        public Dictionary<string, int> GetTop5PopularAudioBooksAndSoldCount()
        {
            var topAudiobooks = statisticService.GetTop5PopularAudioBooksAndSoldCount();
            Dictionary<string, int> chartData = new Dictionary<string, int>();

            foreach (var audiobook in topAudiobooks)
            {
                chartData[audiobook.Key.GetTitle()] = audiobook.Value;
            }

            return chartData;
        }
        public int GetTotalOrderedBooks()
        {
            return statisticService.GetTotalOrderedBooks();
        }
        public int GetTotalOrderedAudiobooks()
        {
            return statisticService.GetTotalOrderedAudiobooks();
        }
    }
}
