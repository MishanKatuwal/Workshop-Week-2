byte b = 10; short s = 20; int i = 30; long l = 40L;
float f = 3.5f; double d = 9.8; decimal dec = 7.5m;
char c = 'A'; bool flag = true;
string strInt = 42.ToString();
double strToDouble = Convert.ToDouble("3.14");
Console.WriteLine($"byte:{b}, short:{s}, int:{i}, long:{l}, float:{f}, double:{d}, decimal:{dec}, char:{c}, bool:{flag}, strInt:{strInt}, strToDouble:{strToDouble}");
