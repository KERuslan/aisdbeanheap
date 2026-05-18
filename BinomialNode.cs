using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BinHeap
{
    public class BinomialNode<T> where T : IComparable<T>
    {
        public T Key { get; set; }
        public int Degree { get; set; }
        public BinomialNode<T> Parent { get; set; }
        public BinomialNode<T> Child { get; set; }
        public BinomialNode<T> Sibling { get; set; }

        public BinomialNode(T key)
        {
            Key = key;
            Degree = 0;
            Parent = null;
            Child = null;
            Sibling = null;
        }
    }
}
