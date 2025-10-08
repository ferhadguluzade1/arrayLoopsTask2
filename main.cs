using System;

class Program
{
    static void Main()
    {
        Console.Write("eded daxil edin: ");
        float deyisen = float.Parse(Console.ReadLine());
        int quvvet = 0;
        bool tapildi = false;

        while (Math.Pow(2, quvvet) <= deyisen)
        {
            if (Math.Pow(2, quvvet) == deyisen)
            {
                tapildi = true;
                break;
            }
            quvvet++;
        }

        if (tapildi)
        {
            Console.WriteLine(quvvet + " 2-nin quvvetidir");
        }
        else
        {
            Console.WriteLine(deyisen + " 2-nin quvveti deyil");
        }
    }
}
