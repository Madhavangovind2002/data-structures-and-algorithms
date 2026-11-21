
using JWTAuthnetication;
using JWTAuthnetication.Model;

namespace JWTAuthentication.Dal
{
    public class UserDal
    {
        private readonly AppDbContext
            _appDbContext;
        public UserDal(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public User GetByUserName(string userName)
        {
            var result =_appDbContext.Users.FirstOrDefault(u => u.Name == userName);
            return result;
        }

        public void AddUser(User user)
        {
            _appDbContext.Users.Add(user);
            _appDbContext.SaveChanges();
        }

        public bool DeleteUser(string Email)
        {
            var user = _appDbContext.Users.FirstOrDefault(u => u.Email == Email);
            if(user != null)
            {
                _appDbContext.Users.Remove(user);
                _appDbContext.SaveChanges();
                return true;
            }
            return false;
        }

        public bool CheckPassword(string Password, string email)
        {
            var user = _appDbContext.Users.FirstOrDefault(u => u.Email == email);
            if (user != null)
            {
                if(user.Password == Password)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
