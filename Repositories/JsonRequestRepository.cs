
using System.Text.Json;
using UserRequestsSystem.Models;
namespace UserRequestsSystem.Repositories;
public class JsonRequestRepository : IRequestRepository
{
    private readonly string _file = "Data/requests.json";
    public List<UserRequest> GetAll()
    {
        if (!File.Exists(_file)) return new();
        return JsonSerializer.Deserialize<List<UserRequest>>(File.ReadAllText(_file)) ?? new();
    }
    public UserRequest? GetById(Guid id)=>GetAll().FirstOrDefault(x=>x.Id==id);
    public void Add(UserRequest request){var d=GetAll(); d.Add(request); Save(d);}
    public void Update(UserRequest request){var d=GetAll(); var old=d.FirstOrDefault(x=>x.Id==request.Id); if(old!=null){d.Remove(old); d.Add(request); Save(d);}}
    public void Delete(Guid id){var d=GetAll(); var old=d.FirstOrDefault(x=>x.Id==id); if(old!=null){d.Remove(old); Save(d);}}
    private void Save(List<UserRequest> data)=>File.WriteAllText(_file, JsonSerializer.Serialize(data,new JsonSerializerOptions{WriteIndented=true}));
}
