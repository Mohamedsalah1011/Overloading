using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_03_oop.Rectangle
{
    internal class Rectangle
    {
        #region Q2) Create a class named Rectangle with the following constructor
        public int width;
        public int height;


        public Rectangle()
        {
            int width = 0;
            int height = 0;
        }

        public Rectangle(int w, int h)
        {
            width = w;
            height = h;
        }

        public Rectangle(int value)
        {
            width = value;
            height = value;
        } 
        #endregion

    }
}
