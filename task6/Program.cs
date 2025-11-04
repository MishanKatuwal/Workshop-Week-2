List<string> fruits = new List<string> { "Apple", "Banana", "Mango" };
fruits.Add("Orange");
fruits.Remove("Banana");
foreach (string fruit in fruits) Console.WriteLine(fruit);
Dictionary<int, string> fruitDict = new Dictionary<int, string> { {1, "Apple"}, {2, "Mango"}, {3, "Orange"} };
fruitDict.Add(4, "Grapes");
foreach (var item in fruitDict) Console.WriteLine($"{item.Key}: {item.Value}");
