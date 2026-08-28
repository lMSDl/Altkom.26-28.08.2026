
using DAL.DatabaseFirst;
using DAL.DatabaseFirst.Models;

var context = new ScaffoldContext();

var array = context.People.ToArray();
var cars = context.Cars.ToArray();

Console.WriteLine();