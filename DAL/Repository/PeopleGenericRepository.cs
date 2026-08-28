using Microsoft.EntityFrameworkCore;
using Models;
using Services.Interfaces;

namespace DAL.Repository
{
    public class PeopleGenericRepository : CrudRepository<Person, int>, IPeopleService
    {
        public PeopleGenericRepository(MyContext context) : base(context, p => p.Id, (p, id) => p.Id = id)
        {
        }

        public override Task UpdateAsync(int id, Person entity)
        {
            entity.Id = id;
            entity.Address = null;
            _context.Update(entity);
            _context.Entry(entity).Reference(x => x.Address).IsModified = false;
            return _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Person>> GetByStringAsync(string @string)
        {
            var people = await _context.Set<Person>()
                .Where(p => p.Name!.Contains(@string) || p.LastName.Contains(@string))
                .ToArrayAsync();
            return people;
        }

        protected override IQueryable<Person> Include()
        {
            return base.Include().Include(p => p.Address);
        }
    }
}
