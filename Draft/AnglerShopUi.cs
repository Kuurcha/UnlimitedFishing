//using Microsoft.Xna.Framework;
//using Terraria;
//using Terraria.Audio;
//using Terraria.ID;
//using Terraria.UI;

//namespace UnlimitedFishing.Draft
//{
//    internal class AnglerShopUi : UIState
//    {

//        private bool focused;
//        public override void Update(GameTime gameTime)
//        {
//            this.Update(gameTime);
//            if (focused && Main.mouseLeft)
//            {
//                OpenShop("Terraria/Angler/Shop");
//            }

//        }

//        internal static void OpenShop(string name)
//        {

//            Main.playerInventory = true;
//            Main.stackSplit = 9999;
//            Main.npcChatText = "";
//            Main.SetNPCShopIndex(1);
//            Main.instance.shop[Main.npcShop].SetupShop(name, Main.LocalPlayer.TalkNPC);
//            SoundEngine.PlaySound(SoundID.MenuTick, null, null);
//        }
//    }
//}
