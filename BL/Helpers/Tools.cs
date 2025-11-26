using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helpers
{
    internal static class Tools
    {
        /// <summary>
        /// Identifies each property of an object.
        /// Print the names of the properties and the valus.
        /// If its a collection, get inside and print each item.
        /// Good for each BO type couse it is generic.
        /// Helps writing in ToString.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <returns></returns>
        public static string ToStringProperty<T>(this T t)
        {
            if (t == null)
            {
                return "null";
            }
            var type = t.GetType();
            var properties = type.GetProperties();
            var result = new System.Text.StringBuilder();
            foreach (var prop in properties)
            {
                var value = prop.GetValue(t);
                if (value is System.Collections.IEnumerable enumerable && !(value is string))  //if its a collection (not string and IEnumerable)
                {
                    result.AppendLine($"{prop.Name}: ["); 
                    foreach (var item in enumerable)
                    {
                        result.AppendLine($"  {item},");
                        result.AppendLine($"]"); 
                    }
                }
                else
                {
                    result.AppendLine($"{prop.Name}: {value}");
                }


            }
            return result.ToString();

        }

    }
}
