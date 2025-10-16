using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary1
{
 public interface IStack<T>
 {
  void Push(T item);// inserta un elemento en la pila
        T Pop();// elimina y devuelve el elemento en la cima de la pila
        T Peek();// devuelve el elemento en la cima de la pila sin eliminarlo
        bool IsEmpty { get; }// indica si la pila está vacía
        int Count { get; }// devuelve el número de elementos en la pila
    }
}
