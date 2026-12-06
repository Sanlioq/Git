using System.Collections.Generic;
using System.Text;

namespace Prototype
{
    public class GameMap : MapPrototype
    {
        private List<string> enemies = new List<string>();
        private List<string> items = new List<string>();
        private List<string> obstacles = new List<string>();

        public GameMap() : base()
        {
        }

        public GameMap(GameMap source) : base(source)
        {
            this.enemies = new List<string>(source.enemies);
            this.items = new List<string>(source.items);
            this.obstacles = new List<string>(source.obstacles);
        }

        public override MapPrototype Clone()
        {
            return new GameMap(this);
        }

        public void SetEnemies(List<string> e) { enemies = new List<string>(e); }
        public void SetItems(List<string> i) { items = new List<string>(i); }
        public void SetObstacles(List<string> o) { obstacles = new List<string>(o); }

        public List<string> GetEnemies() { return enemies; }
        public List<string> GetItems() { return items; }
        public List<string> GetObstacles() { return obstacles; }

        public void AddEnemy(string enemy)
        {
            if (!string.IsNullOrWhiteSpace(enemy))
            {
                enemies.Add(enemy.Trim());
            }
        }

        public void AddItem(string item)
        {
            if (!string.IsNullOrWhiteSpace(item))
            {
                items.Add(item.Trim());
            }
        }

        public string GetListTitle()
        {
            string t = string.IsNullOrWhiteSpace(terrain) ? "Без рельєфу" : terrain;
            return $"{name} [{t}]";
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Назва: {name}");
            sb.AppendLine($"Рельєф: {(string.IsNullOrWhiteSpace(terrain) ? "Не вказано" : terrain)}");
            sb.AppendLine($"Точка спавну: {(string.IsNullOrWhiteSpace(spawnPoint) ? "Не вказано" : spawnPoint)}");
            sb.AppendLine($"Вороги: {(enemies.Count > 0 ? string.Join(", ", enemies) : "Немає")}");
            sb.AppendLine($"Предмети: {(items.Count > 0 ? string.Join(", ", items) : "Немає")}");
            sb.AppendLine($"Перешкоди: {(obstacles.Count > 0 ? string.Join(", ", obstacles) : "Немає")}");
            return sb.ToString();
        }
    }
}
