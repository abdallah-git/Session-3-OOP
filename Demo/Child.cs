using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class Child : Parent
    {
        #region property 

        public int Z { get; set; }

        #endregion


        #region constructor 

        public Child(int x , int y , int z ) : base (x,y)
        {
            Z = z; 
        }

        #endregion






        #region methods 


        public new  int product()
        {
            return X * Y * Z; 
        }


        public override void myfunc()
        {
            Console.WriteLine("iam child ");
        }


        public override string ToString()
        {
            return $"x= {X} , y={Y}  , z = {Z} ";
        }




        #endregion


    }
}
