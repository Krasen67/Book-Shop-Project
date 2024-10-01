using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class AudioBookManager
    {
        IAudioBookDBManager _dbManager;

        public AudioBookManager(IAudioBookDBManager dbManager)
        {
            _dbManager = dbManager;
        }

        public void InsertAudioBook(int audioBookID, AudioBook audioBook)
        {
            _dbManager.InsertAudioBook(audioBookID, audioBook);
        }
        public void EditAudioBook(AudioBook audioBook)
        {
            _dbManager.EditAudioBook(audioBook);
        }
        public void DeleteAudioBook(int audioBookID)
        {
            _dbManager.DeleteAudioBook(audioBookID);
        }
        public List<AudioBook> GetAllAudioBooksFilter(string type)
        {
            if (type == "Audio book")
            {
                return _dbManager.GetAllAudioBooks();
            }
            return null;
        }

    }
}
