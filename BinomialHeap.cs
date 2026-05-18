using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BinHeap
{
    public class BinomialHeap<T> where T : IComparable<T>
    {
        private BinomialNode<T> head;

        public int Count { get; private set; }
        public long ComparisonCount { get; private set; }
        public long AssignmentCount { get; private set; }
        public long LinkCount { get; private set; }

        public BinomialHeap()
        {
            head = null;
            ResetCounters();
        }

        public void ResetCounters()
        {
            ComparisonCount = 0;
            AssignmentCount = 0;
            LinkCount = 0;
        }

        private int Compare(T a, T b)
        {
            ComparisonCount++;
            return a.CompareTo(b);
        }
        private void Link(BinomialNode<T> y, BinomialNode<T> z)
        {
            LinkCount++;
            y.Parent = z;
            y.Sibling = z.Child;
            z.Child = y;
            z.Degree++;
            AssignmentCount += 4;
        }

        private BinomialNode<T> Merge(BinomialNode<T> h1, BinomialNode<T> h2)
        {
            if (h1 == null) return h2;
            if (h2 == null) return h1;

            BinomialNode<T> newHead = null;
            BinomialNode<T> tail = null;

            while (h1 != null && h2 != null)
            {
                BinomialNode<T> min;
                if (h1.Degree <= h2.Degree)
                {
                    min = h1;
                    h1 = h1.Sibling;
                }
                else
                {
                    min = h2;
                    h2 = h2.Sibling;
                }
                AssignmentCount++;

                if (tail == null)
                {
                    newHead = min;
                    tail = min;
                }
                else
                {
                    tail.Sibling = min;
                    tail = min;
                }
                AssignmentCount += 2;
            }

            if (h1 != null)
                tail.Sibling = h1;
            if (h2 != null)
                tail.Sibling = h2;
            AssignmentCount++;

            return newHead;
        }

        private BinomialNode<T> ReverseSiblings(BinomialNode<T> node)
        {
            BinomialNode<T> prev = null;
            BinomialNode<T> current = node;
            BinomialNode<T> next = null;

            while (current != null)
            {
                next = current.Sibling;
                current.Sibling = prev;
                prev = current;
                current = next;
                AssignmentCount += 3;
            }

            return prev;
        }

        private void BubbleUp(BinomialNode<T> node)
        {
            BinomialNode<T> parent = node.Parent;
            while (parent != null && Compare(node.Key, parent.Key) < 0)
            {
                T temp = node.Key;
                node.Key = parent.Key;
                parent.Key = temp;
                AssignmentCount += 3;

                node = parent;
                parent = parent.Parent;
                AssignmentCount += 2;
            }
        }
        public void Insert(T key)
        {
            var node = new BinomialNode<T>(key);
            AssignmentCount++;
            var tempHeap = new BinomialHeap<T>();
            tempHeap.head = node;
            tempHeap.Count = 1;
            Union(tempHeap);
        }

        public void Union(BinomialHeap<T> other)
        {
            if (other == null) return;

            Count += other.Count;
            AssignmentCount++;
            head = Merge(head, other.head);
            AssignmentCount++;

            if (head == null) return;

            BinomialNode<T> prev = null;
            BinomialNode<T> curr = head;
            BinomialNode<T> next = head.Sibling;
            AssignmentCount += 3;

            while (next != null)
            {
                if (curr.Degree != next.Degree ||
                    (next.Sibling != null && next.Sibling.Degree == curr.Degree))
                {
                    prev = curr;
                    curr = next;
                    AssignmentCount += 2;
                }
                else
                {
                    if (Compare(curr.Key, next.Key) <= 0)
                    {
                        curr.Sibling = next.Sibling;
                        Link(next, curr);
                        AssignmentCount++;
                    }
                    else
                    {
                        if (prev == null)
                            head = next;
                        else
                            prev.Sibling = next;
                        Link(curr, next);
                        curr = next;
                        AssignmentCount += 2;
                    }
                }
                next = curr.Sibling;
                AssignmentCount++;
            }

            other.head = null;
            other.Count = 0;
            AssignmentCount += 2;
        }

        public T FindMin()
        {
            if (head == null)
                throw new InvalidOperationException("Куча пуста");

            BinomialNode<T> minNode = head;
            BinomialNode<T> curr = head.Sibling;
            AssignmentCount += 2;

            while (curr != null)
            {
                if (Compare(curr.Key, minNode.Key) < 0)
                {
                    minNode = curr;
                    AssignmentCount++;
                }
                curr = curr.Sibling;
                AssignmentCount++;
            }

            return minNode.Key;
        }

        public bool Contains(T key)
        {
            return SearchNode(head, key);
        }

        private bool SearchNode(BinomialNode<T> node, T key)
        {
            while (node != null)
            {
                ComparisonCount++;
                if (node.Key.Equals(key))
                    return true;

                if (Compare(key, node.Key) < 0)
                {
                    if (node.Child != null && SearchChildrenDFS(node.Child, key))
                        return true;
                }

                node = node.Sibling;
            }
            return false;
        }

        private bool SearchChildrenDFS(BinomialNode<T> child, T key)
        {
            while (child != null)
            {
                ComparisonCount++;
                if (child.Key.Equals(key))
                    return true;

                if (Compare(key, child.Key) > 0)
                {
                    if (child.Child != null && SearchChildrenDFS(child.Child, key))
                        return true;
                }
                else if (Compare(key, child.Key) < 0)
                {
                    return false;
                }

                child = child.Sibling;
            }
            return false;
        }

        public T ExtractMin()
        {
            if (head == null)
                throw new InvalidOperationException("Куча пуста");

            BinomialNode<T> minPrev = null;
            BinomialNode<T> minNode = head;
            BinomialNode<T> curr = head;
            AssignmentCount += 4;

            while (curr.Sibling != null)
            {
                if (Compare(curr.Sibling.Key, minNode.Key) < 0)
                {
                    minPrev = curr;
                    minNode = curr.Sibling;
                    AssignmentCount += 2;
                }
                curr = curr.Sibling;
                AssignmentCount++;
            }

            if (minPrev != null)
                minPrev.Sibling = minNode.Sibling;
            else
                head = minNode.Sibling;
            AssignmentCount++;

            var childHeap = new BinomialHeap<T>();
            childHeap.head = ReverseSiblings(minNode.Child);
            AssignmentCount++;

            Count--;
            Union(childHeap);

            return minNode.Key;
        }

        public void DecreaseKey(BinomialNode<T> node, T newKey)
        {
            if (Compare(newKey, node.Key) > 0)
                throw new ArgumentException("Новый ключ больше текущего");

            node.Key = newKey;
            AssignmentCount++;
            BubbleUp(node);
        }

        public bool Delete(T key)
        {
            BinomialNode<T> node = FindNode(head, key);
            if (node == null)
                return false;

            DecreaseKey(node, GetMinValue());
            ExtractMin();
            return true;
        }

        private BinomialNode<T> FindNode(BinomialNode<T> root, T key)
        {
            if (root == null) return null;

            ComparisonCount++;
            if (root.Key.Equals(key))
                return root;

            if (Compare(key, root.Key) > 0)
            {
                var found = FindNode(root.Child, key);
                if (found != null) return found;
            }

            return FindNode(root.Sibling, key);
        }

        private T GetMinValue()
        {
            return default(T);
        }

        public bool IsEmpty()
        {
            return head == null;
        }

        public void Clear()
        {
            head = null;
            Count = 0;
        }
    }
}
