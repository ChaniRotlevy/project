using AutoMapper;
using DAL;
using DTO;
using Entities;

namespace BLL
{
    public class UserBll
    {
        private readonly UserDal _dal = new UserDal();
        private readonly IMapper _mapper;

        public UserBll()
        {
            MapperConfiguration config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            _mapper = config.CreateMapper();
        }

        public UserDto? CreateUser(UserDto userDto)
        {
            User user = _mapper.Map<User>(userDto);
            if (!_dal.CreateUser(user)) return null;
            return _mapper.Map<UserDto>(user);
        }

        public List<UserDto> GetAllUsers()
        {
            List<User> users = _dal.GetAllUsers();
            return _mapper.Map<List<UserDto>>(users);
        }

        public UserDto? GetUserById(int id)
        {
            User? user = _dal.GetUserById(id);
            return user == null ? null : _mapper.Map<UserDto>(user);
        }

        public bool UpdateUser(int id, UserDto userDto)
        {
            User user = _mapper.Map<User>(userDto);
            user.Id = id;
            return _dal.UpdateUser(user);
        }

        public bool DeleteUser(int id) => _dal.DeleteUser(id);
    }
}