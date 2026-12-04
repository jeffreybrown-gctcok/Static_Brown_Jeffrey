using System;
using System.Collections.Generic;
using System.Text;

namespace Static_Brown_Jeffrey
{
     static class Calculate
    {
        //public float named result
        public static float result;
       
        //constructor that initializes at zero
         static Calculate()
        {
            result = 0.0f; 
        }
        //Add methods
        public static int Add(int x, int y)
        {
            return x + y;
        }
        public static float Add(float x, float y)
        {
            return x + y;
        }
        public static int Subtract(int x, int y)
        {
            return (x - y);
        }
        public static float Subtract(float x, float y)
        {
            return (x - y);
        }
        //multiply methods
        public static int Multiply(int x, int y)
        {
            return (x * y);
        }
        public static float Multiply(float x, float y)
        {
            return (x * y);
        }
        //Divide methods
        public static int Divide(int x, int y)
        {
            return (x / y);
        }
        public static float Divide(float x, float y)
        {
            return (x / y);
        }
    }
}
