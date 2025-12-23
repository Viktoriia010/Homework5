using System.Transactions;

namespace Homework5;

internal class Program
{
    static void Main(string[] args)
    {
        MyProgram str1 = new MyProgram("To be, or not to be, that is the question,\r\nWhether 'tis nobler in the mind to suffer\r\nThe slings and arrows of outrageous fortune,\r\nOr to take arms against a sea of troubles,\r\nAnd by opposing end them? To die: to sleep;\r\nNo more; and by a sleep to say we end\r\nThe heart-ache and the thousand natural shocks\r\nThat flesh is heir to, 'tis a consummation\r\nDevoutly to be wish'd. To die, to sleep");
        Console.Write("Enter the word: ");
        string w = Console.ReadLine();
        str1.ReplaceInText(w);
        Console.WriteLine(str1.Text);
        Console.WriteLine($"{str1.ReplaceCount} change of word: {w}");
    }
}
