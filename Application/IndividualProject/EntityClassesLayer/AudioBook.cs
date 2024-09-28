using EntityClassesLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClassesLayer
{
    public class AudioBook : Product 
    {
       private string narrator;
       private TimeSpan duration;

        public AudioBook(string narrator, TimeSpan duration,int? id,string title,string author,string description,
        string availabilty,decimal price,string genre,int quantity) : base(id,title,author,description,
        availabilty,price,genre,quantity)
        {
            this.narrator = narrator;
            this.duration = duration;
        }

        public string GetNarrator()
        {
            return narrator;
        }
        public TimeSpan GetDuration()
        {
            return duration;
        }
    }
}
