using BusinessObjects.Models;
using DataAccessObjects;

namespace Services
{
    public interface IAccountService
    {
        AccountMember GetAccountById(string accountId);
    }
}
