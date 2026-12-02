// 1) Interface - як намуди класс мебошад ки бо он шартнома мебанданд яне дар он танхо методхо
//  навишта мешавад халос ва дар класси дочерни он методхоро хатман бояд истифода барем.

//  Фаркияти Interface аз  Abstract class
// дар abstract  мо поля сохта метавонем ва методи бе ягон шарт сохта метавонем дар interface бошад
//  поля сохтан намешавад ва дар он ба метод ягон шарт карда метавонем.
  

//   2)Static class танхо барои мисолхои арифметики истифода бурда мешавад


// 3) Generics - демонически массиве ки  ба 2 гурух таксим мешаванд 
// 1. гурухи якум кухнатарин буда любой типи елементро кабул мекунад, масаслан : ArrayList ;
// 2. гурухи дуюм бошад дар аввал мо типи елементро медихем ва он факат як намудро кабул мекунад, масалан : List; 

// 4) Enum - ин як намуди класс мебошад ки дар он факат елементхоро менависем ки дар вактти код навистан
//  номи елементро хато нанависем .

Library library = new Library();

Book book1 = new Book
{
    Id = 1,
    Title = "китоби 1",
    Author = "нависандаи 1"
};

Book book2 = new Book
{
    Id = 2,
    Title = "китоби 2",
    Author = "нависандаи 2"
};

Book book3 = new Book
{
    Id = 3,
    Title = "китоби 3",
    Author = "нависандаи 3"
};

library.AddBook(book1);
library.AddBook(book2);
library.AddBook(book3);

library.DisplayBooks();
library.DeleteBook(book2);
var  name = library.SearchByAuthor("нависандаи 2");
System.Console.WriteLine(name);
var namebook = library.SearchByTitle("китоби 3");
System.Console.WriteLine(namebook);
library.DisplayBooks();
