using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Common
{
    internal class TypeB : TypeA 
    {


        public TypeB()
        {
            // TypeA typeA = new TypeA();

            //// typeA.A = 1;
            // typeA.B = 1;
            // typeA.C = 1;
            // //typeA.X = 1; private protected without inhert is private 
            // //typeA.Y = 1; protected without inhert is private
            // typeA.Z = 1;  // protected internal without inhert is internal 




            //A = 10; // invalid ont inhert private 
            B = 20;  // valid internal 
            C = 30; // valid public 



            X = 40; // VALID private protected
            Y = 50; // valid protected 
            Z = 60; // valid internal protected 




        }
    }
}
