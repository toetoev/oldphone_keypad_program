using System.Text;

public class Phone
{
    public static string OldPhonePad(string input)
    {
        StringBuilder output = new StringBuilder();
        int count = 0;
        char lastKey = '\0';
        Dictionary<char, string> keyPad = new Dictionary<char, string>()
        {
            {'2', "ABC"},
            {'3', "DEF"},
            {'4', "GHI"},
            {'5', "JKL"},
            {'6', "MNO"},
            {'7', "PQRS"},
            {'8', "TUV"},
            {'9', "WXYZ"}
        };

        if (string.IsNullOrEmpty(input))
            return string.Empty;

        if (input.EndsWith('#'))
            input = input.Remove(input.Length - 1, 1);

        foreach (char eachKey in input)
        {
            if (eachKey == '*')
            {
                lastKey = '\0';
                count = 0;
            }
            else if (eachKey == ' ')
            {
                if (lastKey != '\0')
                {
                    output.Append(GetCharacter(keyPad, lastKey, count));
                    lastKey = '\0';
                    count = 0;
                }
            }
            else if (keyPad.ContainsKey(eachKey))
            {
                if (eachKey == lastKey)
                {
                    count++;
                }
                else
                {
                    if (lastKey != '\0')
                        output.Append(GetCharacter(keyPad, lastKey, count));

                    lastKey = eachKey;
                    count = 1;
                }
            }
        }

        if (lastKey != '\0')
            output.Append(GetCharacter(keyPad, lastKey, count));

        return output.ToString();
    }

    public static char GetCharacter(Dictionary<char, string> keyPads, char key, int count)
    {
        string letters = keyPads[key];
        int index = (count - 1) % letters.Length;
        return letters[index];
    }
}