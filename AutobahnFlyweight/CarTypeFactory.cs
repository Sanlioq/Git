using System;
using System.Collections.Generic;

namespace AutobahnFlyweight
{
    public class CarTypeFactory
    {
        private readonly Dictionary<string, CarType> cache = new Dictionary<string, CarType>();

        public CarType GetCarType(string key)
        {
            if (!cache.TryGetValue(key, out CarType? type))
            {
                type = key switch
                {
                    "Sedan" => new SedanType(),
                    "Truck" => new TruckType(),
                    "Bus" => new BusType(),
                    "Sport" => new SportCarType(),
                    _ => new SedanType()
                };
                cache[key] = type;
            }
            return type;
        }

        public int GetCachedCount()
        {
            return cache.Count;
        }

        public void Clear()
        {
            foreach (CarType type in cache.Values)
            {
                type.Dispose();
            }
            cache.Clear();
        }
    }
}
