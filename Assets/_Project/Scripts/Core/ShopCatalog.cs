using UnityEngine;

namespace RewindHeist
{
    public enum ShopKind
    {
        Gadget,
        Skin,
        Trail
    }

    /// <summary>One thing you can buy in the shop.</summary>
    public class ShopItem
    {
        public string Id;
        public string Name;
        public string Description;
        public int Price;
        public ShopKind Kind;
        public Color Color;
    }

    /// <summary>
    /// Everything that is sold in the shop. Coins come from stars and memory shards (see SaveSystem).
    /// Prices of 0 mean the item is owned from the start.
    /// </summary>
    public static class ShopCatalog
    {
        public const string DashId = "dash";
        public const string DefaultSkin = "classic";
        public const string DefaultTrail = "violet";

        public static readonly ShopItem[] Items =
        {
            new ShopItem { Id = DashId, Name = "ROCKET DASH", Description = "SHIFT: dash forward, once per jump. Clones copy it!", Price = 150, Kind = ShopKind.Gadget, Color = new Color(0.5f, 0.9f, 1f) },
            new ShopItem { Id = DefaultSkin, Name = "CLASSIC", Description = "The original thief.", Price = 0, Kind = ShopKind.Skin, Color = Color.white },
            new ShopItem { Id = "rose", Name = "ROSE", Description = "Pink suit.", Price = 60, Kind = ShopKind.Skin, Color = new Color(1f, 0.55f, 0.75f) },
            new ShopItem { Id = "lime", Name = "LIME", Description = "Toxic green suit.", Price = 60, Kind = ShopKind.Skin, Color = new Color(0.6f, 1f, 0.4f) },
            new ShopItem { Id = "flame", Name = "FLAME", Description = "Hot orange suit.", Price = 90, Kind = ShopKind.Skin, Color = new Color(1f, 0.55f, 0.25f) },
            new ShopItem { Id = "shadow", Name = "SHADOW", Description = "Stealth black suit.", Price = 90, Kind = ShopKind.Skin, Color = new Color(0.42f, 0.42f, 0.55f) },
            new ShopItem { Id = "gold", Name = "GOLDEN", Description = "For true master thieves.", Price = 200, Kind = ShopKind.Skin, Color = new Color(1f, 0.85f, 0.3f) },
            new ShopItem { Id = DefaultTrail, Name = "VIOLET TRAIL", Description = "Classic clone afterimage.", Price = 0, Kind = ShopKind.Trail, Color = new Color(0.7f, 0.5f, 1f) },
            new ShopItem { Id = "ice", Name = "ICE TRAIL", Description = "Clones leave frosty echoes.", Price = 50, Kind = ShopKind.Trail, Color = new Color(0.5f, 0.9f, 1f) },
            new ShopItem { Id = "fire", Name = "FIRE TRAIL", Description = "Clones leave burning echoes.", Price = 50, Kind = ShopKind.Trail, Color = new Color(1f, 0.5f, 0.2f) },
            new ShopItem { Id = "toxic", Name = "TOXIC TRAIL", Description = "Clones leave green echoes.", Price = 50, Kind = ShopKind.Trail, Color = new Color(0.5f, 1f, 0.4f) },
            new ShopItem { Id = "gold_trail", Name = "GOLD TRAIL", Description = "Shiny golden echoes.", Price = 120, Kind = ShopKind.Trail, Color = new Color(1f, 0.85f, 0.3f) }
        };

        public static ShopItem Find(string id)
        {
            foreach (ShopItem item in Items)
            {
                if (item.Id == id)
                {
                    return item;
                }
            }

            return null;
        }

        public static Color ColorOf(string id, Color fallback)
        {
            ShopItem item = Find(id);
            return item != null ? item.Color : fallback;
        }
    }
}
