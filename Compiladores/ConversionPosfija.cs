using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Compiladores
{
    internal class ConversionPosfija
    {
        public string procesarExpRegular(string entrada) // Metodo principal que hace la conversion paso a paso 
        {
            string paso1 = intervaloDeCaracteres(entrada);

            string paso2 = operadoresManeraExplicita(paso1);

            string posfija = algoritmoInfijaAPosfija(paso2);

            return posfija;
        }

        private string algoritmoInfijaAPosfija(string expReg)
        {
            StringBuilder posfija = new StringBuilder();
            Stack<char> pila = new Stack<char>();

            int i = 0;
            bool error = false;
            
            while(!error && i < expReg.Length)
            {
                char caracter = expReg[i];

                switch(caracter)
                {
                    case '(':
                        // Paréntesis izquierdo: Insertar en la pila
                        pila.Push(caracter);
                        break;

                    case ')':
                        // Paréntesis derecho: Extraer de la pila y desplegar en posfija hasta encontrar '('
                        bool encontradoIzq = false;
                        while (pila.Count > 0)
                        {
                            char tope = pila.Pop();
                            if(tope == '(')
                            {
                                encontradoIzq = true;
                                break;
                            }
                            posfija.Append(tope);
                        }
                        if(!encontradoIzq)
                        {
                            error = true;
                        }
                        break;

                    default: 
                        // Si es un operando (letra, o digito para expresiones aritmeticas por lo pronto)
                        if(char.IsLetterOrDigit(caracter))
                        {
                            posfija.Append(caracter);
                        }
                        else // Es un operador (*, +, ?, &, |)
                        {
                            bool band = true;
                            while(band)
                            {
                                if(pila.Count == 0 || pila.Peek() == '(' || prioridad(caracter) > prioridad(pila.Peek()))
                                {
                                    pila.Push(caracter);
                                    band = false;
                                }
                                else
                                {
                                    posfija.Append(pila.Pop());
                                }
                            }
                        }
                        break;
                }
                i++;
            }

            // Extraer y desplegar en posfija los elementos de la pila hasta que se vacíe
            while (pila.Count > 0)
            {
                char tope = pila.Pop();
                if(tope == '(') // Si queda un '(' volando, esta desbalanceada la exp.
                {
                    error = true;
                    break;
                }
                posfija.Append(tope);
            }

            if(error)
            {
                MessageBox.Show("Parentesis desbalanceados", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return "";
            }

            return posfija.ToString();
        }

        private int prioridad(char operador)
        {
            // Para las operaciones aritmeticas (por lo pronto)
            switch (operador)
            {
                case '*':
                case '/':
                    return 2; // Multiplicaion y division
                case '+':
                case '-':
                    return 1; // Suma y resta
                default:
                    return 0;
            }

            // Descomentar para los operadores explicitos
            /*switch (operador)
            {
                case '*':
                case '+':
                case '?':
                    return 3; // Unarios
                case '&':
                    return 2; // Concatenación
                case '|':
                    return 1; // Alternativa
                default:
                    return 0;
            }*/
        }

        private string intervaloDeCaracteres(string expReg)
        {
            return expReg;

        }
        private string operadoresManeraExplicita(string expReg)
        {
            // Aqui dentro se utiliza el metodo de agregarConcatenacion() "&"
            // Podemos quitarlo si no se ocupa mucho codigo dentro de el
            return expReg;
        }

        private string agregarConcatenacion(string expReg)
        {
            return expReg;
        }


    }
}
