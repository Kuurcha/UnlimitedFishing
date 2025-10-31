using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using static UnlimitedFishing.UnlimitedFishing;

namespace UnlimitedFishing.Content.Tiles
{
    public class ResetMachine : ModTile
    {
        public override void SetStaticDefaults()
        {
            // Properties
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            DustType = DustID.Silver;


            // Placement
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
            TileObjectData.newTile.Width = 2;
            TileObjectData.newTile.Height = 2;
            TileObjectData.newTile.Origin = new Point16(0, 1);
            TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 18 };
            TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
            TileObjectData.addTile(Type);

            // Etc
            AddMapEntry(new Color(200, 200, 200), Language.GetText("ItemName.GrandfatherClock"));
        }

        public override bool RightClick(int i, int j)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                bool hasCompletedAQuest = Main.anglerQuestFinished;

                if (!hasCompletedAQuest)
                {
                    Main.NewText("Finish your quest first!", Color.Red);
                    return true;
                }

                ModPacket packet = Mod.GetPacket();
                packet.Write((byte)MessageType.TriggerAnglerReset);
                packet.Write(hasCompletedAQuest);
                packet.Send();
            }
            else
            {

                Main.AnglerQuestSwap();
                Main.NewText("Fishing quest reset", Color.LightGreen);
            }
            return true;
        }

        public override void MouseOver(int i, int j)
        {
            Player player = Main.LocalPlayer;
            player.cursorItemIconEnabled = true;
            player.cursorItemIconID = ModContent.ItemType<Items.Furniture.ResetMachineItem>();
        }
    }
}
