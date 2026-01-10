using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsexample1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //if you want to access the class outside you need to create the object for that class.
            // Syntax: classname objectname = new classname();
            SipDashboard objectname = new SipDashboard();
            //objectname is used to call the method and syntax is objectname.methodname();
            int result1 = objectname.DisplayEmployeeNumber();
            Console.WriteLine(result1);
            string result2 = objectname.DisplayName();
            Console.WriteLine(result2);
            objectname.excutesiplogic();

            //For line by line exceution FN+F10.
            //For Going Inside method use FN+F11.
            //========calling parametrized(with parameters) method===========
            //calling paramerized string method and storing the string return value into one variable.
            //if method is returning string value we need to store that result  in the string variable
            //if method is returning int value we need to store that result in the int variable
            //if method is returning double value we need to store that result in the double variable
            //if method is returning bool value we need to store that result in the bool variable.
            //except void if method is returning any datatype we need to store that result in that variable.
            //**********To call the methods inside class we will use (objectname.methodname(parmaters);
            string stringResult = objectname.caluclateFullname("sachin", "Tendulkar");
            Console.WriteLine(stringResult);//to print the values in command prompt purpose we used writeline() method
            int intResult = objectname.AddingTwoNumbers(10, 20);
            Console.WriteLine(intResult);
            double doubleResult = objectname.AddingDecimalvalues(10.1, 10.2);
            Console.WriteLine(doubleResult);
            bool boolResult = objectname.IsValideData(11, 9);
            Console.WriteLine(boolResult);

        }
    }
}
