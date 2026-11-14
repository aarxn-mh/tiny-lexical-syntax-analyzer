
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
}
