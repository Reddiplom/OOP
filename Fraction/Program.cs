using System;
class Fraction
{
    private int wholepart;
    private int numerator;
    private int denominator;
    public int Numerator // get set свойство числитель
    {
        get { return numerator; }
        set { numerator = value; }
    }
    public int Denominator // get set свойство знаменатель
    {
        get { return denominator; }
        set
        {
            if (value == 0) throw new Exception("Знаменатель не может быть равен нулю");
            denominator = value;

        }
    }
    public int Remains // расчетное свойство остатока
    {
        get { return numerator % denominator; }
    }
    public int WholePart // get set свойство целая часть (вводимая)
    {
        get { return wholepart; }
        set { wholepart = value; }
    }
    // Конструкторы
    public Fraction(int WholePart, int Numerator, int Denominator)
    {
        wholepart = WholePart;
        numerator = Numerator;
        denominator = Denominator;
        if (Numerator > Denominator) { wholepart += numerator / denominator; numerator = Remains; }
    }
    public Fraction(int Numerator, int Denominator) : this(0, Numerator, Denominator) { }
    public Fraction(int Numerator) : this(Numerator, 1) { }
    public Fraction() : this(0, 1) { }
    public override string ToString()
    {
        if (numerator == 0) return wholepart.ToString();
        if (WholePart != 0) { return $"{WholePart}({Numerator}/{Denominator})"; }
        //if (Numerator > Denominator){return $"{WholePart}({Remains}/{Denominator})";}
        return $"{Numerator}/{Denominator}";

    }
    // Operators 
    public static Fraction operator +(Fraction f1, Fraction f2)
    {
        int CommonDenominator = f1.denominator * f2.denominator;
        int NewNumerator = f1.numerator * f2.denominator + f2.numerator * f1.denominator;
        int NewWholePart = f1.wholepart + f2.wholepart;
        if (NewNumerator > CommonDenominator)
        {
            NewWholePart += NewNumerator / CommonDenominator;
            NewNumerator = NewNumerator % CommonDenominator;
        }
        Fraction result = new Fraction(NewWholePart, NewNumerator, CommonDenominator);
        result.Simplify();
        if (NewWholePart == 0) return new Fraction(NewNumerator, CommonDenominator);
        return new Fraction(NewWholePart, NewNumerator, CommonDenominator);

    }
    public static Fraction operator -(Fraction f1, Fraction f2)
    {
        int CommonDenominator = f1.denominator * f2.denominator;
        int NewNumerator = (f1.numerator + f1.denominator * f1.wholepart) * f2.denominator - (f2.numerator + f2.denominator * f2.wholepart) * f1.denominator;
        int NewWholePart = 0;
        if (NewNumerator > CommonDenominator)
        {
            NewWholePart = NewNumerator / CommonDenominator;
            NewNumerator = NewNumerator % CommonDenominator;
        }
        Fraction result = new Fraction(NewWholePart, NewNumerator, CommonDenominator);
        result.Simplify();
        if (NewWholePart == 0) return new Fraction(NewNumerator, CommonDenominator);
        return new Fraction(NewWholePart, NewNumerator, CommonDenominator);
    }
    public static Fraction operator *(Fraction f1, Fraction f2)
    {
        int NewNumerator = (f1.numerator + f1.denominator * f1.wholepart) * (f2.numerator + f2.denominator * f2.wholepart);
        int CommonDenominator = f1.denominator * f2.denominator;
        int NewWholePart = 0;
        if (NewNumerator > CommonDenominator)
        {
            NewWholePart = NewNumerator / CommonDenominator;
            NewNumerator = NewNumerator % CommonDenominator;
        }
        Fraction result = new


Fraction(NewWholePart, NewNumerator, CommonDenominator);
        result.Simplify();
        if (NewWholePart == 0) return new Fraction(NewNumerator, CommonDenominator);
        return new Fraction(NewWholePart, NewNumerator, CommonDenominator);

    }
    // Деление 
    public static Fraction operator /(Fraction f1, Fraction f2)
    {
        int NewNumerator = (f1.numerator + f1.denominator * f1.wholepart) * f2.denominator;
        int CommonDenominator = f1.denominator * (f2.numerator + f2.denominator * f2.wholepart);
        int NewWholePart = 0;
        if (NewNumerator > CommonDenominator)
        {
            NewWholePart = NewNumerator / CommonDenominator;
            NewNumerator = NewNumerator % CommonDenominator;
        }
        Fraction result = new Fraction(NewWholePart, NewNumerator, CommonDenominator);
        result.Simplify();
        if (NewWholePart == 0) return new Fraction(NewNumerator, CommonDenominator);
        return new Fraction(NewWholePart, NewNumerator, CommonDenominator);

    }
    public static bool operator ==(Fraction f1, Fraction f2)
    {
        if (ReferenceEquals(f1, f2)) return true;
        //if (f1 is null || f2 is null) return false;
        return f1.numerator / f1.denominator == f2.numerator / f2.denominator && f1.wholepart == f2.wholepart;
    }
    public static bool operator !=(Fraction f1, Fraction f2) => !(f1 == f2);
    public override bool Equals(object obj) => obj is Fraction other && this == other;
    public override int GetHashCode() => HashCode.Combine(wholepart, numerator, denominator);
    public static bool operator >(Fraction f1, Fraction f2) => ((f1.numerator + f1.wholepart * f1.denominator) * f2.denominator - (f2.numerator + f2.wholepart * f2.denominator) * f1.denominator) > 0;
    public static bool operator <(Fraction f1, Fraction f2) => ((f1.numerator + f1.wholepart * f1.denominator) * f2.denominator - (f2.numerator + f2.wholepart * f2.denominator) * f1.denominator) < 0;
    public static bool operator <=(Fraction f1, Fraction f2) => !(f1 > f2);
    public static bool operator >=(Fraction f1, Fraction f2) => !(f1 < f2);
    public static int GCD(int a, int b) // Ищем НОД 
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }
    public void Simplify()
    {
        int gcd = GCD(numerator, denominator);
        numerator /= gcd;
        denominator /= gcd;
    }

}

class Programm
{
    static void Main()
    {
        Fraction f1 = new Fraction(13, 5);
        Fraction f2 = new Fraction(3, 3, 6);
        Fraction f3 = f1 / f2;
        Console.WriteLine(f1 < f2);
    }
}