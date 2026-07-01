    public class FizzBuzzCalculator{

        public static string fizzBuzz(int number)
        {
            if (number % 3 != 0 && number % 5 != 0)
            {
                return number.ToString();
            }
            string str="";
            if (number % 3 == 0)
            {
                str="Fizz";
            }
            if (number % 5 == 0)
            {
                str+="Buzz";
            }
            return str;
        }

        public static string ContainsFizzBuzz(string str)
        {
            if (str.Length > 3)
            {
                return str;
            }
            string result= "";
            foreach(char c in str)
            {
                if (c == '3')
                {
                    result = "Fizz";
                    break;
                }
            }

            foreach(char c in str)
            {
                if (c == '5')
                {
                    result += "Buzz";
                    break;
                }
            }
            return result == "" ? str : result;
        }

        public static string fizzBuzz2(int number)
        {
            string str = fizzBuzz(number);
            return ContainsFizzBuzz(str);
        }

        public static void fizzBuzz3()
        {
            for(int i = 1; i < 101; i++)
            {
                Console.WriteLine(i +" => " + fizzBuzz2(i));
            }
        }

        /*public static void Main()
        {
            fizzBuzz3();
        }*/
    }