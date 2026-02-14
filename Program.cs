using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
class Program
{
    static void Verification(){
    Console.Write("Wie alt sind Sie ? : ");
        string input = Console.ReadLine();
        int num;
        if(int.TryParse(input, out num)){
            if(num >= 18){
                Console.WriteLine("Sie dürfen rein.");
            }
            else{
               Console.WriteLine("Sie dürfen nicht rein."); 
            }
        }
        else{
            Console.WriteLine("Wir brauchen ihren Alt.");
        }
}
static void BMI(){
    Console.Write("wie groß sind Sie in (Meter) :  ");
    string MeterString = Console.ReadLine();
    MeterString = MeterString.Replace(",",".");
    double Meterdouble = double.Parse(MeterString, CultureInfo.InvariantCulture);
    Console.Write("Wie hoch ist Ihren Gewicht : ");
    string KgString = Console.ReadLine();
    int KgInt = Convert.ToInt32(KgString);
    double BMI =  KgInt / (Meterdouble * Meterdouble); 
    Console.Write($"Ihre aktuelen BMI ist : {BMI:F2}");

}
    static void Main()
    {
       Verification();
       BMI();
    }
}



