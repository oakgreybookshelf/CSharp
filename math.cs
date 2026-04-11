using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter a number:");
                String lineOne = Console.ReadLine();
        int one = 0;
        bool pass = false;
        try {
            if(int.TryParse(lineOne, out int value)) {
                one = Int32.Parse(lineOne);
                pass = true;
            } else {
                throw new NonIntegerException("You must enter an integer");
            }
            one = Int32.Parse(lineOne);
            pass = true;
        } 
        catch (NonIntegerException nie) {
            Console.WriteLine(nie);
            pass = false;
        }
        
        Console.WriteLine("Enter another number:");
        String lineTwo = Console.ReadLine();
        int two = 0;
        bool pass2 = false;
        try {
            two = Int32.Parse(lineTwo);
            pass2 = true;
        } 
        catch (FormatException) {
            Console.WriteLine(lineTwo + " is not an integer");
            pass2 = false;
        }

        if (pass == true && pass2 == true) {
            Addition addition = new Addition();
            int addOutput = addition.add(one,two);
            Console.WriteLine ("Adding " + one + " + " + two + " = " + addOutput);
            
            Multiplication multiplication = new Multiplication();
            int multOutput = multiplication.multiply(one,two);
            Console.WriteLine ("Multiplying " + one + " * " + two + " = " + multOutput);
            
            Exponent exponent = new Exponent();
            int raiseOutput = exponent.raise(one,two);
            Console.WriteLine ("Raising " + one + " by the power of " + two + " = " + raiseOutput);
        }
    }
}


class NonIntegerException : FormatException
{
    public NonIntegerException(string message) : base(message) { }
}


public class Addition {
    public int add(int one, int two) {
        int total = one + two;
        return total;
    }
}


public class Multiplication {
    public int multiply(int one, int two) {
        int firstone = one;
        for (int i = 0; i < two - 1; i++) {
            one += firstone;
        }
        return one;
    }
}

public class Exponent {
    public int raise(int one, int two) {
        int firstone = one;
        for (int i = 1; i < two; i++) {
            one *= firstone;
        }
        return one;
    }
}
