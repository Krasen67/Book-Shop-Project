using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Interfaces
{
    public interface ICredentialServiceDBManager
    {
        public bool CheckNameExistance(string name);
        public string GetPasswordByUsername(string name);
        public bool CheckEmailExistance(string email);
    }
}
