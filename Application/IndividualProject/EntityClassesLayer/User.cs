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
        private IFilterByGenreStrategy filterByGenreStrategy;

        //public User(string username, string password, string email)
        //{
        //    this.username = username;
        //    this.password = password;
        //    this.email = email;
        //}

        //public User(int id, string username,string email, string password)
        //{
        //    this.id = id;
        //    this.username = username;
        //    this.email = email;
        //    this.password = password;
        //}
        public User(int? id, string? username, string? email, string? password,string? address, IFilterByGenreStrategy? filterByGenreStrategy)
        {
            this.id = id.Value;
            this.username = username;
            this.email = email;
            this.password = password;
            this.address = address;
            this.filterByGenreStrategy = filterByGenreStrategy;
        }
        //public User(int? id, string? username, string? email, string? password, string? address)
        //{
        //    this.id = id.Value;
        //    this.username = username;
        //    this.email = email;
        //    this.password = password;
        //    this.address = address;
        //}
        //public User(int id,string address)
        //{
        //    this.id = id;
        //    this.address = address;
        //}

        //public User(int id, string username, string password, string email, string address, IFilterByGenreStrategy filterByGenreStrategy)
        //{
        //    this.id = id;
        //    this.username = username;
        //    this.email = email;
        //    this.password = password;
        //    this.address = address;
        //    this.filterByGenreStrategy = filterByGenreStrategy;
        //}
        public void SetStrategy(IFilterByGenreStrategy strategy)
        {
            this.filterByGenreStrategy=strategy;
        }
        public IFilterByGenreStrategy GetStartegy()
        {
            return filterByGenreStrategy;
        }

        public int getId() { return id; }   
        public string GetUsername() { return username; }
        public string GetPassword() { return password; }
        public string GetEmail() { return email; }
        public string GetAddress() { return address; }
    }
}
