using System.Collections.Generic;
using System.Linq;

namespace AppendBenchmark;

internal static class Extensions
{
    extension<T>(T[] array)
    {
        public T[] Append(T item)
        {
            if (array == null)
            {
                return [item];
            }

            var result = new T[array.Length + 1];
            for (int i = 0; i < array.Length; i++)
            {
                result[i] = array[i];
            }

            result[array.Length] = item;
            return result;
        }

        public T[] AppendCopyTo(T item)
        {
            if (array == null)
            {
                return [item];
            }
            var result = new T[array.Length + 1];
            array.CopyTo(result, 0);
            result[array.Length] = item;
            return result;
        }

        public T[] AppendConcat(T item)
        {
            if (array == null)
            {
                return [item];
            }
            return [.. array, .. new T[] { item }];
        }

        public T[] AppendToList(T item)
        {
            var list = new List<T>(array)
        {
            item
        };

            return [.. list];
        }
    }
}
