using System.Collections.Generic;
using StudentTimeManagement.Domain.Entities;

namespace StudentTimeManagement.Application.Interfaces
{
    public interface IUserRepository
    {
        IList<StudentAccount> GetAll();
        void Add(StudentAccount account);
        void Update(StudentAccount account);
    }
}