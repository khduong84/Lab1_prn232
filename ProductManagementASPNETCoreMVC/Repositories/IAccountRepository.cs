using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessObjects;
namespace Repositories
{
    public interface IAccountRepository
    {
        AccountMember GetAccountById(string accountId);
    }
}
