using Microsoft.Xna.Framework;
using System.IO;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace UnlimitedFishing
{
    // Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
    public class UnlimitedFishing : Mod
    {

        //UnlimitedFishing()
        //{
        //    base.ContentAutoloadingEnabled = true;
        //    base.GoreAutoloadingEnabled = true;
        //}
        public override void Load()
        {

        }

        public enum MessageType : byte
        {
            TriggerAnglerReset
        }

        public override void HandlePacket(BinaryReader reader, int whoAmI)
        {
            MessageType msgType = (MessageType)reader.ReadByte();
            switch (msgType)
            {
                case MessageType.TriggerAnglerReset:
                    {
                        bool hasCompletedAQuest = reader.ReadBoolean();
                        Main.AnglerQuestSwap();
                        string msg = "Fishing quest reset by a player!";
                        Color color = Color.LightGreen;

                        if (Main.netMode == NetmodeID.Server)
                        {

                            ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(msg), color);
                        }
                        else
                        {
                            Main.NewText(msg, color);
                        }
                        break;
                    }
            }
        }

    }
}
