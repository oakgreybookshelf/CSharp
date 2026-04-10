using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter a number:");
        int one = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter another number:");
        int two = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(one);
        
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
