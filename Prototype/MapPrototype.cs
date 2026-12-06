namespace Prototype
{
    public abstract class MapPrototype
    {
        protected string name = "";
        protected string terrain = "";
        protected string spawnPoint = "";

        public MapPrototype()
        {
            name = "Нова карта";
        }

        public MapPrototype(MapPrototype source)
        {
            this.name = source.name;
            this.terrain = source.terrain;
            this.spawnPoint = source.spawnPoint;
        }

        public abstract MapPrototype Clone();

        public string GetName() { return name; }
        public void SetName(string n) { name = n; }

        public string GetTerrain() { return terrain; }
        public void SetTerrain(string t) { terrain = t; }

        public string GetSpawnPoint() { return spawnPoint; }
        public void SetSpawnPoint(string s) { spawnPoint = s; }
    }
}
