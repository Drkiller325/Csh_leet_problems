namespace Leet_problems;

public class EasyProblems
{
    public bool IsPalindrome(int x)
    {
        if (x < 0) return false;
        var reversed = 0;
        var originalX = x;
        while (x > 0)
        {
            var digit = x % 10;
            reversed = reversed * 10 + digit;
            x /= 10;
        }
        return originalX == reversed;
    }

    public bool IsPalindrome2(int x)
    {
        if (x < 0) return false;
        var s = $"{x}";
        var reversed = s.ToCharArray();
        Array.Reverse(reversed);
        String reversedString = new string(reversed);
        Console.WriteLine(reversedString);
        Console.WriteLine(s);
        return s.Equals(reversedString);
    }

    public int RomanToInt(string s)
    {
        var result = 0;
        var chararr = s.ToCharArray();
        var roman = new Dictionary<char, int>();
        roman['I'] = 1;
        roman['V'] = 5;
        roman['X'] = 10;
        roman['L'] = 50;
        roman['C'] = 100;
        roman['D'] = 500;
        roman['M'] = 1000;
        for (int i = s.Length - 1; i >= 0; i--)
        {
            if (i == s.Length - 1)
            {
                result += roman[chararr[i]];
            }
            var current = roman[chararr[i]];
            var next = i - 1;
            if (next < 0) break;
            else
            {
                next = roman[chararr[next]];
            }
            
            if (next >= current)
            {
                result += next;
            }
            else if (next < current)
            {
                result -= next;
            }
            
        }
        
        return result;

    }
}