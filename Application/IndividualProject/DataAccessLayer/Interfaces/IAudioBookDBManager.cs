using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interfaces
{
    public interface IAudioBookDBManager
    {
        public void InsertAudioBook(int audioBookID, AudioBook audioBook);
        public void EditAudioBook(AudioBook audioBook);
        public void DeleteAudioBook(int audioBookID);
        public List<AudioBook> GetAllAudioBooks();

    }
}
