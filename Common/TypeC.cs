using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    internal class TypeC : TypeB 
    {

        public TypeC()
        {
            B = 1;
            C = 2;


            X = 3;
            Y = 4;
            Z = 5; 
        }


        public void test ()
        {
            TypeB typeB = new TypeB();


            typeB.B = 1;
            typeB.C = 2;
            typeB.Z = 3; 
                 
        }




    }
}
