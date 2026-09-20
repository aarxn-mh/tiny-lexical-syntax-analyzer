using System;
using System.Collections.Generic;
using System.Linq;

namespace Compiladores
{
    internal class TransicionAFN
    {
        public int Origen;
        public char Simbolo;
        public int Destino;
    }

    internal class FragmentoAFN
    {
        public int Inicio;
        public int Fin;
    }

    internal class ConstruccionAFN
    {
        private int contadorEstados = 0;

        private Dictionary<int, int> fusiones = new Dictionary<int, int>();

        public List<TransicionAFN> Transiciones = new List<TransicionAFN>();
        public int EstadoInicial;
        public int EstadoFinal;

        // Por ahora solo maneja simbolos y concatenacion. Todavia falta
        // agregar union, cerradura de Kleene * cerradura positiva +
        // y opcional ?  para irlos agregando en los siguientes commits.
        public bool ConstruirDesdePosfija(string posfija)
        {
            contadorEstados = 0;
            Transiciones.Clear();
            fusiones.Clear();

            Stack<FragmentoAFN> pila = new Stack<FragmentoAFN>();

            foreach (char c in posfija)
            {
                switch (c)
                {
                    //Concatenacion
                    case '&':
                        if (pila.Count < 2) return false;
                        FragmentoAFN der = pila.Pop();
                        FragmentoAFN izq = pila.Pop();
                        pila.Push(concatenar(izq, der));
                        break;

                    //Seleccion de alternativas
                    case '|':
                        if (pila.Count < 2) return false;
                        FragmentoAFN derUnion = pila.Pop();
                        FragmentoAFN izqUnion = pila.Pop();
                        pila.Push(alternativa(izqUnion, derUnion));
                        break;

                    // Cerradura de Kleene *
                    case '*':
                        if (pila.Count < 1) return false;
                        FragmentoAFN fragKleene = pila.Pop();
                        pila.Push(cerraduraKleene(fragKleene));
                        break;

                    // Cerradura positiva +
                    case '+':
                        if (pila.Count < 1) return false;
                        FragmentoAFN fragPositiva = pila.Pop();
                        pila.Push(cerraduraPositiva(fragPositiva));
                        break;

                    // Cero o una instancia ?
                    case '?':
                        if (pila.Count < 1) return false;
                        FragmentoAFN fragCeroUnaInstancia = pila.Pop();
                        pila.Push(ceroUnaInstancia(fragCeroUnaInstancia));
                        break;

                    default:
                        pila.Push(fragmentoSimbolo(c));
                        break;
                }
            }

            if (pila.Count != 1){
                return false;
            }

            FragmentoAFN resultado = pila.Pop();

            // Aqui se hacen las fusiones de estados para que no queden huecos.
            resolverFusionesYRenumerar(resultado);
            return true;
        }

        private int nuevoEstado()
        {
            return contadorEstados++;
        }

        private FragmentoAFN fragmentoSimbolo(char simbolo)
        {
            int inicio = nuevoEstado();
            int fin = nuevoEstado();
            Transiciones.Add(new TransicionAFN { Origen = inicio, Simbolo = simbolo, Destino = fin });
            return new FragmentoAFN { Inicio = inicio, Fin = fin };
        }

        //Concatenacion &
        private FragmentoAFN concatenar(FragmentoAFN a, FragmentoAFN b)
        {
            
            fusiones[b.Inicio] = a.Fin;
            return new FragmentoAFN { Inicio = a.Inicio, Fin = b.Fin };
        }

        //Seleccion de alternativas |
        private FragmentoAFN alternativa(FragmentoAFN a, FragmentoAFN b)
        {
            int inicio = nuevoEstado();
            int fin = nuevoEstado();

            Transiciones.Add(new TransicionAFN { Origen = inicio, Simbolo = 'ε', Destino = a.Inicio });
            Transiciones.Add(new TransicionAFN { Origen = inicio, Simbolo = 'ε', Destino = b.Inicio });
            Transiciones.Add(new TransicionAFN { Origen = a.Fin, Simbolo = 'ε', Destino = fin });
            Transiciones.Add(new TransicionAFN { Origen = b.Fin, Simbolo = 'ε', Destino = fin });

            return new FragmentoAFN { Inicio = inicio, Fin = fin };
        }

        // Cerradura de kleene *
        private FragmentoAFN cerraduraKleene(FragmentoAFN a)
        {
            int inicio = nuevoEstado();
            int fin = nuevoEstado();

            Transiciones.Add(new TransicionAFN { Origen = inicio, Simbolo = 'ε', Destino = a.Inicio });
            Transiciones.Add(new TransicionAFN { Origen = inicio, Simbolo = 'ε', Destino = fin });
            Transiciones.Add(new TransicionAFN { Origen = a.Fin, Simbolo = 'ε', Destino = a.Inicio });
            Transiciones.Add(new TransicionAFN { Origen = a.Fin, Simbolo = 'ε', Destino = fin });

            return new FragmentoAFN { Inicio = inicio, Fin = fin };

        }

        // Cerradura positiva +
        private FragmentoAFN cerraduraPositiva(FragmentoAFN a)
        {
            int inicio = nuevoEstado();
            int fin = nuevoEstado();

            Transiciones.Add(new TransicionAFN { Origen = inicio, Simbolo = 'ε', Destino = a.Inicio });
            Transiciones.Add(new TransicionAFN { Origen = a.Fin, Simbolo = 'ε', Destino = a.Inicio });
            Transiciones.Add(new TransicionAFN { Origen = a.Fin, Simbolo = 'ε', Destino = fin });

            return new FragmentoAFN { Inicio = inicio, Fin = fin };

        }

        // Cero o una instancia ?
        private FragmentoAFN ceroUnaInstancia(FragmentoAFN a)
        {
            int inicio = nuevoEstado();
            int fin = nuevoEstado();

            Transiciones.Add(new TransicionAFN { Origen = inicio, Simbolo = 'ε', Destino = a.Inicio });
            Transiciones.Add(new TransicionAFN { Origen = inicio, Simbolo = 'ε', Destino = fin });
            Transiciones.Add(new TransicionAFN { Origen = a.Fin, Simbolo = 'ε', Destino = fin });

            return new FragmentoAFN { Inicio = inicio, Fin = fin };

        }

        private int resolver(int id)
        {
            while (fusiones.ContainsKey(id))
            {
                id = fusiones[id];
            }
            return id;
        }

        private void resolverFusionesYRenumerar(FragmentoAFN resultado)
        {
            foreach (var t in Transiciones)
            {
                t.Origen = resolver(t.Origen);
                t.Destino = resolver(t.Destino);
            }

            int inicialResuelto = resolver(resultado.Inicio);
            int finalResuelto = resolver(resultado.Fin);


            List<int> idsUsados = Transiciones
                .SelectMany(t => new[] { t.Origen, t.Destino })
                .Append(inicialResuelto)
                .Append(finalResuelto)
                .Distinct()
                .Where(id => id != inicialResuelto)
                .OrderBy(id => id)
                .ToList();


            Dictionary<int, int> mapa = new Dictionary<int, int>();

            // El estado inicial siempre sera el estado 0
            mapa[inicialResuelto] = 0;
            // Los demas estados comienzan desde 1
            int nuevoNumero = 1;

            foreach (int id in idsUsados)
            {
                mapa[id] = nuevoNumero;
                nuevoNumero++;
            }

            foreach (var t in Transiciones)
            {
                t.Origen = mapa[t.Origen];
                t.Destino = mapa[t.Destino];
            }

            EstadoInicial = mapa[inicialResuelto];
            EstadoFinal = mapa[finalResuelto];

            contadorEstados = mapa.Count;
        }

        public int NumeroDeEstados()
        {
            return contadorEstados;
        }

        public int ContarTransicionesEpsilon()
        {
            return Transiciones.Count(t => t.Simbolo == 'ε');
        }
    }
}