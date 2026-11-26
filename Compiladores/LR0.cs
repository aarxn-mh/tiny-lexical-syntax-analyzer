
using System;
using System.Collections.Generic;
using System.Linq;

namespace Compiladores
{
    internal class Produccion
    {
        public int Numero;
        public string Izquierda;
        public List<string> Derecha;

        public Produccion(int numero, string izquierda, params string[] derecha)
        {
            Numero = numero;
            Izquierda = izquierda;
            Derecha = derecha.ToList();
        }
    }

    internal class ElementoLR0
    {
        public Produccion Produccion;
        public int Punto;

        public ElementoLR0(Produccion produccion, int punto)
        {
            Produccion = produccion;
            Punto = punto;
        }

        public string SiguienteSimbolo()
        {
            if (Punto < Produccion.Derecha.Count)
                return Produccion.Derecha[Punto];

            return null;
        }

        public override bool Equals(object obj)
        {
            ElementoLR0 otro = obj as ElementoLR0;

            if (otro == null)
                return false;

            return Produccion.Numero == otro.Produccion.Numero
                && Punto == otro.Punto;
        }

        public override int GetHashCode()
        {
            return Produccion.Numero * 31 + Punto;
        }

        public override string ToString()
        {
            List<string> derecha = new List<string>(Produccion.Derecha);
            derecha.Insert(Punto, ".");

            return Produccion.Izquierda + " -> " + string.Join(" ", derecha);
        }
    }

    internal class GramaticaLR0
    {
        public List<Produccion> Producciones = new List<Produccion>();
        public HashSet<string> Terminales = new HashSet<string>();
        public HashSet<string> NoTerminales = new HashSet<string>();

        public Dictionary<string, HashSet<string>> Primero = new Dictionary<string, HashSet<string>>();
        public Dictionary<string, HashSet<string>> Siguiente = new Dictionary<string, HashSet<string>>();

        public GramaticaLR0()
        {
            Agregar("programa'", "programa");
            Agregar("programa", "secuencia-sent");

            Agregar("secuencia-sent", "secuencia-sent", ";", "sentencia");
            Agregar("secuencia-sent", "sentencia");

            Agregar("sentencia", "sent-if");
            Agregar("sentencia", "sent-repeat");
            Agregar("sentencia", "sent-assign");
            Agregar("sentencia", "sent-read");
            Agregar("sentencia", "sent-write");

            Agregar("sent-if", "if", "exp", "then", "secuencia-sent", "end");
            Agregar("sent-if", "if", "exp", "then", "secuencia-sent",
                "else", "secuencia-sent", "end");

            Agregar("sent-repeat", "repeat", "secuencia-sent", "until", "exp");
            Agregar("sent-assign", "identificador", ":=", "exp");
            Agregar("sent-read", "read", "identificador");
            Agregar("sent-write", "write", "exp");

            Agregar("exp", "exp-simple", "op-comp", "exp-simple");
            Agregar("exp", "exp-simple");

            Agregar("op-comp", "<");
            Agregar("op-comp", ">");
            Agregar("op-comp", "=");

            Agregar("exp-simple", "exp-simple", "opsuma", "term");
            Agregar("exp-simple", "term");

            Agregar("opsuma", "+");
            Agregar("opsuma", "-");

            Agregar("term", "term", "opmult", "factor");
            Agregar("term", "factor");

            Agregar("opmult", "*");
            Agregar("opmult", "/");

            Agregar("factor", "(", "exp", ")");
            Agregar("factor", "numero");
            Agregar("factor", "identificador");

            CalcularSimbolos();
            CargarPrimeroYSiguientes();
        }

        // Nuevo metodo para primeros y siguinets
        private void CargarPrimeroYSiguientes()
        {
            Primero.Clear();
            Siguiente.Clear();

            // Primeros de los NO TERMINALES
            Primero["programa'"] = new HashSet<string> { "if", "repeat", "identificador", "read", "write" };
            Primero["programa"] = new HashSet<string> { "if", "repeat", "identificador", "read", "write" };
            Primero["secuencia-sent"] = new HashSet<string> { "if", "repeat", "identificador", "read", "write" };
            Primero["sentencia"] = new HashSet<string> { "if", "repeat", "identificador", "read", "write" };
            Primero["sent-if"] = new HashSet<string> { "if" };
            Primero["sent-repeat"] = new HashSet<string> { "repeat" };
            Primero["sent-assign"] = new HashSet<string> { "identificador" };
            Primero["sent-read"] = new HashSet<string> { "read" };
            Primero["sent-write"] = new HashSet<string> { "write" };
            Primero["exp"] = new HashSet<string> { "(", "numero", "identificador" };
            Primero["op-comp"] = new HashSet<string> { "<", ">", "=" };
            Primero["exp-simple"] = new HashSet<string> { "(", "numero", "identificador" };
            Primero["opsuma"] = new HashSet<string> { "+", "-" };
            Primero["term"] = new HashSet<string> { "(", "numero", "identificador" };
            Primero["opmult"] = new HashSet<string> { "*", "/" };
            Primero["factor"] = new HashSet<string> { "(", "numero", "identificador" };

            // Primero de los TERMINALES
            Primero["if"] = new HashSet<string> { "if" };
            Primero["then"] = new HashSet<string> { "then" };
            Primero["else"] = new HashSet<string> { "else" };
            Primero["end"] = new HashSet<string> { "end" };
            Primero["repeat"] = new HashSet<string> { "repeat" };
            Primero["until"] = new HashSet<string> { "until" };
            Primero["read"] = new HashSet<string> { "read" };
            Primero["write"] = new HashSet<string> { "write" };
            Primero["identificador"] = new HashSet<string> { "identificador" };
            Primero["numero"] = new HashSet<string> { "numero" };

            Primero["+"] = new HashSet<string> { "+" };
            Primero["-"] = new HashSet<string> { "-" };
            Primero["*"] = new HashSet<string> { "*" };
            Primero["/"] = new HashSet<string> { "/" };
            Primero["="] = new HashSet<string> { "=" };
            Primero["<"] = new HashSet<string> { "<" };
            Primero[">"] = new HashSet<string> { ">" };
            Primero["("] = new HashSet<string> { "(" };
            Primero[")"] = new HashSet<string> { ")" };
            Primero[";"] = new HashSet<string> { ";" };
            Primero[":="] = new HashSet<string> { ":=" };


            //Siguientes
            Siguiente["programa'"] = new HashSet<string> { "$" };
            Siguiente["programa"] = new HashSet<string> { "$" };
            Siguiente["secuencia-sent"] = new HashSet<string> { "$", ";", "else", "end", "until" };
            Siguiente["sentencia"] = new HashSet<string> { "$", ";", "else", "end", "until" };
            Siguiente["sent-if"] = new HashSet<string> { "$", ";", "else", "end", "until" };
            Siguiente["sent-repeat"] = new HashSet<string> { "$", ";", "else", "end", "until" };
            Siguiente["sent-assign"] = new HashSet<string> { "$", ";", "else", "end", "until" };
            Siguiente["sent-read"] = new HashSet<string> { "$", ";", "else", "end", "until" };
            Siguiente["sent-write"] = new HashSet<string> { "$", ";", "else", "end", "until" };

            Siguiente["exp"] =
                new HashSet<string> { "$", ")", ";", "else", "end", "then", "until" };

            Siguiente["op-comp"] =
                new HashSet<string> { "(", "numero", "identificador" };

            Siguiente["exp-simple"] =
                new HashSet<string>
                {
                    "$", ")", "+", "-", ";", "<", ">", "=",
                    "else", "end", "then", "until"
                };

            Siguiente["opsuma"] = new HashSet<string> { "(", "numero", "identificador" };

            Siguiente["term"] =
                new HashSet<string>
                {
                    "$", ")", "*", "+", "-", "/", ";", "<", ">", "=",
                    "else", "end", "then", "until"
                };

            Siguiente["opmult"] = new HashSet<string> { "(", "numero", "identificador" };

            Siguiente["factor"] =
                new HashSet<string>
                {
                    "$", ")", "*", "+", "-", "/", ";", "<", ">", "=",
                    "else", "end", "then", "until"
                };
        }

        private void Agregar(string izquierda, params string[] derecha)
        {
            Producciones.Add(
                new Produccion(Producciones.Count, izquierda, derecha)
            );
        }

        private void CalcularSimbolos()
        {
            NoTerminales = new HashSet<string>(
                Producciones.Select(p => p.Izquierda)
            );

            foreach (Produccion p in Producciones)
            {
                foreach (string simbolo in p.Derecha)
                {
                    if (!NoTerminales.Contains(simbolo))
                        Terminales.Add(simbolo);
                }
            }
        }

        public List<Produccion> ProduccionesDe(string noTerminal)
        {
            return Producciones
                .Where(p => p.Izquierda == noTerminal)
                .ToList();
        }

        public HashSet<ElementoLR0> Cerradura(HashSet<ElementoLR0> I)
        {
            HashSet<ElementoLR0> J = new HashSet<ElementoLR0>(I);

            bool cambio = true;

            while (cambio)
            {
                cambio = false;

                foreach (ElementoLR0 elemento in J.ToList())
                {
                    string simbolo = elemento.SiguienteSimbolo();

                    if (simbolo == null || !NoTerminales.Contains(simbolo))
                        continue;

                    foreach (Produccion p in ProduccionesDe(simbolo))
                    {
                        ElementoLR0 nuevo = new ElementoLR0(p, 0);

                        if (J.Add(nuevo))
                            cambio = true;
                    }
                }
            }

            return J;
        }

        public HashSet<ElementoLR0> IrA(HashSet<ElementoLR0> I, string simbolo)
        {
            HashSet<ElementoLR0> J = new HashSet<ElementoLR0>();

            foreach (ElementoLR0 elemento in I)
            {
                if (elemento.SiguienteSimbolo() == simbolo)
                {
                    ElementoLR0 nuevo = new ElementoLR0(
                        elemento.Produccion,
                        elemento.Punto + 1
                    );

                    J.Add(nuevo);
                }
            }

            return Cerradura(J);
        }

    }

    internal class TablaAnalisisLR
    {
        public List<string> Terminales = new List<string>();
        public List<string> NoTerminales = new List<string>();

        public Dictionary<int, Dictionary<string, string>> Accion =
            new Dictionary<int, Dictionary<string, string>>();

        public Dictionary<int, Dictionary<string, int>> IrA =
            new Dictionary<int, Dictionary<string, int>>();

        public List<string> Conflictos = new List<string>();

        public bool TieneConflictos
        {
            get { return Conflictos.Count > 0; }
        }

        public void Construir(AutomataLR0 automata)
        {
            Accion.Clear();
            IrA.Clear();
            Conflictos.Clear();

            Terminales = automata.Gramatica.Terminales
                .OrderBy(s => s)
                .ToList();

            Terminales.Add("$");

            NoTerminales = automata.Gramatica.NoTerminales
                .Where(s => s != "programa'")
                .OrderBy(s => s)
                .ToList();

            for (int i = 0; i < automata.Estados.Count; i++)
            {
                Accion[i] = new Dictionary<string, string>();
                IrA[i] = new Dictionary<string, int>();

                foreach (string terminal in Terminales)
                    Accion[i][terminal] = "error";

                // DESPLAZAMIENTOS
                foreach (string terminal in automata.Gramatica.Terminales)
                {
                    int destino;

                    if (automata.Transiciones[i]
                        .TryGetValue(terminal, out destino))
                    {
                        AsignarAccion(
                            i,
                            terminal,
                            "d" + destino
                        );
                    }
                }

                // Ir_A CON NO TERMINALES
                foreach (string noTerminal in NoTerminales)
                {
                    int destino;

                    if (automata.Transiciones[i]
                        .TryGetValue(noTerminal, out destino))
                    {
                        IrA[i][noTerminal] = destino;
                    }
                }

                // REDUCCIONES Y ACEPTAR
                foreach (ElementoLR0 elemento
                         in automata.Estados[i])
                {
                    bool completo =
                        elemento.Punto ==
                        elemento.Produccion.Derecha.Count;

                    if (!completo)
                        continue;

                    // programa' -> programa .
                    if (elemento.Produccion.Numero == 0)
                    {
                        AsignarAccion(i, "$", "ac");
                        continue;
                    }

                    string izquierda =
                        elemento.Produccion.Izquierda;

                    HashSet<string> siguientes =
                        automata.Gramatica
                        .Siguiente[izquierda];

                    foreach (string terminal
                             in siguientes)
                    {
                        AsignarAccion(
                            i,
                            terminal,
                            "r" +
                            elemento.Produccion.Numero
                        );
                    }
                }
            }
        }

        private void AsignarAccion(
            int estado,
            string terminal,
            string nuevaAccion)
        {
            string anterior =
                Accion[estado][terminal];

            if (anterior != "error" &&
                anterior != nuevaAccion)
            {
                Conflictos.Add(
                    "Conflicto en ACCION[" +
                    estado + ", " +
                    terminal + "]: " +
                    anterior + " / " +
                    nuevaAccion
                );

                return;
            }

            Accion[estado][terminal] =
                nuevaAccion;
        }
    }

    internal class AutomataLR0
    {
        public GramaticaLR0 Gramatica = new GramaticaLR0();

        public List<HashSet<ElementoLR0>> Estados =
            new List<HashSet<ElementoLR0>>();

        public Dictionary<int, Dictionary<string, int>> Transiciones = new Dictionary<int, Dictionary<string, int>>();

        public List<string> Simbolos = new List<string>();

        public void Construir()
        {
            Estados.Clear();
            Transiciones.Clear();

            Simbolos = Gramatica.Terminales
                .Union(Gramatica.NoTerminales)
                .Where(s => s != "programa'")
                .OrderBy(s => s)
                .ToList();

            HashSet<ElementoLR0> inicial = new HashSet<ElementoLR0>();

            inicial.Add(new ElementoLR0(Gramatica.Producciones[0], 0));

            Estados.Add(Gramatica.Cerradura(inicial));

            Queue<int> pendientes = new Queue<int>();
            pendientes.Enqueue(0);

            while (pendientes.Count > 0)
            {
                int actual = pendientes.Dequeue();

                Transiciones[actual] = new Dictionary<string, int>();

                foreach (string simbolo in Simbolos)
                {
                    HashSet<ElementoLR0> destino =
                        Gramatica.IrA(Estados[actual], simbolo);

                    if (destino.Count == 0)
                        continue;

                    int id = Estados.FindIndex(e => e.SetEquals(destino));

                    if (id == -1)
                    {
                        id = Estados.Count;
                        Estados.Add(destino);
                        pendientes.Enqueue(id);
                    }

                    Transiciones[actual][simbolo] = id;
                }
            }
        }
    }

}
