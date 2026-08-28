using Models;

namespace Services.Interfaces
{
    public interface IPeopleService
    {
        //CRUD
        Task<int> CreateAsync(Person entity);
        Task<Person?> GetByIdAsync(int id);
        Task<IEnumerable<Person>> GetAllAsync();
        Task UpdateAsync(int id, Person entity);
        Task DeleteAsync(int id);


        Task<IEnumerable<Person>> GetByStringAsync(string @string);
    }
}
