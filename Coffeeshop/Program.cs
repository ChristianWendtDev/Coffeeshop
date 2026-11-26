// See https://aka.ms/new-console-template for more information

using Coffeeshop;

Console.WriteLine("Hello, welcome to Coffee - World!");

Coffe coffetype = new Coffe();

Coffe Gevalia = new Coffe(10, "Arabica", "Africa", "Dark", false, 150, 195);
Coffe Trevalia = new Coffe(20, "Excelsa", "Liberia", "Medium", true, 150, 300);
Coffe Merild = new Coffe(30, "Kona", "Hawaii", "Light", true, 150, 310);

Console.WriteLine(Gevalia);
Console.WriteLine(Trevalia);
Console.WriteLine(Merild);

