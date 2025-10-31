using Terraria.GameContent.Creative;
using Terraria.ModLoader;

namespace UnlimitedFishing.Content.Items.Furniture
{
    public class ResetMachineItem : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 22;
            Item.maxStack = 99;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = 1;
            Item.consumable = true;
            Item.value = 0;
            Item.createTile = Mod.Find<ModTile>("ResetMachine").Type;
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }



    }
}
