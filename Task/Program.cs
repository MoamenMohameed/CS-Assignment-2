namespace Task
{
    class Program
    {
        static void Main(string[] args)
        {
        //Q1: What will this print and explain what happens? 
            double d = 9.99; 
            int xx = (int)d; 
            Console.WriteLine(xx); 
            // This Will Print 9 and lose percision cuz we made casting from double to int and double store 8 bit but int store 4 bit

        //This code doesn’t compile. Fix it with the smallest change? 
           int n = 5; 
           double d2 = n / 2.0; 
           Console.WriteLine(d2);

        //Q3: You read a number from user input .. Write the correct line to get age as int. 
             // int age = int.Parse(Console.ReadLine());

        //Q4: What happens here and why?   
            string s = "12a"; 
            // int x = int.Parse(s); 
            // Console.WriteLine(x); 
           // it Will Throw FormatException cuz input was not in a correct format

         // Q5: Complete the code from the previous question so it print Invalid if conversion into int  fails, otherwise prints the number
          bool z = int.TryParse(s, out int y);
          Console.WriteLine(z ? $"{y}": "Invalid");
 

        // Q6: What will this print and explain why ? 
            object o = 10; 
            int a = (int)o; 
            Console.WriteLine(a + 1);   
            // it will print 11 cuz we change type explicit from object to int 

        //Q7: What will this print and explain why and if there is a  problem handle it ? 
            object oo = 10; 
            long x = (long)(int)o; 
            Console.WriteLine(x);
            // it will Throw Error IvalidCastException cuz o is store in object as boxed int so can cast it to long directly so we need to cast to int then cast to long
        
       // Q8: Fix this to avoid exceptions and print -1 if conversion isn’t possible? 
            object o0 = 10; 
            long x0 ;
            try {
                x0 = Convert.ToInt64(o0);
            }
            catch {
                x0 = -1;
            }
            
        //Q9: What will this print and explain why ? 
            string? name = null; 
            Console.WriteLine(name?.Length);
            // no thing will print cuz name i empty dont have any value 

        //Q10: What will this print and explain the process? 
            string? name2 = null; 
            int length = name2?.Length ?? 0 ;
            // it will print length if name2 has value but i dont it will replace value by 0 

        //Q11: What’s wrong with this “safe” code and how can we solve it ? 
            // string? ss = null; 
            // int x1 = int.Parse(ss ?? "0"); 
            // Console.WriteLine(x1); 
            // the wrong if ss store invalid datatype so make it more safe by using tryPparse
            string? ss = null; 
            int x1;
            int.TryParse(ss,out x1); 
            Console.WriteLine(x1); 


        //Q12: What happens here and if there is a problem, handle it  
            //string? s = null; 
            //Console.WriteLine(s.Length??0);
            // the problem is ! dont gave a waring and s is null so it print NullReferenceException

         
        //Q13: What will this print? 
            //string? s = null; 
            //int x = Convert.ToInt32(s); 
            //Console.WriteLine(x); 
           // it will print 0 

        //Q14: Compare results and explain each result : 
            //string? s = null; 
 
            // A 
            // int a = int.Parse(s); 
            // result will be error cuz parse not accept null ArgumentNullException
 
            // B 
            //int b = Convert.ToInt32(s); 
            //Console.WriteLine(b); 
            // it will print 0 and i value not number it will throw error FromatException

        //Q15: Complete the line to print "Guest" when user is null, otherwise print the user name in uppercase: 
 
            string? user = null; 
            Console.WriteLine(user ?? "guest".ToUpper());


            
        }
    }
}