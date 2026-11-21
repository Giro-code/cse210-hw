using System;
using System.Collections.Generic;

public class Scripture
{
    private Reference _reference;
    private List<Word> _words;
    private Random _random = new Random();

    public Scripture(Reference reference, string text)
    {
        _reference = reference;
        _words = new List<Word>();

        foreach (string part in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            _words.Add(new Word(part));
    }

    public void HideRandomWords(int numberToHide)
    {
        List<Word> visible = new List<Word>();
        foreach (Word word in _words)
        {
            if (!word.IsHidden())
                visible.Add(word);
        }

        for (int i = 0; i < numberToHide && visible.Count > 0; i++)
        {
            int index = _random.Next(visible.Count);
            visible[index].Hide();
            visible.RemoveAt(index);
        }
    }

    public string GetDisplayText()
    {
        string text = _reference.GetDisplayText() + "\n";
        foreach (Word word in _words)
            text += word.GetDisplayText() + " ";
        return text.TrimEnd();
    }

    public bool IsCompletelyHidden()
    {
        foreach (Word word in _words)
        {
            if (!word.IsHidden())
                return false;
        }
        return true;
    }
}
