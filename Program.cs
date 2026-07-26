using System.Diagnostics;
using System.Drawing;
using System.Runtime.Intrinsics.X86;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace assignment02
{
    internal class Program
    {


        #region Q3
        //3 - Write a method called PrintWelcomeMessage that takes no parameters and prints
        //"Welcome to the Library!".Call it from Main.
        //static void PrintWelcomeMessage()
        //{
        //    Console.WriteLine("Welcome to the Library!");
        //}

        #endregion

        #region Q4
        //static void PrintBookTitle(string title)
        //{
        //    Console.WriteLine("Book title: " + title);
        //}

        #endregion

        #region Q5
        //static void AddBonusPages(int pages)
        //{
        //    pages += 50;
        //}
        #endregion

        #region Q6
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }
        #endregion

        #region Q7
        //static void AddBonusPagesByRef(ref int pages)
        //{
        //    pages += 50;
        //}
        #endregion

        #region Q8
        //static void ReplaceArray(ref double[] prices)
        //{
        //    prices = new double[] { 10.0, 12.5, 15.0 };
        //}
        #endregion

        #region
        #endregion

        #region
        #endregion

        static void Main(string[] args)
        {
            #region Q1
            ////-Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print
            ////the second price(index 1).
            //double[] prices ={ 25.5, 40.0, 33.75 };
            //Console.WriteLine(prices[1]);
            #endregion


            #region Q2
            //2 - Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
            //shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.
            //int[,] shelfCopies =
            //{
            //    {3,5 }, {1,4}
            //};
            //Console.WriteLine(shelfCopies[1,0]);

            #endregion

            #region Q3
            //3 - Write a method called PrintWelcomeMessage that takes no parameters and prints
            //"Welcome to the Library!".Call it from Main.

            //PrintWelcomeMessage();

            #endregion

            #region Q4
            //4 - Write a method PrintBookTitle(string title) that prints "Book title: " + title.Call it with
            //"Clean Code".
            //PrintBookTitle("Clean Code");
            #endregion

            #region Q5
            //5 - Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
            //int pages = 400; and print pages afterward. What do you expect to see, and why?
            //int pages = 400;
            //AddBonusPages(pages);
            //Console.WriteLine($"Pages Afterwared: {pages}");


            #endregion

            #region Q6
            //6 - Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0].Call it
            //with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to
            //see, and why?
            //double[] prices = { 25.5, 40.0 };
            //ApplyDiscount(prices);
            //Console.WriteLine(prices[0]);
            //why? it changes the original value bcuz it passes a copy of reference to the data in the heap
            #endregion

            #region Q7
            //7 - Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
            //Call it and print pages afterward. How is the result different from question 5 ?
            //int pages = 400;
            //AddBonusPagesByRef(ref pages);
            //Console.WriteLine($"Pages Afterwared: {pages}");
            // it changes the original variable 
            #endregion

            #region Q8
            //8 - Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
            //new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length
            //afterward.
            //double[] prices = { 25.5, 40.0 };
            //ReplaceArray(ref prices);
            //Console.WriteLine(prices.Length);
            #endregion


            //String Questions:
            #region Q1 string
            //1 - Declare string title = "clean code";. Call title.ToUpper() and store it in a new variable upperTitle.
            //Print both title and upperTitle to show that title did not change.
            //string title = "clean code";
            //string upperTitle = title.ToUpper();
            //Console.WriteLine($"title: {title}");
            //Console.WriteLine($"upperTitle: {upperTitle}");

            #endregion

            #region Q2 string
            //2 - Declare two separate string variables, both set to the literal
            //"Clean Code".Use ReferenceEquals() to check if they point to the same object in memory.
            //string s1 = "Clean Code";
            //string s2 = "Clean Code";
            //Console.WriteLine(object.ReferenceEquals(s1,s2));

            #endregion

            #region Q3 string
            //3 - Create a StringBuilder, Append() the text "Book List", then Append() " - Updated" onto the same object.
            //Print the final result.
            //StringBuilder sb = new StringBuilder();
            //sb.Append("Book List");
            //sb.Append(" - Updated");
            //Console.WriteLine(sb);


            #endregion

            #region Q4 string
            //4 - Using the StringBuilder from the question above, use Replace() to change "Book List" into "Library".
            //Print the result.

            //StringBuilder sb = new StringBuilder();
            //sb.Append("Book List");
            //sb.Append(" - Updated");
            //sb.Replace("Book List", "Library");
            //Console.WriteLine(sb);

            #endregion

            #region Q5 string
            //5 - Given string title = "Clean Code"; and int pages = 464;, build the sentence "Book: Clean Code,
            //Pages: 464" using the + operator.

            //string title = "Clean Code";
            //int pages = 464;
            //Console.WriteLine("Book:" + title +"Pages:" + pages);
            #endregion

            #region Q6 string
            //6 - Build the same sentence as above, but using string interpolation ($"...").
            //string title = "Clean Code";
            //int pages = 464;
            //Console.WriteLine($"Book: {title}, Pages: {pages}");
            #endregion

            #region Q7 string
            //7 - Build the same sentence again, but using string.Format().
            //string title = "Clean Code";
            //int pages = 464;
            //Console.WriteLine(string.Format("Book:{0}, Pages: {1}", title, pages));

            #endregion

        }
    }
}
