using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class Car
    {
        #region Attributes 

        private int id ; // 4 byte
        private string ? model; // 4 byte 
        private double speed; // 8 byte 


        #endregion



        #region ctor


        //empty paramter less constructor 
        // auto generated 

        public Car()
        {

        }


        //user defined ctor 
        public Car(int id , string model , double speed )
        {
            this.id = id;
            this.model = model;
            this.speed = speed;
            Console.WriteLine("1s constructor");

        }


        public Car(int id, string model )  : this (id , model , 250 )
        {
            //this.id = id;
            //this.model = model;
            //this.speed = 250;
            Console.WriteLine("2s constructor");

        }

        public Car(int id) : this (id , "audi" )
        {
            //this.id = id;
            //this.model = "audi"; 
            //this.speed = 190;
            Console.WriteLine("3s constructor");

        }




        #endregion


        #region property 


        public int Id 
        {
            get { return id; }
            set { id = value; } 
        }

        public string Model
        {
            get { return model; }
            set { model = value; }
        }
        


        public double Speed
        {
            get { return speed; }
            set { speed = value; } 
        }



        #endregion





        #region methods 



        public override string ToString()
        {
            return $"id= {id} \n model = {model} \n  speed = {speed} "; 
        }


        #endregion 












    }
}
