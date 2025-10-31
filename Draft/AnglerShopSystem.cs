//using System.Collections.Generic;
//using Terraria;
//using Terraria.ModLoader;

//namespace UnlimitedFishing.Draft
//{
//    internal class AnglerShopSystem : ModSystem
//    {
//        private static readonly NPCShop anglerShop = new NPCShop(369, "Reset Shop");


//        /// <summary>
//        /// Price in copper coins
//        /// </summary>
//        public static Dictionary<string, int> GlobalSettings = new Dictionary<string, int>
//        {
//            { "Reset Machine", 10000 },
//        };

//        public override void PostSetupContent()
//        {
//            AddItemToShop(anglerShop, 184, 2);
//        }

//        private static void AddItemToShop(NPCShop shop, short id, int price, params Condition[] conditions)
//        {


//            Item item = new Item(id, 1, 0)
//            {
//                value = price
//            };
//            shop.Add(item, conditions);
//        }

//        public static NPCShop GetAnglerShop()
//        {
//            return anglerShop;
//        }

//    }
//}
