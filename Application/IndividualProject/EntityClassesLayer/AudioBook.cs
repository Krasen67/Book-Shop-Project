using EntityClassesLayer.Exceptions;
using System.Security.AccessControl;

namespace EntityClassesLayer
{
    public class AudioBook : Product 
    {
        private string narrator;
        private TimeSpan duration;
        public AudioBook(string narrator, TimeSpan duration, int? id, string title, string author, string description,
        string availabilty, decimal price, string genre, int quantity,string status) : base(id, title, author, description,
        availabilty, price, genre, quantity,status)
        {
            this.narrator = narrator;
            this.duration = duration;
        }
        public AudioBook(string narrator, TimeSpan duration, int? id, string title, string author, string description,
        string availabilty, decimal price, string genre, int quantity, string imageFilePath,string status) : base(id, title, author, description,
        availabilty, price, genre, quantity,imageFilePath,status)
        {
            this.narrator = narrator;
            this.duration = duration;
        }
        public override void CheckProperties(string title, string author, string description, string availbility, decimal price, string genre, int quantity)
        {
            base.CheckProperties(title, author, description, availbility, price, genre, quantity);
            if (string.IsNullOrEmpty(narrator))
            {
                throw new InvalidPropertiesException("Narrator cant be empty");
            }
            if (duration <= TimeSpan.Zero)
            {
                throw new InvalidPropertiesException("Duration must be a positive value.");
            }
            else if (string.IsNullOrEmpty(ShowTimeSpanAsHoursAndMinutes(duration)))
            {
                throw new InvalidPropertiesException("Duration must be a positive value.");
            }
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
    }
}
