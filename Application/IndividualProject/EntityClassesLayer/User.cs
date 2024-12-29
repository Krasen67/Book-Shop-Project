using EntityClassesLayer.Enums;
using EntityClassesLayer.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityClassesLayer
{
    public class User
    {
        private int id;
        private string username;
        private string password;
        private string email;
        private string address;
        private Status status;

        public User(int? id, string? username, string? email, string? password,string? address,string status)
        {
            this.id = id.Value;
            this.username = username;
            this.email = email;
            this.password = password;
            this.address = address;
            this.status=DetermineStatus(status);
        }
        public User(string? username, string? email, string? password, string? address,string status)
        {
            this.username = username;
            this.email = email;
            this.password = password;
            this.address = address;
            this.status=DetermineStatus(status);
        }
        private Status DetermineStatus(string status)
        {
            string normalizedStatus = status.Trim().Replace("_", " ");

            switch (normalizedStatus)
            {
                case "Active":
                    return Status.Active;

                case "Inactive":
                    return Status.Inactive;
                default:
                    throw new InvalidPropertiesException("Invalid status provided.");
            }
        }
        public void MakeActive()
        {
            status = Status.Active;
        }
        public void MakeInactive()
        {
            status = Status.Inactive;
        }
        public int getId() { return id; }   
        public string GetUsername() { return username; }
        public string GetPassword() { return password; }
        public string GetEmail() { return email; }
        public string GetAddress() { return address; }
        public string GetStatus() { return status.ToString(); }
    }
}
