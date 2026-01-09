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


        }
    }
}
