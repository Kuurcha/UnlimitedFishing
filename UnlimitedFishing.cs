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
                        // This is coming from a client, so server should handle the logic
                        // Optionally read coordinates or context if needed:
                        bool hasCompletedAQuest = reader.ReadBoolean();


                        // Perform the action on server
                        Main.AnglerQuestSwap();

                        // Broadcast a message / text to all players
                        string msg = "Fishing quest reset by a player!";
                        Color color = Color.LightGreen;
                        // If server, use NetMessage / Mod packet to send the text
                        if (Main.netMode == NetmodeID.Server)
                        {
                            // Send to all clients the message
                            ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(msg), color);
                        }
                        else
                        {
                            // If single player, just show it
                            Main.NewText(msg, color);
                        }
                        break;
                    }
            }
        }

    }
}
