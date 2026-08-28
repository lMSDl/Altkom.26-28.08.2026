using Models;

namespace Services.Interfaces
{
    public interface IPeopleService : ICrudService<Person, int>
    {
        Task<IEnumerable<Person>> GetByStringAsync(string @string);
    }
}
