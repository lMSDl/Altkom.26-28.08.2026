using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    [Index(nameof(Name))]
    [Index(nameof(Name), nameof(LastName), IsUnique = true)]
    public class Person /*: Entity*/
    {
        [Column(Order = 1)]
        public int Id { get; set; }
        [Column("FirstName", Order = 3)]
        //[Required] - nie jest potrzebne bo korzystamy z flagi nullable i wg konwencji to pole będzie wymagane
        public string? Name { get; set; }
        public string LastName { get; set; }
        [Column(TypeName = "decimal(11,0)")]
        [Range(10000000000, 99999999999, ErrorMessage = "PESEL must be an 11-digit number.")]
        public ulong? PESEL { get; set; }

        //NotMapped - 1) zabrania utworzenia tabeli dla encji jesli nie ma takiej encji jako DbSet
        //            2) nie mapujemy (nie wiążemy Address z Person) tej klasy do bazy danych mimo, że jest dodany DbSet w kontekście
        //[NotMapped]
        public Address? Address { get; set; }
    }
}
