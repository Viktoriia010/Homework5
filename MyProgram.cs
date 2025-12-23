using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework5;

internal class MyProgram
{
    public string Text { get; set; }
    public int ReplaceCount { get; private set; }

    public MyProgram(string t)
    {
        Text = t;
    }
    public void ReplaceInText(string word)
    {
        string newWord = new string('*', word.Length);
        int count = 0;
        int index = 0;
        while ((index = Text.IndexOf(word, index)) != -1)
        {
            count++;
            index += word.Length;
        }

        ReplaceCount = count;
        Text = Text.Replace(word, newWord);
    }
}
