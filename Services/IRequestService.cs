
using UserRequestsSystem.Models;
namespace UserRequestsSystem.Services;
public interface IRequestService
{
    List<UserRequest> GetAll();
    UserRequest? GetById(Guid id);
    void Create(UserRequest request);
    void Update(UserRequest request);
    void Delete(Guid id);
}
