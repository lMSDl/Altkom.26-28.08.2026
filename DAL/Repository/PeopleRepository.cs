using Microsoft.EntityFrameworkCore;
using Models;

namespace DAL.Repository
{
    public class PeopleRepository : Services.Interfaces.IPeopleService
    {
        private readonly MyContext _context;

        public PeopleRepository(MyContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(Person entity)
        {
            _context.People.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        public async Task DeleteAsync(int id)
        {
            var person = await _context.People.FindAsync(id);
            if (person is not null)
            {
                _context.Remove(person);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(int id, Person entity)
        {
            entity.Id = id;
            entity.Address = null;
            _context.Update(entity);
            _context.Entry(entity).Reference(x => x.Address).IsModified = false;
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Person>> GetAllAsync()
        {
            return await _context.People.ToArrayAsync();
        }

        public async Task<Person?> GetByIdAsync(int id, bool includeRelated = false)
        {
            if (includeRelated)
            {
                return await _context.People.Include(p => p.Address).FirstOrDefaultAsync(p => p.Id == id);
            }
            else
            {
                return await _context.People.FindAsync(id);
            }
        }

        public async Task<IEnumerable<Person>> GetByStringAsync(string @string)
        {
            var people = await _context.People
                .Where(p => p.Name!.Contains(@string) || p.LastName.Contains(@string))
                .ToArrayAsync();
            return people;
        }
    }
}
