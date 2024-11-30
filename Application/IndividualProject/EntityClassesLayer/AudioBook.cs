using EntityClassesLayer.Exceptions;
using System.Security.AccessControl;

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
        public AudioBook(string narrator, TimeSpan duration, int? id, string title, string author, string description,
        string availabilty, decimal price, string genre, int quantity, string imageFilePath) : base(id, title, author, description,
        availabilty, price, genre, quantity,imageFilePath)
        {
            this.narrator = narrator;
            this.duration = duration;
        }
        private void CheckNarrator(string narrator)
        {
            if (string.IsNullOrEmpty(narrator))
            {
                throw new InvalidPropertiesException("Narrator cant be empty");
            }
        }
        private void CheckDuration(TimeSpan duration)
        {
            if (duration <= TimeSpan.Zero)
            {
                throw new InvalidPropertiesException("Duration must be a positive value.");
            }
        }
        public override void CheckProperties(string title, string author, string description, string availbility, decimal price, string genre, int quantity)
        {
            base.CheckProperties(title, author, description, availbility, price, genre, quantity);
            CheckNarrator(narrator);
            CheckDuration(duration);
        }

        public string ShowTimeSpanAsHoursAndMinutes(TimeSpan duration)
        {
           return TimeSpanExtensions.ShowAsHoursAndMinutes(duration);
        }
        public string GetNarrator()
        {
            return narrator;
        }
        public TimeSpan GetDuration()
        {
            return duration;
        }
        public int GetDurationAsInt()
        {
            return (int)duration.TotalHours;
        }
    }
}
