using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Relations;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Configuration
{
    internal class CarConfiguration : Microsoft.EntityFrameworkCore.IEntityTypeConfiguration<Models.Relations.Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            //budujemy relację 1:1 między Car a Registration, gdzie Car jest głównym bytem, a Registration jest zależnym bytem.
            //Używamy metody HasOne() do określenia relacji z Registration, a następnie WithOne() do określenia odwrotnej relacji z Car.
            //W końcu używamy HasForeignKey() do określenia klucza obcego w tabeli Registration, który wskazuje na Car.
            //builder.HasOne(x => x.Registration).WithOne(x => x.Car).HasForeignKey<Registration>(x => x.Id); //klucz primary Registration jest jednocześnie kluczem obcym do Car, więc używamy x => x.Id jako klucza obcego
            builder.HasOne(x => x.Registration).WithOne(x => x.Car).HasForeignKey<Registration>("CarId") //osobna kolumna CarId w tabeli Registration jako klucz obcy do Car
            //.OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Cascade); //kaskadowe usuwanie Registration przy usuwaniu Car
            .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict); //zabronione usuwanie Car przy istnieniu powiązanego Registration
                                                                              //.OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.SetNull); //ustawienie wartości null w kolumnie CarId w tabeli Registration przy usuwaniu Car. W naszym przykładzie nie możliwe do zastosowania, ponieważ rejestracja nie może istnieć bez samochodu, więc kolumna CarId w tabeli Registration nie może być null.

            //budujemy relację 1:N między Car a Owner, gdzie Owner jest głównym bytem, a Car jest zależnym bytem.
            builder.HasOne(x => x.Owner).WithMany(x => x.Cars);

            //budujemy relację N:N między Car a Driver, gdzie Car i Driver są głównymi bytami.
            builder.HasMany(x => x.Drivers).WithMany(x => x.Cars)
                //wymuszenie nazwy tabeli łączącej Car i Driver w bazie danych, ponieważ domyślnie EF Core tworzy nazwę tabeli łączącej na podstawie nazw bytów, ale w naszym przypadku chcemy mieć kontrolę nad nazwą tabeli łączącej.
                .UsingEntity("CarDriverRelation");
        }
    }
}
