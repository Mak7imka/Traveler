using System;
using System.Collections.Generic;

namespace Travelling
{
    public class Traveler : ICloneable 
    {
        private string name;
        private string currentLocation;
        private List<string> route = new List<string>();

        
        public Traveler(string name)
        {
            this.name = name;
            this.currentLocation = "";
        }

        public string GetName()
        {
            return name;
        }

        private string FormatSingleWordTitleCase(string input)
        {
            if (input == null || input.Length == 0)
            {
                return "";
            }

            string temp = "";
            bool capitalizeNext = true; 

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                if (c == ' ')
                {
                    temp += c;
                    capitalizeNext = true;
                }
                else if (capitalizeNext)
                {
                    temp += Char.ToUpper(c); 
                    capitalizeNext = false;
                }
                else
                {
                    temp += Char.ToLower(c); 
                }
            }
            return temp;
        }

        public void SetLocation(string location)
        {
            this.currentLocation = location;
        }
        
        public string GetLocation()
        {
            if (this.currentLocation == null || this.currentLocation.Length == 0)
            {
                return "";
            }
            return FormatSingleWordTitleCase(this.currentLocation);
        }

        public string GetRoute()
        {
            if (route.Count == 0)
            {
                return "";
            }
            return string.Join(" -> ", route);
        }
        public void AddCity(string city)
        {
            if (string.IsNullOrEmpty(city))
            {
                throw new Exception("City name cannot be null or empty."); 
            }

            string formattedCity = FormatSingleWordTitleCase(city);
            route.Add(formattedCity); 
        }

        public void ClearRoute() { route.Clear(); }
        public int GetStopCount() { return route.Count; }
        public bool HasCity(string city) { string searchCity = FormatSingleWordTitleCase(city); return route.Contains(searchCity); }
        public void SortRoute() { route.Sort(); }
        public bool RemoveCity(string city) { string cityToRemove = FormatSingleWordTitleCase(city); return route.Remove(cityToRemove); }
        public string? GetNextStop() { return route.Count == 0 ? null : route[0]; }
        public string this[int index] { get { return route[index]; } }
        public override string ToString() { return $"Traveler: {this.GetName()} | Location: {this.GetLocation()} | Route: {this.GetRoute()}"; }
        public override bool Equals(object? obj) { return this == (obj as Traveler); }
        public override int GetHashCode() { unchecked { int hash = 17; hash = hash * 23 + (name != null ? name.GetHashCode() : 0); hash = hash * 23 + (currentLocation != null ? FormatSingleWordTitleCase(currentLocation).GetHashCode() : 0); return hash; } }
        public static bool operator ==(Traveler? a, Traveler? b)
        {
            if (ReferenceEquals(a, null)) return ReferenceEquals(b, null);
            if (ReferenceEquals(b, null)) return false;
            return a.GetName().Equals(b.GetName()) && a.GetLocation().Equals(b.GetLocation());
        }
        public static bool operator !=(Traveler? a, Traveler? b) { return !(a == b); }
        public object Clone() 
        {
            Traveler newTraveler = (Traveler)this.MemberwiseClone();
            newTraveler.route = new List<string>();
            this.route.ForEach(city => { newTraveler.route.Add(city); });
            return newTraveler;
        }
    }
}
