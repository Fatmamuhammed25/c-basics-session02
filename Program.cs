using System;

#region Q01
object obj = new Book { Title = "Clean Code", Pages = 464 };
Console.WriteLine(obj);
#endregion

#region Q02
Book book = new Book { Title = "Clean Code", Pages = 464 };
Console.WriteLine(book.ToString());
Console.WriteLine(book.Equals(book));
Console.WriteLine(book.GetHashCode());
Console.WriteLine(book.GetType());
#endregion

#region Q03
int pages3 = 464;
Console.WriteLine(pages3);
#endregion

#region Q04
try
{
    int zero = 0;
    int result = 10 / zero;
}
catch (DivideByZeroException)
{
    Console.WriteLine("Cannot divide by zero");
}
finally
{
    Console.WriteLine("Done");
}
#endregion

#region Q05
int pages5 = 300;
double pagesDouble = pages5;
Console.WriteLine(pagesDouble);
#endregion

#region Q06
double price = 49.99;
int priceInt = (int)price;
Console.WriteLine(priceInt);
#endregion

#region Q07
string pagesText = "464";
int pages7 = Convert.ToInt32(pagesText);
Console.WriteLine(pages7);
#endregion

#region Q08
string yearText = "2023";
int year = int.Parse(yearText);
Console.WriteLine(year);

string badText = "abc";
if (int.TryParse(badText, out int number))
{
    Console.WriteLine(number);
}
else
{
    Console.WriteLine("Invalid number");
}
#endregion

#region Q09
int pages9 = 464;
string pagesString = pages9.ToString();
Console.WriteLine(pagesString.GetType());
#endregion

#region Q10
int copies = 100;
object boxed = copies;
int unboxed = (int)boxed;
Console.WriteLine(boxed);
Console.WriteLine(unboxed);
#endregion

class Book
{
    public string Title { get; set; }
    public int Pages { get; set; }
}