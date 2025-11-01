using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using UnlimitedFishing.Content.Items.Furniture;

namespace UnlimitedFishing.FishingClasses
{
    public class FishingPlayer : ModPlayer
    {
        private bool _resetMachineAquired;

        public bool ResetMachineAquired
        {
            get => _resetMachineAquired;
            set
            {
                if (value == _resetMachineAquired)
                    return;
                _resetMachineAquired = value;
            }
        }

        public override void SaveData(TagCompound tag)
        {
            tag["ResetMachineAquired"] = _resetMachineAquired;
        }

        public override void LoadData(TagCompound tag)
        {
            _resetMachineAquired = tag.GetBool("ResetMachineAquired");
        }

        public override void AnglerQuestReward(float rareMultiplier, List<Item> rewardItems)
        {

            int anglerId = NPC.FindFirstNPC(NPCID.Angler);
            if (!this._resetMachineAquired)
            {
                if (anglerId >= 0)
                {
                    NPC angler = Main.npc[anglerId];

                    int itemType = ModContent.ItemType<ResetMachine>();
                    Player.QuickSpawnItem(new EntitySource_Gift(angler), itemType, 1);
                    _resetMachineAquired = true;
                }
            }


            base.AnglerQuestReward(rareMultiplier, rewardItems);
        }
    }
}
