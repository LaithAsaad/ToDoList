using Domain_Entities_Layer.Models;
using Microsoft.EntityFrameworkCore;
using Repository_Layer.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Repository_Layer.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(ToDoListContext context) : base(context){}
    }
}
