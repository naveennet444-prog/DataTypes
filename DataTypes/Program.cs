using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTypes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Datatypes are int,float,double,char,string,boolean etc...
            //datatypes indicates what type of to store in the variables
            //before variablename datatype should be required.
            //syntax : DataType variablename;

            int a; //int variables declaration,it will accept integers only like 1,2.....(DataType variablename)
            float b; //float variables declaration,it will accept float values only like 1.2f.(DataType variablename)
            string c; //string variables declaration,it will accept group of characters only like "abc".(DataType variablename)
            char d; //char variables declaration,it will accepts single character only like 'a'.(DataType variablename)
            bool e; //bool variables declaration,it will accept true or false only.(DataType variablename)

            a = 100;
            b = 1.2f;
            c = "Hi";
            d = '4';
            e = true;

            Console.WriteLine(a);
            Console.WriteLine(b);   
            Console.WriteLine(c);
            Console.WriteLine(d);
            Console.WriteLine(e);
            Console.ReadLine();

        }
    }
}
