using System.Collections.Generic;
using UnityEngine;
using MinecraftUltimate.World;

namespace MinecraftUltimate.Inventory
{
    [System.Serializable]
    public class ItemStack { public string ItemId, DisplayName; public BlockType AssociatedBlock; public int Count, MaxStack = 64; }

    public class InventorySystem : MonoBehaviour
    {
        public int SelectedHotbarIndex = 0;
        public List<ItemStack> Slots = new List<ItemStack>();
        private void Awake()
        {
            Slots.Add(new ItemStack { ItemId = "concrete_modern", DisplayName = "Modern Concrete", AssociatedBlock = BlockType.ConcreteModern, Count = 64 });
            Slots.Add(new ItemStack { ItemId = "reinforced_glass", DisplayName = "Skyscraper Glass", AssociatedBlock = BlockType.ReinforcedGlass, Count = 64 });
            Slots.Add(new ItemStack { ItemId = "solar_panel", DisplayName = "Solar Panel", AssociatedBlock = BlockType.SolarPanelBlock, Count = 16 });
        }
        private void Update() { for (int i = 0; i < 9; i++) if (Input.GetKeyDown(KeyCode.Alpha1 + i)) SelectedHotbarIndex = i; }
        public BlockType GetSelectedBlockType() => (SelectedHotbarIndex < Slots.Count && Slots[SelectedHotbarIndex].AssociatedBlock != BlockType.Air) ? Slots[SelectedHotbarIndex].AssociatedBlock : BlockType.ConcreteModern;
    }
}
