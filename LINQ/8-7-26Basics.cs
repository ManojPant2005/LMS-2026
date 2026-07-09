//LINQ - LINQ is a set of language extensions in C# that allows us to manage and manipulate 
// and analyze data from various sources such as collections, databases, XML, and more.

using System;
using System.Collections.Generic;
using Sytem.Linq;
using static System.Console;

var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

var evenNumbers = from num in numbers where num % 2 == 0 select num;

foreach (var even in evenNumbers)
{
    WriteLine(even);
}
