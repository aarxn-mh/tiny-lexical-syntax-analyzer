using System.Collections.Generic;

internal class TokenLexico { public string Nombre, Lexema; }

internal class AnalizadorLexico
{
    static readonly HashSet<string> reservadas = new HashSet<string>
        { "if","then","else","end","repeat","until","read","write" };

    static readonly Dictionary<char, string> simbolos = new Dictionary<char, string>
    {
        {'+',"SUMA"},{'-',"RESTA"},{'*',"MULTIPLICACION"},{'/',"DIVISION"},
        {'=',"IGUAL"},{'<',"MENOR_QUE"},{'>',"MAYOR_QUE"},
        {'(',"PAR_IZQUIERDO"},{')',"PAR_DERECHO"},{';',"PUNTO_Y_COMA"}
    };

    public List<TokenLexico> Clasificar(string src)
    {
        var tokens = new List<TokenLexico>();
        int i = 0;
        while (i < src.Length)
        {
            char c = src[i];
            if (char.IsWhiteSpace(c)) { i++; continue; }

            if (char.IsLetter(c))
            {
                int j = i;
                while (j < src.Length && char.IsLetter(src[j])) j++;
                string w = src.Substring(i, j - i);
                tokens.Add(new TokenLexico
                {
                    Nombre = reservadas.Contains(w) ? w.ToUpper() : "IDENTIFICADOR",
                    Lexema = w
                });
                i = j; continue;
            }
            if (char.IsDigit(c))
            {
                int j = i;
                while (j < src.Length && char.IsDigit(src[j])) j++;
                tokens.Add(new TokenLexico { Nombre = "NUMERO", Lexema = src.Substring(i, j - i) });
                i = j; continue;
            }
            if (c == ':' && i + 1 < src.Length && src[i + 1] == '=')
            { tokens.Add(new TokenLexico { Nombre = "ASIGNACION", Lexema = ":=" }); i += 2; continue; }

            if (simbolos.TryGetValue(c, out string n))
            { tokens.Add(new TokenLexico { Nombre = n, Lexema = c.ToString() }); i++; continue; }

            i++; // por ahora los desconocidos se ignoran
        }
        return tokens;
    }
}