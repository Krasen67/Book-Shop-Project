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
        bool CheckNameExistance(string name);
        string GetPasswordByUsername(string name);
        bool CheckEmailExistance(string email);
    }
}
