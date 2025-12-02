using System;
using System.Collections.Generic;
using System.Text;
using Test.Core.Interfaces;
using Test.Core.Models;

namespace Test.Core.Services
{
    public class UserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<User> CreateUser(User user)
        {
            _unitOfWork.Users.CreateUser(user);

            await _unitOfWork.CompleteAsync();

            return user;
        }

        public async Task<User?> Authenticate(string email, string password)
        {
           
            var user = await _unitOfWork.Users.GetUserByEmailAsync(email);

           
            if (user == null)
            {
                return null;
            }

            bool isPasswordValid = password == user.password;

            if (!isPasswordValid)
            {
             
                return null;
            }

            return user;
        }
    }

}


