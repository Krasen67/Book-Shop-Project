using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public interface IAudioBookDBManager
    {
        public void InsertAudioBook(int audioBookID, AudioBook audioBook);
        public void EditAudioBook(AudioBook audioBook);

    }
}
