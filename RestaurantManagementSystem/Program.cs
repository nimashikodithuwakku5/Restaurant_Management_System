using System.Runtime;
using System.Text.RegularExpressions;

namespace RestaurantManagementSystem
{
    public class Program
    {
        static List<MenuItem> menuitem = new List<MenuItem>();
        static void Main(string[] args)
        {
            MenuItem item1 = new MenuItem();
            MenuItem item2 = new MenuItem();
            MenuItem item3 = new MenuItem();
            MenuItem item4 = new MenuItem();
            MenuItem item5 = new MenuItem();

            item1.Id = 1;
            item1.Name = "Bibimbap Rice Bowls";
            item1.Category = "Korean";
            item1.Price = 500.00;


            item2.Id = 2;
            item2.Name = "Napolitano pizza";
            item2.Category = "Italian";
            item2.Price = 1300.00;


            item3.Id = 3;
            item3.Name = "Korean Fried Chicken";
            item3.Category = "Korean";
            item3.Price = 1500.00;

            item4.Id = 4;
            item4.Name = "Biryani";
            item4.Category = "Indian";
            item4.Price = 1400.00;

            item5.Id = 5;
            item5.Name = "Steak and Baked potato";
            item5.Category = "American";
            item5.Price = 1350.00;

            menuitem.Add(item1);
            menuitem.Add(item2);
            menuitem.Add(item3);
            menuitem.Add(item4);
            menuitem.Add(item5);

            while (true)
            {
                try
                {
                    Console.WriteLine("Select Option: ");
                    Console.WriteLine("1 - Add new item: ");
                    Console.WriteLine("2 - Delete item:  ");
                    Console.WriteLine("3 - Search item: ");
                    Console.WriteLine("4 - Display items in menu: ");

                    Console.Write("Enter your option: ");
                    int option = Convert.ToInt32(Console.ReadLine());

                    switch (option)
                    {
                        case 1:
                            AddItem();
                            break;
                        case 2:
                            DeleteItem();
                            break;
                        case 3:
                            SearchItem();
                            break;
                        case 4:
                            DisplayItem();
                            break;
                        case 5:
                            Environment.Exit(0);
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input.Please enter a valid number");
                }
            }
            static void AddItem()
            {
                int id = GetId();
                string name = GetName("Enter name of the item: ");
                string category = GetCategory("Enter category of the item: ");
                double price = GetPrice();

                MenuItem newItem = new MenuItem
                {
                    Id = id,
                    Name = name,
                    Category = category,
                    Price = price
                };

                menuitem.Add(newItem);
                Console.WriteLine("Item is added successfully!");

            }
            static void DeleteItem()
            {
                Console.Write("Enter id of the item: ");
                int id = Convert.ToInt32(Console.ReadLine());

                for (int i = 0; i < menuitem.Count; i++)
                {
                    int Id = menuitem[i].Id;
                    if (id == Id)
                    {
                        menuitem.Remove(menuitem[i]);
                        Console.WriteLine("Item removed successfully!");
                        break;
                    }
                }
            }
            static void SearchItem()
            {
                Console.Write("Enter item id want to search: ");
                int id = Convert.ToInt32(Console.ReadLine());

                for (int i = 0; i < menuitem.Count; i++)
                {
                    int Id = menuitem[i].Id;
                    if (id == Id)
                    {
                        MenuItem searchItem = menuitem[i];
                        Console.WriteLine("Id of the item is: " + searchItem.Id);
                        Console.WriteLine("Name of the item is: " + searchItem.Name);
                        Console.WriteLine("Category of the item is: " + searchItem.Category);
                        Console.WriteLine("Price of the item is: " + searchItem.Price);
                    }
                }
            }
            static void DisplayItem()
            {
                Console.WriteLine($"{"Id",5} | {"Name",25} | {"Category",25} | {"Price",25}");
                for (int i = 0; i < menuitem.Count; i++)
                {
                    Console.WriteLine($"{menuitem[i].Id,5} | {menuitem[i].Name,25} | {menuitem[i].Category,25} | {menuitem[i].Price,25}");
                }

            }
            static int GetId()
            {

                int id;

                while (true)
                {
                    try
                    {
                        Console.Write("Enter id of the item: ");
                        id = Convert.ToInt32(Console.ReadLine());

                        bool isExist = false;

                        foreach (MenuItem item in menuitem)
                        {
                            if (item.Id == id)
                            {
                                Console.WriteLine("Item already exists. Try again");
                                isExist = true;
                                break;
                            }
                        }
                            if (!isExist)
                            {
                                return id;
                            }        
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Invalid Input! Try again");

                    }
                }
            }
            static string GetName(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string name = Console.ReadLine();

                    if (Regex.IsMatch(name, "^[A-Za-z]+(?: [A-Za-z]+)*$"))
                    {
                        return name;
                    }
                    else
                    {
                        Console.WriteLine("Invalid Input! Try again");
                    }
                }
            }
            static string GetCategory(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string category = Console.ReadLine();

                    if (Regex.IsMatch(category, "^[a-zA-Z]+$"))
                    {
                        return category;
                    }
                    else
                    {
                        Console.WriteLine("Invalid Input! Try again");
                    }
                }
            }
            static double GetPrice()
            {
                double price;
                while (true)
                {
                    try
                    {
                        Console.Write("Enter price of the item: ");
                        price = Convert.ToDouble(Console.ReadLine());
                        return price;
                    }
                    catch (FormatException e)
                    {
                        Console.WriteLine("Invalid Input! Try again");
                    }
                }

            }
        }
    }
}
