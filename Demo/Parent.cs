using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class Parent
    {

        #region property
        public int X { get; set; }
        public int Y { get; set; }
        #endregion



        #region constructor 


        public Parent(int x, int y)
        {
            X = x;
            Y = y;
        }

        #endregion





        #region methods 

        public int product()
        {
            return X * Y;
        }





        public  override string ToString()
        {
            return $"x= {X} , y={Y} ";
        }






        public virtual void myfunc()
        {
            Console.WriteLine("iam parent ");
        }

        #endregion 




    }
}
