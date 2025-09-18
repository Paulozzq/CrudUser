using Application.Services;
using Domain.Interfaces;
using Infrastructure.Repositories;

namespace CompositionRoot
{
    public static class ServiceFactory
    {
        public static UserService CreateUserService()
        {
            IUserRepository userRepository = new UserRepository();
            return new UserService(userRepository);
        }
    }
}
