/*using System.Text;
using System.Text.Json;
using System.Net.Http;


namespace Helpers
{
    internal static class Tools
    {
        private static readonly HttpClient client = new HttpClient();

        /// <summary>
        /// Identifies each property of an object.
        /// Print the names of the properties and the valus.
        /// If its a collection, get inside and print each item.
        /// Good for each BO type couse it is generic.
        /// Helps writing in ToString.
        /// </summary>
        public static string ToStringProperty<T>(this T t)
        {
            if (t == null)
                return "null";

            var type = t.GetType();
            var properties = type.GetProperties();
            var result = new StringBuilder();

            foreach (var prop in properties)
            {
                var value = prop.GetValue(t);

                if (value is System.Collections.IEnumerable enumerable && value is not string)
                {
                    result.AppendLine($"{prop.Name}: [");
                    foreach (var item in enumerable)
                    {
                        result.AppendLine($"  {item},");
                    }
                    result.AppendLine("]");
                }
                else
                {
                    result.AppendLine($"{prop.Name}: {value}");
                }
            }

            return result.ToString();
        }
        
    }
}*/
using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Helpers
{
    internal static class Tools
    {
        private static readonly HttpClient client = new HttpClient();

        
         private static readonly ConcurrentDictionary<(string, double, double, double, double), double?> s_distanceCache = new(); [cite: 2493]

        static Tools()
        {
           
            client.DefaultRequestHeaders.Add("User-Agent", "CourierSystemApp");
        }

        #region Geocoding (Address to Coordinates)
        /// <summary>
        
        
                    /// </summary>
        public static async Task<(double lat, double lon)?> GetLocationOfAddressAsync(string address)
        {
            if (string.IsNullOrWhiteSpace(address)) return null;

            try
            {
                string url = $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(address)}&format=json&limit=1";

                HttpResponseMessage response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode) return null;

                string jsonResponse = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonResponse);
                var results = doc.RootElement;

                if (results.GetArrayLength() > 0)
                {
                    var first = results[0];
                    return (double.Parse(first.GetProperty("lat").GetString()!),
                            double.Parse(first.GetProperty("lon").GetString()!));
                }
            }
            catch { return null; }
           
            return null;
        }
        #endregion

        #region Routing (Distance and Time)
        /// <summary>
        
        
                    /// </summary>
        public static async Task<double?> GetRealDistanceAsync(double latSrc, double lonSrc, double latDest, double lonDest, string mode = "driving")
        {
           
            var key = (mode, latSrc, lonSrc, latDest, lonDest);
            if (s_distanceCache.TryGetValue(key, out var cachedDistance)) return cachedDistance; 

            try
            {
                string url = $"http://router.project-osrm.org/route/v1/{mode}/{lonSrc},{latSrc};{lonDest},{latDest}?overview=false";

                HttpResponseMessage response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode) return null;

                string jsonResponse = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonResponse);

                
                var route = doc.RootElement.GetProperty("routes")[0];
                double distanceInMeters = route.GetProperty("distance").GetDouble();
                double distanceInKm = distanceInMeters / 1000.0;

                
                 s_distanceCache.TryAdd(key, distanceInKm); 
                return distanceInKm;
            }
            catch { return null; }
        }
        #endregion

        #region Existing ToStringProperty
        public static string ToStringProperty<T>(this T t)
        {
            
            if (t == null) return "null";
            var type = t.GetType();
            var properties = type.GetProperties();
            var result = new StringBuilder();
            foreach (var prop in properties)
            {
                var value = prop.GetValue(t);
                if (value is System.Collections.IEnumerable enumerable && value is not string)
                {
                    result.AppendLine($"{prop.Name}: [");
                    foreach (var item in enumerable) result.AppendLine($"  {item},");
                    result.AppendLine("]");
                }
                else result.AppendLine($"{prop.Name}: {value}");
            }
            return result.ToString();
        }
        #endregion
    }
}
