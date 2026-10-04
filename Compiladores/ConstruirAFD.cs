using System;
using System.Collections.Generic;
using System.Linq;

namespace Compiladores
{
    internal class EstadoAFD
    {
        public int Id;

        public HashSet<int> EstadosAFN =
            new HashSet<int>();

        public bool EsFinal;
    }


    internal class TransicionAFD
    {
        public int Origen;
        public char Simbolo;
        public int Destino;
    }


    internal class ConstruccionAFD
    {
        public List<EstadoAFD> Estados =
            new List<EstadoAFD>();

        public List<TransicionAFD> Transiciones =
            new List<TransicionAFD>();

        public List<char> Alfabeto =
            new List<char>();

        public int EstadoInicial;


        public void ConstruirDesdeAFN(
            ConstruccionAFN afn)
        {
            Estados.Clear();
            Transiciones.Clear();
            Alfabeto.Clear();

            obtenerAlfabeto(afn);

            HashSet<int> conjuntoInicial =
                cerraduraEpsilon(
                    new HashSet<int>
                    {
                        afn.EstadoInicial
                    },
                    afn
                );

            EstadoAFD inicial =
                new EstadoAFD
                {
                    Id = 0,
                    EstadosAFN =
                        conjuntoInicial,
                    EsFinal =
                        conjuntoInicial.Contains(
                            afn.EstadoFinal
                        )
                };

            Estados.Add(inicial);

            EstadoInicial = 0;

            Queue<EstadoAFD> pendientes =
                new Queue<EstadoAFD>();

            pendientes.Enqueue(inicial);

            while (pendientes.Count > 0)
            {
                EstadoAFD estadoActual =
                    pendientes.Dequeue();

                foreach (
                    char simbolo in Alfabeto)
                {
                    HashSet<int> mov =
                        mover(
                            estadoActual.EstadosAFN,
                            simbolo,
                            afn
                        );

                    HashSet<int> U =
                        cerraduraEpsilon(
                            mov,
                            afn
                        );

                    EstadoAFD existente =
                        buscarEstado(U);

                    int destino;

                    if (existente == null)
                    {
                        EstadoAFD nuevo =
                            new EstadoAFD
                            {
                                Id =
                                    Estados.Count,

                                EstadosAFN =
                                    U,

                                EsFinal =
                                    U.Contains(
                                        afn.EstadoFinal
                                    )
                            };

                        Estados.Add(nuevo);

                        pendientes.Enqueue(
                            nuevo
                        );

                        destino =
                            nuevo.Id;
                    }
                    else
                    {
                        destino =
                            existente.Id;
                    }

                    Transiciones.Add(
                        new TransicionAFD
                        {
                            Origen =
                                estadoActual.Id,

                            Simbolo =
                                simbolo,

                            Destino =
                                destino
                        }
                    );
                }
            }
        }


        private void obtenerAlfabeto(
            ConstruccionAFN afn)
        {
            Alfabeto =
                afn.Transiciones
                .Where(
                    t =>
                    t.Simbolo != 'ε'
                )
                .Select(
                    t => t.Simbolo
                )
                .Distinct()
                .OrderBy(
                    t => t
                )
                .ToList();
        }


        private HashSet<int>
            cerraduraEpsilon(
                HashSet<int> estados,
                ConstruccionAFN afn)
        {
            HashSet<int> resultado =
                new HashSet<int>(
                    estados
                );

            Stack<int> pila =
                new Stack<int>(
                    estados
                );

            while (pila.Count > 0)
            {
                int estadoActual =
                    pila.Pop();

                var destinos =
                    afn.Transiciones
                    .Where(
                        t =>
                        t.Origen ==
                        estadoActual
                        &&
                        t.Simbolo ==
                        'ε'
                    )
                    .Select(
                        t => t.Destino
                    );

                foreach (
                    int destino
                    in destinos)
                {
                    if (
                        resultado.Add(
                            destino
                        )
                    )
                    {
                        pila.Push(
                            destino
                        );
                    }
                }
            }

            return resultado;
        }


        private HashSet<int> mover(
            HashSet<int> estados,
            char simbolo,
            ConstruccionAFN afn)
        {
            HashSet<int> resultado =
                new HashSet<int>();

            foreach (
                int estado in estados)
            {
                var destinos =
                    afn.Transiciones
                    .Where(
                        t =>
                        t.Origen ==
                        estado
                        &&
                        t.Simbolo ==
                        simbolo
                    )
                    .Select(
                        t => t.Destino
                    );

                foreach (int destino in destinos)
                {
                    resultado.Add(destino);
                }
            }

            return resultado;
        }


        private EstadoAFD buscarEstado(
            HashSet<int> conjunto)
        {
            foreach (
                EstadoAFD estado
                in Estados)
            {
                if (estado.EstadosAFN.SetEquals(conjunto))
                {
                    return estado;
                }
            }

            return null;
        }


        public int NumeroDeEstados()
        {
            return Estados.Count;
        }
    }
}