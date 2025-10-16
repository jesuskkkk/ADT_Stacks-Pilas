using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary1
{
    public class implementacion : IStack<Instrumento>
    {
      readonly List<Instrumento> elementos = new List<Instrumento>();
        public int Count => elementos.Count;
        public bool IsEmpty => elementos.Count == 0;
        public Instrumento Peek()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("La pila está vacía.");
            }
            return elementos[elementos.Count - 1];
        }
        public Instrumento Pop()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("La pila está vacía.");
            }
            var item = elementos[elementos.Count - 1];
            elementos.RemoveAt(elementos.Count - 1);
            return item;
        }
        public void Push(Instrumento item)
        {
            elementos.Add(item);
        }
    }
}
