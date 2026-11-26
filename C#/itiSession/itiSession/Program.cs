//Console.WriteLine("Seliiiiiiim");

/*string FullName = "Ziad Selim";
char degree = 'A';
byte penalities = 5;
short dayesWorked = 2958;
decimal salary = 12500.17m;
bool isEgyptian = true;
DateTime birthDate = new DateTime(1999, 12, 28);
DateTime hiringDate = new DateTime(2002, 11, 29, 11, 39, 57);

Console.WriteLine("FullName\t\t : " + FullName);
Console.WriteLine("Degree\t\t\t : " + degree);
Console.WriteLine("Penalitiest\t\t\t: " + penalities);
Console.WriteLine("DayesWorked\t\t: " + dayesWorked);
Console.WriteLine("Salary\t\t : " + salary);
Console.WriteLine("IsEgyptian\t\t: " + isEgyptian);
Console.WriteLine("BirthDate\t\t: " + birthDate);
Console.WriteLine("hiringDate\t\t: " + hiringDate);



Console.WriteLine("sizeof(byte): " + sizeof(byte));
Console.WriteLine("typeof(byte): " + typeof(byte));
Console.WriteLine("sizeof(sbyte): " + sizeof(sbyte));
Console.WriteLine("typeof(sbyte): " + typeof(sbyte));
Console.WriteLine("sizeof(short): " + sizeof(short));
Console.WriteLine("typeof(short): " + typeof(short));
Console.WriteLine("sizeof(ushort): " + sizeof(ushort));
Console.WriteLine("typeof(ushort): " + typeof(ushort));
Console.WriteLine("sizeof(int): " + sizeof(int));
Console.WriteLine("typeof(int): " + typeof(int));
Console.WriteLine("sizeof(uint): " + sizeof(uint));
Console.WriteLine("typeof(uint): " + typeof(uint));
Console.WriteLine("sizeof(long): " + sizeof(long));
Console.WriteLine("typeof(long): " + typeof(long));
Console.WriteLine("sizeof(ulong): " + sizeof(ulong));
Console.WriteLine("typeof(ulong): " + typeof(ulong));
Console.WriteLine("sizeof(float): " + sizeof(float));
Console.WriteLine("typeof(float): " + typeof(float));
Console.WriteLine("sizeof(double): " + sizeof(double));
Console.WriteLine("typeof(double): " + typeof(double));
Console.WriteLine("sizeof(decimal): " + sizeof(decimal));
Console.WriteLine("typeof(decimal): " + typeof(decimal));

Console.WriteLine();

Console.WriteLine("FullName.GetType(): " + FullName.GetType());
Console.WriteLine("degree.GetType(): " + degree.GetType());
Console.WriteLine("penalities.GetType(): " + penalities.GetType());
Console.WriteLine("dayesWorked.GetType(): " + dayesWorked.GetType());
Console.WriteLine("salary.GetType(): " + salary.GetType());
Console.WriteLine("isEgyptian.GetType(): " + isEgyptian.GetType());
Console.WriteLine("birthDate.GetType(): " + birthDate.GetType());
Console.WriteLine("hiringDate.GetType(): " + hiringDate.GetType());


const byte TestStandardTemperature = 28;
Console.WriteLine("TestStandard Temperature : " + TestStandardTemperature);
byte hotTemperature = TestStandardTemperature + 10;
Console.WriteLine("hotTemperature : " + hotTemperature);
Console.WriteLine("hotTemperature > TestStandard Temperature : " + (hotTemperature > TestStandardTemperature));



char degree = new char();
byte penalties = new byte();
short daysworked = new short();
decimal salary = new decimal();
bool isEgyptian = new bool();
DateTime birthDate = new DateTime();
double weight = new double();

Console.WriteLine("Degree: " + degree + "|"); Console.WriteLine("penalties: " + penalties);
Console.WriteLine("DaysWorked: " + daysworked);
Console.WriteLine("Salary: " + salary);
Console.WriteLine("IsEgyptian: " + isEgyptian);
Console.WriteLine("BirthDate: " + birthDate);
Console.WriteLine("Weight: " + weight);


var a = 2000_000_000; 
var b = 4000_000_000;
var c = 4000_000_000_000; 
var d = 4.25; 
var e = 4.25f;
var f = 4.25m; 
var isGraduate = false; 
var classification = 'C';
Console.WriteLine("a.GetType(): " + a.GetType());
Console.WriteLine("b.GetType(): " + b.GetType());
Console.WriteLine("c.GetType(): " + c.GetType());
Console.WriteLine("d.GetType(): " + d.GetType());
Console.WriteLine("e.GetType(): " + e.GetType()); Console.WriteLine("f, GetType(): " + f.GetType());
Console.WriteLine("isGraduate.GetType(): " + isGraduate.GetType());
Console.WriteLine("classification.GetType(): " + classification.GetType());

Selim, [7/3/2024 4:25 PM]
Console.WriteLine("ProductCodes.SIS.GetType(): " + ProductCodes.SIS.GetType());
Console.WriteLine("ProductCodes.SIS: " + ProductCodes.SIS);
Console.WriteLine(" (int) ProductCodes.SIS: " + (int)ProductCodes.SIS);

Console.WriteLine("Seasons.Autumn: " + Seasons.Autumn);
Console.WriteLine(" (int) Seasons.Autumn: " + (int)Seasons.Autumn);

enum ProductCodes
{
    ERP = 329,
    SIS = 548,
    HIS = 752,
    CRM = 193
}
enum Seasons
{
    Autumn,
    Winter,
    Spring,
    Summer
}




int x = 2_000_000_000;
long y = x;
Console.WriteLine("y: " + y);

long a = 1_000_000_000;
int b = (int)a;
Console.WriteLine("b: " + b);

long c = 7_000_000_000;
int d = (int)c;
Console.WriteLine("d: " + d);




Console.WriteLine("Enter number of company employees: "); 
int companyEmployees = Convert.ToInt32(Console.ReadLine());

if (companyEmployees > short.MaxValue) {
    Console.WriteLine("Number of Company Employees is too large to short maximum value");
    return;
}
if (companyEmployees < short.MinValue)  {
    Console.WriteLine("Number of Company Employees is too small to short minimum value");
    return;
}

short companyEmps = (short)companyEmployees;
Console.WriteLine("companyEmps: " + companyEmps);


*/


/*Console.WriteLine("Enter number of company employees: "); 
int companyEmployees = Convert.ToInt32(Console.ReadLine());

if (companyEmployees > short.MaxValue)
{
    Console.WriteLine("Number of Company Employees is too large to short maximum value");
    return;
}
if (companyEmployees < short.MinValue)
{
    Console.WriteLine("Number of Company Employees is too small to short minimum value");
    return;
}
short companyEmps = (short)companyEmployees;
Console.WriteLine("companyEmps: " + companyEmps);



bool isStudent = true;
byte undergraduate = 1;
Console.WriteLine("isStudent: " + isStudent);
Console.WriteLine("undergraduate: " + Convert.ToByte(isStudent));

string distance1 = "250";
int dist1 = Convert.ToInt32(distance1);
string distance2 = "1200";
int dist2 = Int32.Parse(distance2);


short totalDistance = (short)(dist1 + dist2); 

Console.WriteLine("Total Distance: " + totalDistance);


string distance3 = "3000";
short dist3 = short.Parse(distance3);
string distance4 = "4500";
short dist4 = short.Parse(distance4);

Console.WriteLine("Total Distance: " + (dist3 + dist4));


DateTime birthDate = new DateTime(2002, 11, 29); 
int code = 2700191;
Console.WriteLine(Convert.ToString(birthDate.Year) + 
                  Convert.ToString(birthDate.Month) + 
                  Convert.ToString(birthDate.Day) + 
                  Convert.ToString(code));

Console.WriteLine(birthDate.Year.ToString() + 
                  birthDate.Month.ToString() +
                  birthDate.Day.ToString() + 
                  code.ToString());

double firstNo = 0.579;
double secondNo = 5943.678;
Console.WriteLine(firstNo.ToString());
Console.WriteLine("N: " + firstNo.ToString("N"));
Console.WriteLine("NO: " + firstNo.ToString("NO"));
Console.WriteLine("N1: " + firstNo.ToString("N1"));
Console.WriteLine("N2: " + firstNo.ToString("N2"));
Console.WriteLine("N3: " + firstNo.ToString("N3"));
Console.WriteLine("N4: " + firstNo.ToString("N4"));
Console.WriteLine("N5: " + firstNo.ToString("N5"));
*/
/*
using System.Globalization;
using System.Threading.Channels;

double firstNo = 0.579;

Console.WriteLine("firstNo.ToString(\"#.##\"): " + firstNo.ToString("#.##"));
Console.WriteLine("firstNo.ToString(\"0.##\"): " + firstNo.ToString("0.##"));
Console.WriteLine("firstNo.ToString(\"#.###\"): " + firstNo.ToString("#.###")); 
Console.WriteLine("firstNo.ToString(\"#.####\"): " + firstNo.ToString("#.####"));
Console.WriteLine("firstNo.ToString(\"#.###0\"): " + firstNo.ToString("#.###0"));

Console.WriteLine();

Console.WriteLine("firstNo.ToString(\"C\"): " + firstNo.ToString("C"));
Console.WriteLine("firstNo.ToString(\"CO\"): " + firstNo.ToString("C0")); 
Console.WriteLine("firstNo.ToString(\"C1\"): " + firstNo.ToString("C1"));
Console.WriteLine("firstNo.ToString(\"C2\"): " + firstNo.ToString("C2"));
Console.WriteLine("firstNo.ToString(\"C3\"): " + firstNo.ToString("C3"));
Console.WriteLine("firstNo.ToString(\"C4\"): " + firstNo.ToString("C4")); 
Console.WriteLine("firstNo.ToString(\"C5\"): " + firstNo.ToString("C5"));

Console.WriteLine();

Console.WriteLine("en-US: " + firstNo.ToString("C2", CultureInfo.CreateSpecificCulture("en - US")));
Console.WriteLine("en-GB: " + firstNo.ToString("C2", CultureInfo.CreateSpecificCulture("en-GB")));
Console.WriteLine("ar-EG: " + firstNo.ToString("C2", CultureInfo.CreateSpecificCulture("ar-EG")));
Console.WriteLine("ar-KW: " + firstNo.ToString("C2", CultureInfo.CreateSpecificCulture("ar-KW")))


using System.Globalization;
using System.Threading.Channels;

double firstNo = 0.579;
double secondNo = 5943.678;


Console.WriteLine("firstNo.ToString(\"#.##\"): " + firstNo.ToString("#.##"));
Console.WriteLine("firstNo.ToString(\"0.##\"): " + firstNo.ToString("0.##"));
Console.WriteLine("firstNo.ToString(\"#.###\"): " + firstNo.ToString("#.###")); 
Console.WriteLine("firstNo.ToString(\"#.####\"): " + firstNo.ToString("#.####"));
Console.WriteLine("firstNo.ToString(\"#.###0\"): " + firstNo.ToString("#.###0"));

Console.WriteLine();

Selim, [7/3/2024 4:24 PM]
Console.WriteLine("firstNo.ToString(\"C\"): " + firstNo.ToString("C"));
Console.WriteLine("firstNo.ToString(\"CO\"): " + firstNo.ToString("C0")); 
Console.WriteLine("firstNo.ToString(\"C1\"): " + firstNo.ToString("C1"));
Console.WriteLine("firstNo.ToString(\"C2\"): " + firstNo.ToString("C2"));
Console.WriteLine("firstNo.ToString(\"C3\"): " + firstNo.ToString("C3"));
Console.WriteLine("firstNo.ToString(\"C4\"): " + firstNo.ToString("C4"));
Console.WriteLine("firstNo.ToString(\"C5\"): " + firstNo.ToString("C5"));

Console.WriteLine();

Console.WriteLine("en-US: " + firstNo.ToString("C2", CultureInfo.CreateSpecificCulture("en-US")));
Console.WriteLine("en-GB: " + firstNo.ToString("C2", CultureInfo.CreateSpecificCulture("en-GB")));
Console.WriteLine("ar-EG: " + firstNo.ToString("C2", CultureInfo.CreateSpecificCulture("ar-EG")));
Console.WriteLine("ar-KW: " + firstNo.ToString("C2", CultureInfo.CreateSpecificCulture("ar-KW")));


double firstNo = 0.579;

Console.WriteLine("firstNo.ToString(\"p\") : " + firstNo.ToString("p"));
Console.WriteLine("firstNo.ToString(\"p0\"): " + firstNo.ToString("p0"));
Console.WriteLine("firstNo.ToString(\"p1\"): " + firstNo.ToString("p1"));
Console.WriteLine("firstNo.ToString(\"p2\"): " + firstNo.ToString("p2"));
Console.WriteLine("firstNo.ToString(\"p3\"): " + firstNo.ToString("p3"));
Console.WriteLine("firstNo.ToString(\"p4\"): " + firstNo.ToString("p4"));
Console.WriteLine("firstNo.ToString(\"p5\"): " + firstNo.ToString("p5"));



Console.WriteLine("Enter The First Number: ");
double firstNO = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter The second Number: ");

double secondNo = double.Parse(Console.ReadLine()); 

double add = firstNO + secondNo;
double sub = firstNO - secondNo;
double mult = firstNO * secondNo;
double div = firstNO / secondNo;
double rem = firstNO % secondNo;
double exp = Math.Pow(firstNO, secondNo);

Console.WriteLine("Addition: " + add + "\n" +
                  "Subtraction: " + sub + "\n" +
                  "Multiplication: " + mult + "\n" +
                  "Division: " + div + "\n" +
                  "Remainder: " + rem + "\n" +
                  "Exponentiation: " + exp);



Console.WriteLine("Math.pow(9, 2): " + Math.Pow(9, 2) + "\n" +
                  "Math.Sqrt(25): " + Math.Sqrt(25) + "\n" +
                  "Math.Pow(25, (double)1 / (double)2): " + Math.Pow(25, (double)1 / (double)2) + "\n" +
                  "Math.Pow(25, 1.0 / 2.0): " + Math.Pow(25, 1.0 / 2.0) + "\n" +
                  "Math.Cbrt(27): " + Math.Cbrt(27) + "\n" +
                  "Math.Pow(27, (double)1 / (double)3) " + Math.Pow(27, (double)1 / (double)3) + "\n" +
                  "Math.Pow(25, 1.0 / 3.0): " + Math.Pow(25, 1.0 / 3.0) + "\n" +
                  "Math.PI: " + Math.PI + "\n" +
                  "Math.Abs(-57): " + Math.Abs(-57) + "\n" +
                  "Math.Round(7.5): " + Math.Round(7.5) + "\n" +
                  "Math.Round(7.6): " + Math.Round(7.6) + "\n" +
                  "Math.Ceiling(3.1): " + Math.Ceiling(3.1) + "\n" +
                  "Math.Floor(4.9): " + Math.Floor(4.9) + "\n" +
                  "Math.Max(2, 7): " + Math.Max(2, 7) + "\n" +
                  "Math.Min(3, 8) " + Math.Min(3, 8) + "\n" +
                  "Math.Sin(90 * Math.PI / 180): " + Math.Sin(90 * Math.PI / 180) + "\n" +
                  "Math.Cos(90 * Math.PI / 180): " + Math.Cos(90 * Math.PI / 180) + "\n" +
                  "Math.Tan(90 * Math.PI / 180): " + Math.Tan(90 * Math.PI / 180) + "\n");



Console.WriteLine("(double)1 / (double)2): " + (double)1 / (double)2 + "\n" +
                  "(double)1 / 2): " + (double)1 / 2 + "\n" +
                  "1 / 2: " + 1 / 2 + "\n" +
                  "(double)1 / (double)3): " + (double)1 / (double)3 + "\n" +
                  "1.0 / 3.0: " + 1.0 / 3.0 + "\n" +
                  "1 / 3: " + 1 / 3 + "\n" +
                  "(1 - 0.25): " + (1 - 0.25):


//Console.WriteLine("(int)0.51: " + (int)0.51 + "\n" + )

Selim, [7/3/2024 4:24 PM]
int X = 5;
Console.WriteLine("X: " + X + "\n" +
                  "++X: " + ++X + "\n" +
                  "X++: " + X++ + "\n" +
                  "X: " + X + "\n" +

                  "--X: " + --X + "\n" +
                  "X--: " + X-- + "\n" +
                  "X: " + X + "\n");


double basicSalary = 12000;
double additionRatio = 0.75;
double deductionRatio = 0.25;
double months = 5;
double totalAmount;

totalAmount = (basicSalary + basicSalary * additionRatio - basicSalary * deductionRatio) *  months;
Console.WriteLine("totalAmount: " + totalAmount);

double x = 1000;

Console.WriteLine("X: " + x);
x += 500;
Console.WriteLine("X += 500: " + x);

x -= 100;
Console.WriteLine("X -= 100: " + x);

x *= 2;
Console.WriteLine("X *= 2: " + x);

x /= 4;
Console.WriteLine("X /= 4: " + x);



byte firstNo = 7;
byte secondNo = 5;

Console.WriteLine("First Number: " + firstNo + "\n" + "Second Number: " + secondNo);

Console.WriteLine("Equal\t\t\t\t: " + (firstNo == secondNo) + "\n" +
                  "Not equal\t\t\t: " + (firstNo != secondNo) + "\n" +
                  "Greater than\t\t\t: " + (firstNo > secondNo) + "\n" +
                  "Less than\t\t\t: " + (firstNo < secondNo) + "\n" +
                  "Greather than or equal to\t: " + (firstNo >= secondNo) + "\n" +
                  "Less than or equal to\t\t: " + (firstNo <= secondNo));



Console.WriteLine("true && true: " + (true && true) + "\n" +
                  "true && false: " + (true && false) + "\n" +
                  "false && true: " + (false && true) + "\n" +
                  "false && false: " + (false && false) + "\n");

Console.WriteLine("true && true: " + (true && true) + "\n" +
                  "true && false: " + (true && false) +"\n" +
                  "false && true: " + (false && true) +"\n" +
                  "false && false: " + (false && false) +"\n");

Console.WriteLine("!true: " + !true + "\n" + "!false: " + !false);

Console.WriteLine("Enter Your Age: ");
byte age = Convert.ToByte(Console.ReadLine());
Console.WriteLine("Age: " + (age >= 21 && age <= 30));

Console.WriteLine("Enter your foreign language (E/F): ");
char foreignLanguage = Convert.ToChar(Console.ReadLine());
Console.WriteLine("foreignLanguage: " + (foreignLanguage == 'E' || foreignLanguage == 'F'));

Console.WriteLine("Have you ever applied for this job before?(y/n)");
char applaiedBefore = char.Parse(Console.ReadLine());
Console.WriteLine("New Applicant: " + !(applaiedBefore == 'y'));


int SumTwoNumbers(int firstNo, int secondNo) {
    return firstNo + secondNo;
}
Console.WriteLine(SumTwoNumbers(7, 4));

void RemindUpdatePassword(string name) {
    Console.WriteLine("Hi " + name + "\nPlease Update your password.");

}

RemindUpdatePassword("Ayman Asharf");
RemindUpdatePassword("Hossam Mahmoud");
RemindUpdatePassword("Amr Mostafa");

void showDetails(string fullName, string Nationality = "Egyptian") {
    Console.WriteLine("FullName: " + fullName + "\nNationality: " + Nationality);
}

showDetails("Mostafa Ali");
showDetails("Ahmed Othman", "kuwaiti");
showDetails("Hassan Ahmed", "Egyptian");
showDetails(Nationality: "Iraqi", fullName: "Osama Mahmoud");

Console.WriteLine("Enter score :");
double score = Convert.ToDouble(Console.ReadLine());

string studentStatus = score >= 50 ? "Passed" : "Failed";
Console.WriteLine("Student Status: " + studentStatus);

string studentGrade = score >= 90 ? "Perfect" :
                       score >= 80 ? "Very Good" :
                        score >= 65 ? "Good" :
                         score >= 50 ? "Acceptable" :
                          score >= 40 ? "Poor" : "Very Poor";

Console.WriteLine("Student Grade: " + studentGrade);

Console.Write("Where are you from? ");
string country = Console.ReadLine();
double discountRatio;
switch (country) {
    case "Egypt":
        discountRatio = 0.30;
        break;
    case "Libya":
        discountRatio = 0.20;
        break;
    default:
        discountRatio = 0.10;
        break;
}

Console.WriteLine("Discount Ratio: " + discountRatio.ToString("P0"));

for (int i = 0; i < 5; i++) {
    Console.WriteLine((i + 1) + "- Welcome to for loop " + i);

}
Console.WriteLine();

for (int i = 1; i < 6; i++) {
    Console.WriteLine(i + "- Welcome to for loop " + i );


}
Console.WriteLine();

for (int i = 1; i <= 5; i++) {
    Console.WriteLine(i + "- Welcome to for loop " + i);


}
Console.WriteLine();


for (int i = 5; i >= 1 ; i--) {
    Console.WriteLine(i + ". Welcome to for loop " + i);


}
Console.WriteLine();


for (int i = 0; i < 5; i++) {
    Console.WriteLine((i + 1) + "* Welcome to for loop " + i );
    if (i == 3) {
        break;
    }

}

int count = 0, sum = 0;
for (int i = 1; i <= 10; i++)
{
    if (i % 3 == 0)
    {
        count++;
        sum += i;
        continue;
    }
    Console.WriteLine(i);
}
Console.WriteLine("Count = " + count + "\nSum = " + sum);
Console.WriteLine();

for (int i = 1; i <= 10; i++) {

    if (i % 2 == 0) continue;
    Console.WriteLine(i);
}

Console.WriteLine();

for (int i = 1; i <= 10; i++) {

    if (i % 2 != 0) {
        continue;
    }
    Console.WriteLine(i);
}

Console.WriteLine();

for (int i = 10; i >= 1; i--) {
    if (i % 2 != 0) {
        continue;
    }
    Console.WriteLine(i);
}
*/


////string products = string.Empty;

////for (string prod = string.Empty; prod != "done";)
////{
////    Console.WriteLine("Enter a new product name (when finish enter done): ");
////    prod = Console.ReadLine();

////    if (prod != "done")
////    {
////        products += "\n- " + prod;
////    }

////}

////Console.WriteLine("products:" + products);    


////for (int i = 0, j = 10; i + j < 20; i++, j++)
////{
////    Console.WriteLine("i + j: " + (i + j));
////}



// ABC
//DEF
//GHI
//JKL


//Console.WriteLine("selim");


//Console.Write("Enter the number of products: ");
//byte numberOfProducts = byte.Parse(Console.ReadLine());
//string allProducts = string.Empty;

//for (int i = 0; i < numberOfProducts; i++)
//{
//    Console.Write("Enter product number" + (i + 1) + "'s name: ");
//    string productName = Console.ReadLine();
//    Console.Write("Enter " + productName + "'s number of customers: ");
//    short numberOfCustomers = short.Parse(Console.ReadLine());
//    string prodcutCustomerNames = string.Empty;

//    for (int j = 0; j < numberOfCustomers; j++)
//    {
//        Console.Write("Enter customer number" + (j + 1) + "'s name: ");
//        prodcutCustomerNames += "\t" + Console.ReadLine() + "\n";
//    }
//    allProducts += "\n" + (i + 1) + " " + productName + ": \n" + prodcutCustomerNames;
//}
//Console.WriteLine(allProducts);

//string iti = "MCIT ITI";

//foreach (var item in iti)
//{
//    Console.WriteLine("\t|" + item + "|");
//}

//string password = "";
//while (password != "ABC97%")
//{
//    Console.WriteLine("Enter your Password: ");
//    password = Console.ReadLine();
//}
//Console.WriteLine("Welcome to Sunshine for Software Solutions");
//Console.WriteLine();
//char answer = '\0';
//do
//{
//    Console.WriteLine("Trying to connect....");
//    Console.WriteLine("Connection Failed.\nRetry?(y/n)");
//    answer = char.Parse(Console.ReadLine());
//}
//while (answer == 'y' || answer == 'Y');

//var week1production = new int[5] { 20, 10, 50, 40, 30 };
//var week2production = new int[] { 22, 12, 52, 42, 32 };
//int[] week3production = { 23, 13, 53, 43, 33 };
//var week4production = new int[5] { 24, 14, 54, 44, 34 };
//var week5production = new int[] { 25, 15, 55, 45, 35 };

//Console.WriteLine("week3production.Length : " + week3production.Length);
//Console.WriteLine("week5production[3] : " + week5production[3]);
//week5production[3] = 47;
//Console.WriteLine("week5production[3] : " + week5production[3]);

//Console.WriteLine("Array.IndexOf(week5production, 15) : " + Array.IndexOf(week5production, 15));

//Array.Clear(week5production, 1, 3);
//Console.WriteLine("week5production: ");
//foreach (int dayProduction in week5production)
//{
//    Console.WriteLine(dayProduction);
//}

//int[] week4production1 = new int[3];
//int[] week4production2 = new int[2];

//Console.WriteLine("week4production1 : ");
//Array.Copy(week4production, week4production1, 3);

//foreach (int dayProduction in week4production1)
//{
//    Console.WriteLine(dayProduction);
//}

//Array.Copy(week4production, 3, week4production2, 0, 2);
//Console.WriteLine("week4production2 :");

//foreach (int dayProduction in week4production2)
//{ Console.WriteLine(dayProduction); }




//byte[] week6Production = new byte[5] { 60, 80, 100, 70, 90 };
//Console.WriteLine("week6Production befor Sort: ");

//foreach (int dayProduction in week6Production)
//{
//    Console.WriteLine(dayProduction);
//}

//Array.Sort(week6Production);
//Console.WriteLine("week6Production after Sort: ");
//foreach (int dayProduction in week6Production)
//{
//    Console.WriteLine(dayProduction);
//}

//byte[] week7Production = new byte[5] { 50, 40, 60, 30, 70 };
//Console.WriteLine("week7Production befor Sort: ");

//foreach (int dayProduction in week7Production)
//{
//    Console.WriteLine(dayProduction);
//}

//Array.Sort(week7Production, 1, 3);
//Console.WriteLine("week7Production after Sort: ");
//foreach (int dayProduction in week7Production)
//{
//    Console.WriteLine(dayProduction);
//}

//byte[] week6Production = new byte[5] { 60, 80, 100, 70, 90 };
//Console.WriteLine("week6Production befor Reverse: ");

//foreach (int dayProduction in week6Production)
//{
//    Console.WriteLine(dayProduction);
//}

//Array.Reverse(week6Production);
//Console.WriteLine("week6Production after Reverse: ");
//foreach (int dayProduction in week6Production)
//{
//    Console.WriteLine(dayProduction);
//}

//byte[] week7Production = new byte[5] { 50, 40, 60, 30, 70 };
//Console.WriteLine("week7Production befor Reverse: ");

//foreach (int dayProduction in week7Production)
//{
//    Console.WriteLine(dayProduction);
//}

//Array.Reverse(week7Production, 1, 3);
//Console.WriteLine("week7Production after Reverse: ");
//foreach (int dayProduction in week7Production)
//{
//    Console.WriteLine(dayProduction);
//}

//double SumUsingArrayParameter(double[] numbers)
//{
//    double sum = 0;

//    foreach (double number in numbers)
//    {
//        sum += number;
//    }
//    return sum;
//}

//double[] week10Sales = { 30.5, 29, 40, 21 };
//double week10TotalSales = SumUsingArrayParameter(week10Sales); 
//Console.WriteLine("week10TotalSales: " + week10TotalSales);

//double SumUsingParams(params double[] numbers)
//{
//    double sum = 0;

//    foreach (double number in numbers)
//    {
//        sum += number;
//    }
//    return sum;
//}

//double week20TotalSales = SumUsingParams(45, 20, 35, 29, 31); 
//Console.WriteLine("week20TotalSales: " + week20TotalSales);
//Console.WriteLine("week10TotalSalesUsingParams: " + SumUsingParams(week10Sales));

//var juneSales = new int[4, 5]
//{
//    {31, 21, 51, 41, 61 },
//    {32, 22, 52, 42, 62 },
//    {33 , 23, 53, 43, 63 },
//    {34, 24, 54, 44, 64}

//};

//Console.WriteLine("week2Day4Sales juneSales[1, 3]: " + juneSales[1, 3]);
//juneSales[1, 3] = 47;
//Console.WriteLine("week2Day4Sales juneSales[1, 3]: " + juneSales[1, 3]);

//Console.WriteLine("------------------------------------------------------");

//for (int i = 0; i < juneSales.GetLength(0); i++)
//{
//    Console.WriteLine("june Week " + (i + 1) + " :");
//    for (int j = 0; j < juneSales.GetLength(1); j++)
//    {
//        Console.WriteLine(juneSales[i, j]);
//    }

//}

//using System.Collections;
//ArrayList scores1 = new ArrayList() { 75, 98, "Eighty-two" };
//for (int i = 0; i < scores1.Count; i++)
//{
//    Console.WriteLine(scores1[i]);
//}

//Console.WriteLine();

//ArrayList countries = new ArrayList() { "Egypt","Oman","Kuwait","Bahrain" };

//countries.Add("Morocco");
//countries.Add("Algeria");

//foreach (string country in countries)
//{
//    Console.WriteLine(country);
//}

//Queue<string> waitCustomers = new Queue<string>();

//waitCustomers.Enqueue("1- Wael Mahmoud");
//waitCustomers.Enqueue("2- Ayman Ali");
//waitCustomers.Enqueue("3- Hossam Mostafa");

//foreach (var Customer in waitCustomers)
//{
//    Console.WriteLine(Customer);
//}

//waitCustomers.Dequeue();
//Console.WriteLine();
//Console.WriteLine("waitCustomers After Dequeue");

//foreach (var Customer in waitCustomers)
//{
//    Console.WriteLine(Customer);
//}

//Console.WriteLine("-------------------");

//Stack<string> Calls = new Stack<string>();
//Calls.Push("1- Khaild Ahmed");
//Calls.Push("2- Osama Ashraf");
//Calls.Push("3- Nael Omar");

//foreach (var Call in Calls)
//{
//    Console.WriteLine(Call);
//}

//Calls.Pop();
//Console.WriteLine("-------------------");
//Console.WriteLine("Calls After POP");

//foreach (var Call in Calls)
//{
//    Console.WriteLine(Call);
//}


//List<string> products = new List<string>() { "SIS", "ERP", "HRMS" };
//products.Add("CRM");
//products.Add("HIS");

//List<string> newProducts = new List<string>() { "ABC", "DEF" };
//products.AddRange(newProducts);
//products.AddRange(new List<string>() { "GHI", "JKL" });

//string[] veryNewProducts = new string[] { "MNO", "PQR" };
//products.AddRange(veryNewProducts);
//products.AddRange(new string[] { "STU", "VWX" });

//Console.WriteLine("products[2] : " + products[2]);
//products[2] = "HRIS";
//Console.WriteLine("products[2] : " + products[2]);

//Console.WriteLine("products.Count() : " + products.Count());
//Console.WriteLine("products.Count : " + products.Count);

//for (int i = 0; i < products.Count; i++)
//{
//    Console.WriteLine(products[i]);
//}
//Console.WriteLine();

//foreach (string product in products)
//{
//    Console.WriteLine(product);
//}

//string[] productsArray = products.ToArray();
//Console.WriteLine("\nproductsArray: ");
//foreach(string product in productsArray)
//{
//    Console.WriteLine(product);
//}
//string[] continentArray = new string[6] { "Af", "As", "Eu", "Na", "Sa", "En" };
//List<string> continentsList = continentArray.ToList();
//Console.WriteLine("\ncontinentsList: ");
//foreach (string continent in continentsList)
//{
//    Console.WriteLine(continent);


//}

//Console.WriteLine("\ncontinentsList.IndexOf(\"Eu\"): " + continentsList.IndexOf("Eu"));

//Console.WriteLine("\ncontinentsList.Contains(\"Rs\"): " + continentsList.Contains("Rs"));

//Console.WriteLine("\ncontinentsList.Contains(\"Eu\"): " + continentsList.Contains("Eu"));
//Console.WriteLine("\ncontinentsList.IndexOf(\"Rs\"): " + continentsList.IndexOf("Rs"));
//continentsList.Remove("Na");
//continentsList.RemoveAt(1);
//continentsList.RemoveRange(1, 2);
//Console.WriteLine("\nAfter Remove: ");

//foreach (string continent in continentsList)
//{
//    Console.WriteLine(continent);
//}

//Console.WriteLine("\nAfter Remove: ");
//continentsList.Clear();
//foreach (string continent in continentsList)
//{
//    Console.WriteLine(continent);

//}


//Dictionary<int, string> branches = new Dictionary<int, string>()
//{
//    {1010, "Morocco"},
//    {1020, "Tunisia"},
//    {2010, "Thailand"},
//    {2020, "China"}
//};

//branches.Add(3010, "England");
//branches.Add(3020, "France");

//Console.WriteLine("branches[1020]: " + branches[1020]);
//branches[1020] = "Mauritania";
//Console.WriteLine("branches[1020]: " + branches[1020]);

//foreach (var branch in branches)
//{
//    Console.WriteLine(branch.Key + ": " + branch.Value);
//}

//Console.WriteLine("\nbranches.ContainsKey(1030): " + branches.ContainsKey(1030));
//Console.WriteLine("\nbranches.ContainsKey(1020): " + branches.ContainsKey(1020));
//Console.WriteLine("\nbranches.ContainsKey(\"Thailand\"): " + branches.ContainsValue("Thailand"));
//Console.WriteLine("\nbranches.ContainsKey(\"jaban\"): " + branches.ContainsValue("jaban"));


//branches.Remove(3010);
//Console.WriteLine("\nAfter Remove (3010): ");

//foreach (var branch in branches)
//{
//    Console.WriteLine(branch.Key + ": " + branch.Value);
//}


//string escapeCharacterTest = "New Line\n- tab:\t- Backslash:\\ - single Quate \' - double Quate\"";
//Console.WriteLine("escapeCharacterTest" + escapeCharacterTest);
//Console.WriteLine("Tabular format : ");
//Console.WriteLine("SN\tName\tCity\n1\tAli\tCairo\n2\tMostafa\tGiza");

//string iti = "information Tenhnology Institute";
//Console.WriteLine("iti.StartsWith(\"MC\")" + iti.StartsWith("MC"));
//Console.WriteLine("iti.StartsWith(\"Info\")" + iti.StartsWith("Info"));

//Console.WriteLine("iti.EndsWith(\"gy\")" + iti.EndsWith("gy"));
//Console.WriteLine("iti.EndsWith(\"te\")" + iti.EndsWith("te"));

//Console.WriteLine("iti.EndsWith(\"cs\")" + iti.Contains("cs"));
//Console.WriteLine("iti.EndsWith(\"tec\")" + iti.Contains("tec"));

//Console.WriteLine("iti.IndexOf(\"o\")" + iti.IndexOf('o'));
//Console.WriteLine("iti.LastIndexOf(\"o\")" + iti.LastIndexOf('O'));


//Console.WriteLine("iti.IndexOf(\"o\")" + iti.IndexOf("o"));
//Console.WriteLine("iti.LastIndexOf(\"o\")" + iti.LastIndexOf("o"));

//Console.WriteLine("iti.IndexOf(\"o\")" + iti.IndexOf("ti"));
//Console.WriteLine("iti.LastIndexOf(\"o\")" + iti.LastIndexOf("ti"));

//string cs = "      Computer Science       ";
//Console.WriteLine("Cs:|" + cs + "|");
//Console.WriteLine("cs.TrimStart():|" + cs.TrimStart() + "|");
//Console.WriteLine("cs.TrimEnd():|" + cs.TrimEnd() + "|");
//Console.WriteLine("cs.Trim():|" + cs.Trim() + "|");





using itiSession;
using Second;
using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text;

//string strNull  = null;
//string strEmpty = string.Empty;
//string strOneOrMoreSpaces = "   ";
//string strProgLang = "C#";

//Console.WriteLine("string.IsNullOrEmpty(strNull):" + string.IsNullOrEmpty(strNull));
//Console.WriteLine("string.IsNullOrEmpty(strEmpty):" + string.IsNullOrEmpty(strEmpty));
//Console.WriteLine("string.IsNullOrEmpty(strOneOrMoreSpaces):" + string.IsNullOrEmpty(strOneOrMoreSpaces));
//Console.WriteLine("string.IsNullOrEmpty(strProgLang):" + string.IsNullOrEmpty(strProgLang));

//Console.WriteLine();

//Console.WriteLine("string.IsNullOrWhiteSpace(strNull):" + string.IsNullOrWhiteSpace(strNull));
//Console.WriteLine("string.IsNullOrWhiteSpace(strEmpty):" + string.IsNullOrWhiteSpace(strEmpty));
//Console.WriteLine("string.IsNullOrWhiteSpace(strOneOrMoreSpaces):" + string.IsNullOrWhiteSpace(strOneOrMoreSpaces));
//Console.WriteLine("string.IsNullOrWhiteSpace(strProgLang):" + string.IsNullOrWhiteSpace(strProgLang));

//string iti = "MCIT Information Technology Institute";
//Console.WriteLine("\niti: " + iti);
//Console.WriteLine("iti.ToUpper()" + iti.ToUpper());
//Console.WriteLine("iti.ToLower()" + iti.ToLower());

//Console.WriteLine("\niti.Replace(' ', '-'): " + iti.Replace(' ', '-'));
//Console.WriteLine("\niti.Replace(\" \", \"-\"): " + iti.Replace(" ", "-"));
//Console.WriteLine("\niti.Replace(\"In\", \"iN\"): " + iti.Replace("In", "iN"));

//Console.WriteLine("\niti.Substring(5, 11): " + iti.Substring(5, 11));

//string[] itiSplittedStrings = iti.Split(" ");
//for (int i = 0;  i < itiSplittedStrings.Length; i++)
//{
//    Console.WriteLine(i + 1 + ". " + itiSplittedStrings[i]);
//}
//char[] itiCharArray = iti.ToCharArray();
//for (int i = 0; i < itiCharArray.Length; i++)
//{
//    Console.WriteLine(i + 1 + ". " + itiCharArray[i] + " ");

//}


//string en = "English";
//Console.WriteLine("en[2]: " + en[2]);








//StringBuilder sbTest = new StringBuilder();
//sbTest.Append('A');
//sbTest.Append('B');
//sbTest.Append('C');
//Console.WriteLine("sbTest: " + sbTest);

//StringBuilder sbAboutCompany = new StringBuilder();
//sbAboutCompany.Append('(', 5);
//sbAboutCompany.Append('*', 10);
//sbAboutCompany.Append("Moon Tech");
//sbAboutCompany.Append('*', 10);
//sbAboutCompany.Append(')', 5);

//sbAboutCompany.AppendLine();

//sbAboutCompany.AppendLine("Our Services:");
//sbAboutCompany.AppendLine("- Web Development,");
//sbAboutCompany.AppendLine("- Mobile Apps,");
//sbAboutCompany.AppendLine("- Desktop Development, and");
//sbAboutCompany.AppendLine("- Custom Development.");
//Console.WriteLine(sbAboutCompany);

//sbAboutCompany.Replace('-', '=');
//sbAboutCompany.Insert(15, ' ');
//sbAboutCompany.Insert(25, ' ');
//sbAboutCompany.Remove(10, 5);
//sbAboutCompany.Remove(21, 5);

//Console.WriteLine("sbAboutCompany[16]" + sbAboutCompany[16]);
//sbAboutCompany[16] = 't';
//Console.WriteLine("sbAboutCompany:\n" + sbAboutCompany);

//sbAboutCompany.Clear();
//Console.WriteLine("sbAboutCompany.Clear():\n" + sbAboutCompany);





//DateTime hiringDateTime = new DateTime(2004, 06, 03, 09, 07, 05, 750, DateTimeKind.Local);

//Console.WriteLine("hiringDateTime.Year: " + hiringDateTime.Year);
//Console.WriteLine("hiringDateTime.Month: " + hiringDateTime.Month);
//Console.WriteLine("hiringDateTime.Day: " + hiringDateTime.Day);
//Console.WriteLine("hiringDateTime.DayOfWeek: " + hiringDateTime.DayOfWeek);
//Console.WriteLine("hiringDateTime.DayOfYear: " + hiringDateTime.DayOfYear);
//Console.WriteLine("hiringDateTime.Hour: " + hiringDateTime.Hour);
//Console.WriteLine("hiringDateTime.Minute: " + hiringDateTime.Minute);
//Console.WriteLine("hiringDateTime.Second: " + hiringDateTime.Second);
//Console.WriteLine("hiringDateTime.Millisecond: " + hiringDateTime.Millisecond);
//Console.WriteLine("hiringDateTime.Kind: " + hiringDateTime.Kind);

//DateTime after3YearsFromhiring = hiringDateTime.AddYears(3);

//Console.WriteLine("after3YearsFromhiringDateTime " + after3YearsFromhiring);

//DateTime before2YearsFromhiring = hiringDateTime.AddYears(-2);
//Console.WriteLine("before2YearsFromhiringDateTime: " + before2YearsFromhiring);

//Console.WriteLine("CultureInfo.CreateSpecificCulture(\"en-US\")" + hiringDateTime.ToString(CultureInfo.CreateSpecificCulture("en-US")));
//Console.WriteLine("CultureInfo.CreateSpecificCulture(\"en-GB\")" + hiringDateTime.ToString(CultureInfo.CreateSpecificCulture("en-GB")));
//Console.WriteLine("CultureInfo.CreateSpecificCulture(\"ar-EG\")" + hiringDateTime.ToString(CultureInfo.CreateSpecificCulture("ar-EG")));

//Console.WriteLine("hiringDateTime.ToLongDateString(): " + hiringDateTime.ToLongDateString());
//Console.WriteLine("hiringDateTime.ToShortDateString(): " + hiringDateTime.ToShortDateString());
//Console.WriteLine("hiringDateTime.ToLongTimeString(): " + hiringDateTime.ToLongTimeString());
//Console.WriteLine("hiringDateTime.ToShortTimeString(): " + hiringDateTime.ToShortTimeString());


//using System.Text;
//using System.Xml.Linq;

//char charH = 'H';
//byte charHCode = (byte)charH;

//Console.WriteLine("charHCode: " + charHCode);

//byte code37 = 37;
//char code37Char = (char)code37;

//Console.WriteLine("code37Char: " + code37Char);

//string name = "Wael Mostafa Ali: ";

//Console.WriteLine("\n\nASCII Codes: ");

//byte[] nameASCIICodes = Encoding.ASCII.GetBytes(name);

//foreach (byte asciiCode in nameASCIICodes)
//{
//    Console.Write(asciiCode + " ");
//}
//Console.WriteLine("\n\nUTF8 Codes:");
//byte[] nameUTF8Codes = Encoding.UTF8.GetBytes(name); foreach (byte utf8Code in nameUTF8Codes)
//{
//    Console.Write(utf8Code + " ");
//}
//Console.WriteLine("\n\nUnicode Codes:");
//byte[] nameUnicodeCodes = Encoding.Unicode.GetBytes(name);

//foreach (byte unicodeCode in nameUnicodeCodes)
//{
//    Console.Write(unicodeCode + " ");
//}

//char CharacterM = 'M';
//Console.WriteLine(
//    " char.IsWhiteSpace(CharacterM)" + char.IsWhiteSpace(CharacterM) + "\n" +
//    " char.IsUpper(CharacterM)" + char.IsUpper(CharacterM) + "\n" +
//    " char.IsLower(CharacterM)" + char.IsLower(CharacterM) + "\n" +
//    " char.IsDigit(CharacterM)" + char.IsDigit(CharacterM) + "\n" +
//    " char.IsNumber(CharacterM)" + char.IsNumber(CharacterM) + "\n" +
//    " char.IsLetter(CharacterM)" + char.IsLetter(CharacterM) + "\n" +
//    " char.IsLetterOrDigit(CharacterM)" + char.IsLetterOrDigit(CharacterM) + "\n" +
//    " char.IsPunctuation(CharacterM)" + char.IsPunctuation(CharacterM) + "\n" +
//    " char.IsSeparator(CharacterM)" + char.IsSeparator(CharacterM));

//Console.WriteLine();

//char CharacterSpace = ' ';

//string firstName = "Ayman";
//string lastName = "Omar";


//Console.WriteLine("\nFull Name: " + firstName + " " + lastName + "\n");
//Console.WriteLine($"Full Name: {firstName} {lastName}");

//string reportPath = "E:\\Projects\\Documents\\Reports\\report2.pdf";
//Console.WriteLine("\nreportPath:\n" + reportPath);

//string report3Path = @"E:\Projects\Documents\Reports\report3.pdf";
//Console.WriteLine("\nreport3Path:\n" + report3Path);

//string prodsAndCusts = "ERP: \n\t - Sunshine Trade\n\t- Lotus Ltd";
//Console.WriteLine("\nprodsAndCusts:\n" + prodsAndCusts);

//string verbatimProdsAndCusts = @"ERP:
//    - Bright Stars Co
//    - Sunrise Ltd";
//Console.WriteLine("\nverbatimProdsAndCusts:\n" + verbatimProdsAndCusts);

//string verbatim2 = @"Yesterday I met Ahmed.""Good morning."" Ahmed said";
//Console.WriteLine("\nverbatim2:\n" + verbatim2);

//string rawStringCountries = """
//Countries:
//    Egypt
//    Kuwait
//""";

//Console.WriteLine("\nrawStringCountries:\n" + rawStringCountries);

//string rawStringPath = """E:\Projects\Documents\Reports\report4.pdf""";
//Console.WriteLine("\nrawStringPath:\n" + rawStringPath);



//Console.WriteLine("DateTime. IsLeapYear (2024): " + DateTime.IsLeapYear(2024));
//Console.WriteLine("DateTime.DaysInMonth (2024, 2): " + DateTime.DaysInMonth(2024, 2));

//DateTime hiringDateTime = new DateTime(2004, 06, 03, 09, 07, 05, 750, DateTimeKind.Local);
//Console.WriteLine("Short date (d): " + hiringDateTime.ToString("d"));
//Console.WriteLine("Long date (D): " + hiringDateTime.ToString("D"));
//Console.WriteLine("Short time (t): " + hiringDateTime.ToString("t"));
//Console.WriteLine("Long time (T): " + hiringDateTime.ToString("T"));
//Console.WriteLine("Full short date/time (f): " + hiringDateTime.ToString("f"));
//Console.WriteLine("Full long date/time (F): " + hiringDateTime.ToString("F"));
//Console.WriteLine("General short date/time (g): " + hiringDateTime.ToString("g"));
//Console.WriteLine("General long date/time (G): " + hiringDateTime.ToString("G"));
//Console.WriteLine("Month day (m or M): " + hiringDateTime.ToString("m"));
//Console.WriteLine("Month day (m or M): " + hiringDateTime.ToString("M"));
//Console.WriteLine("Year month (y or Y): " + hiringDateTime.ToString("y"));
//Console.WriteLine("Year month (y or Y): " + hiringDateTime.ToString("Y"));

//Console.WriteLine("hiringDateTime.ToString(\"d/M/y\"): " + hiringDateTime.ToString("d/M/y"));
//Console.WriteLine("hiringDateTime.ToString(\"d/M/yy\"): " + hiringDateTime.ToString("d/M/yy"));
//Console.WriteLine("hiringDateTime.ToString(\"h:m:s t\"): " + hiringDateTime.ToString("h:m:s t"));
//Console.WriteLine("hiringDateTime.ToString(\"d/M/y h:m:s t\"): " + hiringDateTime.ToString("d/M/y h:m:s t"));

//Console.WriteLine("hiringDateTime.ToString(\"dd/MM/yyyy\"): " + hiringDateTime.ToString("dd/MM/yyyy"));
//Console.WriteLine("hiringDateTime.ToString(\"hh:mm:ss tt\"): " + hiringDateTime.ToString("hh:mm:ss tt"));
//Console.WriteLine("hiringDateTime.ToString(\"dd/MM/yyyy hh:mm:ss tt\"): " + hiringDateTime.ToString("dd/MM/yyyy hh:mm:ss tt"));



//TimeSpan timeSpan1 = new TimeSpan(25, 20, 40, 30, 900);
//Console.WriteLine("timeSpan1: " + timeSpan1);

//TimeSpan timeSpan2 = new TimeSpan(10, 6, 30, 20, 200);
//Console.WriteLine("timeSpan2: " + timeSpan2);

//TimeSpan timeSpan3 = timeSpan1.Subtract(timeSpan2);
//Console.WriteLine("timeSpan3 = timeSpan1.Subtract(timeSpan2): " + timeSpan3);

//TimeSpan timeSpan4 = timeSpan1.Add(timeSpan2);
//Console.WriteLine("timeSpan4 = timeSpan1.Add(timeSpan2): " + timeSpan4);

//DateTime dateTime1 = new DateTime(2019, 10, 25, 20, 40, 45, 200);
//Console.WriteLine("dateTime1: " + dateTime1);

//DateTime dateTime2 = new DateTime(2024, 12, 28, 22, 50, 55, 300);
//Console.WriteLine("dateTime2: " + dateTime2);

//TimeSpan timeSpan5 = dateTime2 - dateTime1;
//Console.WriteLine("timeSpan5 = dateTime2 - dateTime1: " + timeSpan5);

//DateTime dateTime3 = dateTime2.AddYears(3);
//Console.WriteLine("dateTime3 = dateTime2.AddYears (3): " + dateTime3);

//DateTime dateTime4 = dateTime2.AddMonths(-4);
//Console.WriteLine("dateTime4 = dateTime2.AddMonths(-4): " + dateTime4);


//string[] LogicalDrives = Directory.GetLogicalDrives();

//foreach (string Drive in LogicalDrives)
//{
//    Console.WriteLine(Drive);
//}

//Directory.CreateDirectory("D:\\Projects");
//Directory.CreateDirectory("D:\\Projects\\2023");
//Directory.CreateDirectory("D:\\Projects\\2024");
//Directory.CreateDirectory("D:\\Projects\\2024\\Winter");
//Directory.CreateDirectory("D:\\Projects\\2024\\Summer");
//Console.WriteLine("Directory.Exists(\"D:\\\\Projects\\\\2024\\\\Winter\"): " +
//Directory.Exists("D:\\Projects\\2024\\Winter"));
//Console.WriteLine("Directory.Exists(\"D:\\\\Projects\\\\2024\\\\Spring\"): " +
//Directory.Exists("D:\\Projects\\2024\\Spring"));

//string[] projectsSubDirectories = Directory.GetDirectories("D:\\Projects");

//foreach (string project in projectsSubDirectories)
//{
//    Console.WriteLine(project);
//}

//DateTime projectsCreationTime = Directory.GetCreationTime("D:\\Projects");
//Console.WriteLine("projectsCreationTime: " + projectsCreationTime);
//Directory.SetCreationTime("D:\\Projects", new DateTime(2022, 11, 17, 18, 29, 35));
//Console.WriteLine("projectsCreationTime: " + projectsCreationTime);


//Directory.CreateDirectory("D:\\Docs");
//File.Create("D:\\DOCS\\ABC.pang").Dispose();
//File.Create("D:\\DOCS\\DEF.pdf").Dispose();

//byte[] imageBByteArr = File.ReadAllBytes("D:\\Misc\\B.pang");
//File.WriteAllBytes("D:\\Docs\\ABC.pang", imageBByteArr);


//byte[] pdfCV_3ByteArr = File.ReadAllBytes("D:\\Misc\\CV_3.pdf");
//File.WriteAllBytes("D:\\Docs\\DEF.pdf", pdfCV_3ByteArr);


//Directory.CreateDirectory("D:\\Docs");
//File.Create("D:\\Docs\\ABC.png").Dispose();
//File.Create("D:\\Docs\\DEF.pdf").Dispose();

//byte[] imageBByteArr = File.ReadAllBytes("D:\\Misc\\B.png");
//File.WriteAllBytes("D:\\Docs\\ABC.png", imageBByteArr);

//byte[] pdfCV_3ByteArr = File.ReadAllBytes("D:\\Misc\\CV_3.pdf");
//File.WriteAllBytes("D:\\Docs\\DEF.pdf", pdfCV_3ByteArr);

//File.WriteAllText("D:\\Docs\\Greetings.txt", "\nGood morning \nGood afternoon\nGood evening");
//string greetingsContent = File.ReadAllText("D:\\Docs\\Greetings.txt");
//Console.WriteLine("greetingsContent : " + greetingsContent);

//Console.WriteLine();
//Console.WriteLine("File.Exists(\"D:\\\\Docs\\\\Greetings.txt\"): " + File.Exists("D:\\Docs\\Greetings.txt"));
//Console.WriteLine("File.Exists(\"D:\\\\Docs\\\\Cities.txt\"): " + File.Exists("D:\\Docs\\Cities.txt"));
//Console.WriteLine();

//File.Copy("D:\\Docs\\DEF.pdf", "D:\\Misc\\DEF.pdf");
//File.Move("D:\\Misc\\CV_1.pdf", "D:\\Docs\\CV_1.pdf");
//File.Delete("D:\\Misc\\A.png");

//DateTime imageCCreationTime = File.GetCreationTime("D:\\Misc\\C.png");
//Console.WriteLine("imageCCreationTime : " + imageCCreationTime);

//File.SetCreationTime("D:\\Misc\\C.png", new DateTime(2019, 12, 15, 19, 37, 47));
//Console.WriteLine("File.GetCreationTime(\"D:\\Misc\\C.png\") : " + File.GetCreationTime("D:\\Misc\\C.png"));

//Console.WriteLine("File.GetLastAccessTime(\"D:\\\\Misc\\\\C.png\")" + File.GetLastAccessTime("D:\\Misc\\C.png"));
//File.SetLastAccessTime("D:\\Misc\\C.png", new DateTime(2021, 11, 22, 13, 14, 15));
//Console.WriteLine("File.GetLastAccessTime(\"D:\\\\Misc\\\\C.png\")" + File.GetLastAccessTime("D:\\Misc\\C.png"));
//Console.WriteLine("File.GetLastWriteTime(\"D:\\\\Misc\\\\C.png\")" + File.GetLastWriteTime("D:\\Misc\\C.png"));

//File.SetLastWriteTime("D:\\Misc\\C.png", new DateTime(2022, 5, 10, 9, 20, 24));
//Console.WriteLine("File.GetLastWriteTime(\"D:\\\\Misc\\\\C.png\")" + File.GetLastWriteTime("D:\\Misc\\C.png"));


































//Directory.CreateDirectory("D:\\Docs");
//File.Create("D:\\Docs\\ABC.png").Dispose();
//File.Create("D:\\Docs\\DEF.pdf").Dispose();

//byte[] imageBByteArr = File.ReadAllBytes("D:\\Misc\\B.png");
//File.WriteAllBytes("D:\\Docs\\ABC.png", imageBByteArr);

//byte[] pdfCV_3ByteArr = File.ReadAllBytes("D:\\Misc\\CV_3.pdf");
//File.WriteAllBytes("D:\\Docs\\DEF.pdf", pdfCV_3ByteArr);

//File.WriteAllText("D:\\Docs\\Greetings.txt", "\nGood morning \nGood afternoon\nGood evening");
//string greetingsContent = File.ReadAllText("D:\\Docs\\Greetings.txt");
//Console.WriteLine("greetingsContent : " + greetingsContent);

//Console.WriteLine();
//Console.WriteLine("File.Exists(\"D:\\\\Docs\\\\Greetings.txt\"): " + File.Exists("D:\\Docs\\Greetings.txt"));
//Console.WriteLine("File.Exists(\"D:\\\\Docs\\\\Cities.txt\"): " + File.Exists("D:\\Docs\\Cities.txt"));
//Console.WriteLine();

//File.Copy("D:\\Docs\\DEF.pdf", "D:\\Misc\\DEF.pdf");
//File.Move("D:\\Misc\\CV_1.pdf", "D:\\Docs\\CV_1.pdf");
//File.Delete("D:\\Misc\\A.png");

//DateTime imageCCreationTime = File.GetCreationTime("D:\\Misc\\C.png");
//Console.WriteLine("imageCCreationTime : " + imageCCreationTime);

//File.SetCreationTime("D:\\Misc\\C.png", new DateTime(2019, 12, 15, 19, 37, 47));
//Console.WriteLine("File.GetCreationTime(\"D:\\Misc\\C.png\") : " + File.GetCreationTime("D:\\Misc\\C.png"));

//Console.WriteLine("File.GetLastAccessTime(\"D:\\\\Misc\\\\C.png\")" + File.GetLastAccessTime("D:\\Misc\\C.png"));
//File.SetLastAccessTime("D:\\Misc\\C.png", new DateTime(2021, 11, 22, 13, 14, 15));
//Console.WriteLine("File.GetLastAccessTime(\"D:\\\\Misc\\\\C.png\")" + File.GetLastAccessTime("D:\\Misc\\C.png"));
//Console.WriteLine("File.GetLastWriteTime(\"D:\\\\Misc\\\\C.png\")" + File.GetLastWriteTime("D:\\Misc\\C.png"));

//File.SetLastWriteTime("D:\\Misc\\C.png", new DateTime(2022, 5, 10, 9, 20, 24));
//Console.WriteLine("File.GetLastWriteTime(\"D:\\\\Misc\\\\C.png\")" + File.GetLastWriteTime("D:\\Misc\\C.png"));


//FileStream fileStreamSource = new FileStream("D:\\Misc\\CV_2.pdf", FileMode.Open);
//FileStream fileStreamDestination = new FileStream("D:\\Misc\\Resume.pdf", FileMode.Create);
//fileStreamSource.CopyTo(fileStreamDestination);
//fileStreamDestination.Dispose();

//string directoryName = Path.GetDirectoryName("D:\\Misc\\CV_2.pdf");
//Console.WriteLine("directoryName: " + directoryName);

//string fileName = Path.GetFileName("D:\\Misc\\CV_2.pdf");
//Console.WriteLine("fileName: " + fileName);

//string fileNameWithoutExtension = Path.GetFileNameWithoutExtension("D:\\Misc\\CV_2.pdf");
//Console.WriteLine("fileNameWithoutExtension" + fileNameWithoutExtension);

//string fileExtension = Path.GetExtension("D:\\Misc\\CV_2.pdf");
//Console.WriteLine("fileExtension: " + fileExtension);

//string combinedFullpath = Path.Combine("D:", "MISC", "FayoumCourse7.xlsx");
//Console.WriteLine(combinedFullpath);




//Car car1 = new Car();

//car1.Color = "Silver";
//Console.WriteLine("car1.Color: " + car1.Color);

//car1.Model = "Tornado";
//Console.WriteLine("car1.Model: " + car1.Model);

//car1.Length = 2.5;
//Console.WriteLine("car1.Length: " + car1.Length);

//car1.Width = 1.75;
//Console.WriteLine("car1.Width: " + car1.Width);

//car1.Height = 1.5;
//Console.WriteLine("car1.Height: " + car1.Height);


//Car car2 = new Car("Bright Rays", "Blue", 2.35, 1.65, 1.45);

//car2.ShowSpecifications("full");

//Truck truck1 = new Truck("Fox", "white", 6, 2.5, 2, 6);
//Console.WriteLine(truck1.ShowSpefication("Full"));
//Console.WriteLine("\ntrack1:  " + truck1.ToString());




//ProductDescription s1 = new ProductDescription()
//{
//    Name = "ABC",
//    Size = 7,
//    Color = "Blue"
//};

//s1.showProductDescription();


//Customer customer = new Customer()
//{
//    Id = 1,
//    Name = "Sunset Trade",
//    Email = "ziadselim@gmail.com",
//    Address = "17 Alzohoor"
//};
//Console.WriteLine(customer);


//string iti = "Information Technology Institute";
//iti.WriteToConsoleInParentheses();

//decimal salary = 12500.75m;
//Console.WriteLine("\nToEyptianCurrency(): " + salary.ToEyptianCurrency());
//Console.WriteLine("\nToBritishCurrency(): " + salary.ToBritishCurrency());


//DateTime applicant1BirthDate = new DateTime(2008, 7, 15);
//Console.WriteLine("\nIsAllowedHiringAge(): " + applicant1BirthDate.IsAllowedHiringAge());


//DateTime applicant2BirthDate = new DateTime(2006, 4, 20);
//Console.WriteLine("\nIsAllowedHiringAge(): " + applicant2BirthDate.IsAllowedHiringAge());

//Nullable<double> x;
//x = null;

//double? y;
//y = null;

//double? SumTwoNumbers(Nullable<double> firstNo, double? secondNo)
//{
//    if (firstNo == null) firstNo = 0;
//	if (secondNo == null) secondNo = 0;
//    return firstNo + secondNo;  
//}
//SumTwoNumbers(null, 1500);

//decimal? salary = 12000;
//decimal? bonus = null;

//if (bonus == null)
//{
//    salary += 1000;
//}
//else
//{
//    salary += bonus;
//}
//Console.WriteLine("salary (using if): " + salary);

//salary += bonus ?? 1000;
//Console.WriteLine("salary (using ??): " + salary);







































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































