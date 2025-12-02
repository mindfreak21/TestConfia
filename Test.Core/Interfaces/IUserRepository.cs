using System;
using System.Collections.Generic;
using System.Text;
using Test.Core.Models;

namespace Test.Core.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(string userId);
        void CreateUser(User user);
        void UpdateUser(User user);
        void DeleteUser(User user);
        Task<User?> GetUserByEmailAsync(string email);

    }
}
