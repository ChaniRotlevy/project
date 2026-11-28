using DAL;
using Entities;

namespace BLL
{
    public class UserBll
    {
        private readonly UserDal _dal = new UserDal();

        public bool CreateUser(User user) => _dal.CreateUser(user);
        public List<User> GetAllUsers() => _dal.GetAllUsers();
        public bool UpdateUser(User user) => _dal.UpdateUser(user);
        public bool DeleteUser(int id) => _dal.DeleteUser(id);
    }
}