DateTime birthDate = new DateTime(2003, 5, 15);
DateTime currentDate = DateTime.Now;
TimeSpan age = currentDate - birthDate;
Console.WriteLine($"Birthdate: {birthDate}, Current: {currentDate}, Age in years: {(int)(age.Days / 365.25)}");
Console.WriteLine($"Birthdate + 10 days: {birthDate.AddDays(10)}");
