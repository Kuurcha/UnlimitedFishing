using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace UnlimitedFishing.Content.Items.Furniture
{
    public class ResetMachine : ModItem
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
            Item.value = 10000;
            Item.createTile = Mod.Find<ModTile>("ResetMachineTile").Type;
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.GoldBar, 20)
                .AddIngredient(ItemID.Diamond, 1)
                .AddIngredient(ItemID.Goldfish, 1)
                .AddTile(TileID.WorkBenches)
                .Register();

            CreateRecipe()
               .AddIngredient(ItemID.PlatinumBar, 20)
               .AddIngredient(ItemID.Diamond, 1)
               .AddIngredient(ItemID.Goldfish, 1)
               .AddTile(TileID.WorkBenches)
               .Register();
        }


    }
}
