using System;
using System.Collections.Generic;

namespace Survival
{
    public enum Item { Wood, Stone, Fiber, Axe, Bandage }

    public sealed class Crafting
    {
        private readonly Dictionary<Item, int> stock = new Dictionary<Item, int>();
        public const int Capacity = 16;
        public int Used { get; private set; }

        public int Count(Item item) => stock.TryGetValue(item, out int count) ? count : 0;

        public bool Discard(Item item)
        {
            if (Count(item) == 0) return false;
            Change(item, -1);
            return true;
        }

        public bool Gather(Item item, int quantity)
        {
            if (!Enum.IsDefined(typeof(Item), item) || quantity <= 0 || quantity > Capacity - Used) return false;
            Change(item, quantity);
            return true;
        }

        public bool Craft(Item item)
        {
            if (item == Item.Axe && Count(Item.Wood) >= 2 && Count(Item.Stone) >= 1)
            {
                Change(Item.Wood, -2);
                Change(Item.Stone, -1);
            }
            else if (item == Item.Bandage && Count(Item.Fiber) >= 2)
            {
                Change(Item.Fiber, -2);
            }
            else return false;

            Change(item, 1);
            return true;
        }

        private void Change(Item item, int quantity)
        {
            stock[item] = Count(item) + quantity;
            Used += quantity;
        }
    }
}
