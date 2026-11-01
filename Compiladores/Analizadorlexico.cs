using Compiladores;
using System;
using System.Collections.Generic;
using System.Linq;
internal class TokenLexico { 
    public string Nombre, Lexema;
    public bool EsError;
}

internal class AnalizadorLexico
{
    private ReconocedorAFD identificador, numero;
    static readonly HashSet<string> reservadas = new HashSet<string>
        { "if","then","else","end","repeat","until","read","write" };

    static readonly Dictionary<char, string> simbolos = new Dictionary<char, string>
    {
        {'+',"SUMA"},{'-',"RESTA"},{'*',"MULTIPLICACION"},{'/',"DIVISION"},
        {'=',"IGUAL"},{'<',"MENOR_QUE"},{'>',"MAYOR_QUE"},
        {'(',"PAR_IZQUIERDO"},{')',"PAR_DERECHO"},{';',"PUNTO_Y_COMA"}
    };

    private TokenLexico Error(string lexema, int pos, string src)
 {
     int linea = src.Take(pos).Count(ch => ch == '\n') + 1;
     int col = pos - (src.LastIndexOf('\n', Math.Max(pos - 1, 0)) + 1) + 1;
     return new TokenLexico {
         Nombre = $"ERROR LÉXICO (línea {linea}, col {col})",
         Lexema = lexema, EsError = true };
 }

public bool Configurar(string erId, string erNum)
    {
         identificador = ReconocedorAFD.Desde(erId);
         numero = ReconocedorAFD.Desde(erNum);
         return identificador != null && numero != null;
     }

    public List<TokenLexico> Clasificar(string src)
    {
        var tokens = new List<TokenLexico>();
        int i = 0;
        while (i < src.Length)
        {
            char c = src[i];
            if (char.IsWhiteSpace(c)) { i++; continue; }

            if (char.IsLetterOrDigit(c))
            {
                int j = i;
                while (j < src.Length && char.IsLetterOrDigit(src[j])) j++;
                string w = src.Substring(i, j - i);

                if (identificador.Acepta(w))
                {
                    tokens.Add(new TokenLexico { Nombre = reservadas.Contains(w) ? w.ToUpper() : "IDENTIFICADOR", Lexema = w });
                }
                else if (numero.Acepta(w))
                {
                    tokens.Add(new TokenLexico { Nombre = "NUMERO", Lexema = w });
                }
                else// else para palabra invalida
                    tokens.Add(Error(w, i, src));
                i = j; continue;
            }
            if (c == ':' && i + 1 < src.Length && src[i + 1] == '=')
            { tokens.Add(new TokenLexico { Nombre = "ASIGNACION", Lexema = ":=" }); i += 2; continue; }

            if (simbolos.TryGetValue(c, out string n))
            { tokens.Add(new TokenLexico { Nombre = n, Lexema = c.ToString() }); i++; continue; }

            int k = i;
            while (k < src.Length && !char.IsWhiteSpace(src[k]) && !char.IsLetterOrDigit(src[k]) && !simbolos.ContainsKey(src[k]) && !(src[k] == ':' && k + 1 < src.Length && src[k + 1] == '=')) k++;
            if (k == i) 
                k = i + 1;
            tokens.Add(Error(src.Substring(i, k - i), i, src));
            i = k;
        }
        return tokens;
    }
    internal class ReconocedorAFD
    {
        private Dictionary<int, Dictionary<char, int>> delta = new Dictionary<int, Dictionary<char, int>>();
        private HashSet<int> finales = new HashSet<int>();
        private int inicial;

        public static ReconocedorAFD Desde(string er)
        {
            string posfija = new ConversionPosfija().procesarExpRegular(er);
            if (string.IsNullOrEmpty(posfija)) return null;
            var afn = new ConstruccionAFN();
            if (!afn.ConstruirDesdePosfija(posfija)) return null;
            var afd = new ConstruccionAFD();
            afd.ConstruirDesdeAFN(afn);

            var r = new ReconocedorAFD { inicial = afd.EstadoInicial };
            foreach (var e in afd.Estados) if (e.EsFinal) r.finales.Add(e.Id);
            foreach (var t in afd.Transiciones)
            {
                if (!r.delta.ContainsKey(t.Origen)) r.delta[t.Origen] = new Dictionary<char, int>();
                r.delta[t.Origen][t.Simbolo] = t.Destino;
            }
            return r;
        }

        public bool Acepta(string s)
        {
            if (s.Length == 0) return false;          // caso borde: la cadena vacía nunca es token
            int q = inicial;
            foreach (char c in s)
            {
                if (!delta.TryGetValue(q, out var m) || !m.TryGetValue(c, out q)) return false;
            }
            return finales.Contains(q);
        }
    }
}
