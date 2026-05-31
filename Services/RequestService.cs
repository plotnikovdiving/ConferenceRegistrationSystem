
using UserRequestsSystem.Models;
using UserRequestsSystem.Repositories;
namespace UserRequestsSystem.Services;
public class RequestService : IRequestService
{
    private readonly IRequestRepository _repo;
    public RequestService(IRequestRepository repo){_repo=repo;}
    public List<UserRequest> GetAll()=>_repo.GetAll();
    public UserRequest? GetById(Guid id)=>_repo.GetById(id);
    public void Create(UserRequest request)=>_repo.Add(request);
    public void Update(UserRequest request)=>_repo.Update(request);
    public void Delete(Guid id)=>_repo.Delete(id);
}
