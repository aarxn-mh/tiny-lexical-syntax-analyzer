using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compiladores
{
    internal class validaLexema
    {
        public bool validar(string lexema, ConstruccionAFD afd)
        {
            int estadoActual = afd.EstadoInicial;

            foreach (char simbolo in lexema)
            {
                // Buscamos una transicion que salga del estado actual y use el símbolo que estamos leyendo
                TransicionAFD transicion = afd.Transiciones.FirstOrDefault(t => t.Origen == estadoActual && t.Simbolo == simbolo);

                // La cadena no pertenece al lenguaje
                if (transicion == null)
                {
                    return false;
                }

                estadoActual = transicion.Destino;
            }

            // Tenemos que terminan en un estado de aceptacion 
            EstadoAFD estadoFinal = afd.Estados.FirstOrDefault(e => e.Id == estadoActual);

            return estadoFinal != null && estadoFinal.EsFinal; //true
        }
    }
}
