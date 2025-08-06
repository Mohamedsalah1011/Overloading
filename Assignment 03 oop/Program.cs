namespace Assignment_03_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 3-Define All Required Constructors to Produce this output
            Duration D1 = new Duration(1, 10, 15);
            Console.WriteLine(D1.ToString());

            Duration D2 = new Duration(7800);
            Console.WriteLine(D2.ToString());

            Duration D3 = new Duration(666);
            Console.WriteLine(D3.ToString());

            #endregion

            Console.WriteLine("--------------------------------------------");


            #region 4-Implement All required Operators overloading to enable this Code

            Duration d1 = new Duration(1, 10, 15);
            Duration d2 = new Duration(7800);
            Duration d3 = d1 + d2;
            Console.WriteLine(D3.ToString());

            d3 = d1 + 7800;
            d3 = 666 + d3;

            d3 = ++d1;
            d3 = --d2;

            //d1 = d1 - d2;    // cominted couse datetime

            if (d1 > d2)
                Console.WriteLine("D1 is bigger");
            else
            {
                Console.WriteLine("D2 id bigger");
            }

            if (d1 <= d2)
                Console.WriteLine("D1 is less thin or equal to D2");
            else
            {
                Console.WriteLine("D1 is bigger");
            }

            if (d1)
                Console.WriteLine($"{d1}");

            DateTime dt = (DateTime)d1;
            Console.WriteLine(dt.ToString("HH:mm:ss"));
            #endregion
        }
    }
}
