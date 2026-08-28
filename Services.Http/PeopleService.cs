using Models;
using System.Net.Http.Json;

namespace Services.Http
{
    public class PeopleService : Services.Interfaces.IPeopleService
    {
        private readonly HttpClient _httpClient;
        public PeopleService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<int> CreateAsync(Person entity)
        {
            var response = await _httpClient.PostAsJsonAsync("api/people", entity);
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<Person>())!.Id;
        }

        public Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Person>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Person?> GetByIdAsync(int id, bool includeRelated = false)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Person>> GetByStringAsync(string @string)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(int id, Person entity)
        {
            throw new NotImplementedException();
        }
    }
}
