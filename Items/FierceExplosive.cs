using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.WorldBuilding;

namespace BoBoPlatform.Items
{
	public enum SlopeTypeEnum//Example Mod里有提到枚举: Enum members can be individually labeled as well: [LabelKey("$Mods.ExampleMod.Configs.SampleEnum.Strange.Label")]
	{
		[LabelKey("$Mods.BoBo.Content.Items.Consumables.SlopeTypeEnum.Solid.Label")]
		Solid,
		[LabelKey("$Mods.BoBo.Content.Items.Consumables.SlopeTypeEnum.SolidDownLeft.Label")]
		SlopeDownLeft,
		[LabelKey("$Mods.BoBo.Content.Items.Consumables.SlopeTypeEnum.SolidDownRigh.Label")]
		SlopeDownRight,
		[LabelKey("$Mods.BoBo.Content.Items.Consumables.SlopeTypeEnum.SolidUpLeft.Label")]
		SlopeUpLeft,
		[LabelKey("$Mods.BoBo.Content.Items.Consumables.SlopeTypeEnum.SolidUpRight.Label")]
		SlopeUpRight
    }
    public enum PlatformTypeEnum//同上，能选择平台样式
    {
        [LabelKey("$Mods.BoBo.Content.Items.Consumables.PlatformTypeEnum.Red.Label")]
        [DefaultValue(ItemID.TeamBlockRedPlatform)]
        RedPlatform,
        [LabelKey("$Mods.BoBo.Content.Items.Consumables.PlatformTypeEnum.Green.Label")]
        [DefaultValue(ItemID.TeamBlockGreenPlatform)]
        GreenPlatform,
        [LabelKey("$Mods.BoBo.Content.Items.Consumables.PlatformTypeEnum.Blue.Label")]
        [DefaultValue(ItemID.TeamBlockBluePlatform)]
        BluePlatform,
        [LabelKey("$Mods.BoBo.Content.Items.Consumables.PlatformTypeEnum.Yellow.Label")]
        [DefaultValue(ItemID.TeamBlockYellowPlatform)]
        YellowPlatform,
        [LabelKey("$Mods.BoBo.Content.Items.Consumables.PlatformTypeEnum.Pink.Label")]
        [DefaultValue(ItemID.TeamBlockPinkPlatform)]
        PinkPlatform,
        [LabelKey("$Mods.BoBo.Content.Items.Consumables.PlatformTypeEnum.White.Label")]
        [DefaultValue(ItemID.TeamBlockWhitePlatform)]
        WhitePlatform
    }
    public class FierceExplosiveConfig : ModConfig//模组配置
	{
		public override ConfigScope Mode => ConfigScope.ClientSide;

		[Label("左右宽度")]
		[Tooltip("清除区域宽度（左右各一半）")]
		[Range(0, 1500)]
		[DefaultValue(600)]
		public int Width;

		[Label("平台间隔")]
		[Tooltip("平台间垂直间隔")]
		[Range(0, 100)]
		[DefaultValue(50)]
		public int PlatformSpacing;

		[Label("清除高度")]
		[Tooltip("清除区域向上清除的高度")]
		[Range(0, 8400)]
		[DefaultValue(600)]
		public int ClearHeight;

		[Label("斜坡类型")]
		[Tooltip("设置平台斜坡形态")]
		[DefaultValue(SlopeType.Solid)]
		[Slider, DrawTicks]
		public SlopeType SlopeTypeSlider;

		[Label("是否炸毁墙体")]
		[Tooltip("启用后，爆炸将同时清除墙体")]
		[DefaultValue(true)]
		public bool ExplodeWall;

        [Label("平台类型")]
        [Tooltip("设置生成的平台类型")]
        [DefaultValue(PlatformTypeEnum.BluePlatform)]
        [Slider, DrawTicks]
        public PlatformTypeEnum PlatformType;
    }
    public class FierceExplosive : ModItem//破坏地形的炸弹
	{
		public override string Texture => "BoBoPlatform/Items/" + Name;
		public override void SetDefaults()
		{
			Item.CloneDefaults(ItemID.StickyBomb);
			Item.width = 40;
			Item.height = 48;
			Item.shoot = ModContent.ProjectileType<FierceExplosiveProjectile>();
			Item.damage = 0;
		}
		//直接在鼠标位置生成弹幕
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 mouseWorld = Main.MouseWorld;//获取鼠标在世界中的位置
			Projectile.NewProjectile(source, mouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);//直接在鼠标位置创建弹幕，不发射
			return false;
		}
		public override void AddRecipes()
		{
			CreateRecipe(9999).AddRecipeGroup("BoBoPlatform.TeamBlockRecipeGroup", 1).AddTile(TileID.WorkBenches).Register();
		}
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            var config = ModContent.GetInstance<FierceExplosiveConfig>();
            for (int i = 0; i < tooltips.Count; i++)//找到默认描述行并替换
            {
                if (tooltips[i].Name == "Tooltip0" || tooltips[i].Mod == "Terraria")
                {
                    //在这修改默认描述
                }
            }
            //添加配置信息的 Tooltip
            tooltips.Add(new TooltipLine(Mod, "ConfigInfo",
                $"[c/FFFFFF:当前配置:]"));
            tooltips.Add(new TooltipLine(Mod, "ConfigWidth",
                $"[c/FFFFFF:• 宽度: {config.Width} 格]"));
            tooltips.Add(new TooltipLine(Mod, "ConfigSpacing",
                $"[c/FFFFFF:• 平台间隔: {config.PlatformSpacing} 格]"));
            tooltips.Add(new TooltipLine(Mod, "ConfigHeight",
                $"[c/FFFFFF:• 清除高度: {config.ClearHeight} 格]"));
            string SlopeTypeText = GetSlopeTypeText(config.SlopeTypeSlider);
            tooltips.Add(new TooltipLine(Mod, "ConfigSlope",
                $"[c/FFFFFF:• 斜坡类型: {SlopeTypeText}]"));
            string WallText = config.ExplodeWall ? "已启用" : "已禁用";
            tooltips.Add(new TooltipLine(Mod, "ConfigWall",
                $"[c/FFFFFF:• 墙体破坏: {WallText}]"));
            string PlatformTypeText = GetPlatformTypeText(config.PlatformType);
            tooltips.Add(new TooltipLine(Mod, "ConfigPlatform",
                $"[c/FFFFFF:• 平台类型: {PlatformTypeText}]"));
            tooltips.Add(new TooltipLine(Mod, "ConfigHint",
                $"[c/FFFFFF:请在模组配置中自行修改这些设置]"));
        }
        //获取斜坡类型的文本描述
        private string GetSlopeTypeText(SlopeType slopeType)
        {
            return slopeType switch
            {
                SlopeType.Solid => "实心方块",
                SlopeType.SlopeDownLeft => "左下斜坡◺",
                SlopeType.SlopeDownRight => "右下斜坡◿",
                SlopeType.SlopeUpLeft => "左上斜坡◸",
                SlopeType.SlopeUpRight => "右上斜坡◹",
                _ => "实心方块"
            };
        }
        private string GetPlatformTypeText(PlatformTypeEnum platformType)
        {
            return platformType switch
            {
                PlatformTypeEnum.RedPlatform => "红团队平台",
                PlatformTypeEnum.GreenPlatform => "绿团队平台",
                PlatformTypeEnum.BluePlatform => "蓝团队平台",
                PlatformTypeEnum.YellowPlatform => "黄团队平台",
                PlatformTypeEnum.PinkPlatform => "粉团队平台",
                PlatformTypeEnum.WhitePlatform => "白团队平台",
                _ => "蓝团队平台"
            };
        }
    }
	public class PlatformSystem : ModSystem
	{
		public static LocalizedText TeamBlockRecipeGroup =
			Language.GetOrRegister("Mods.BoBoPlatform.TeamBlockRecipeGroup",
				() => $"{Language.GetTextValue("LegacyMisc.37")} 团队块");
		public override void AddRecipeGroups()
		{
			RecipeGroup.RegisterGroup("BoBoPlatform.TeamBlockRecipeGroup", new(() => TeamBlockRecipeGroup.Value,
				ItemID.TeamBlockRed,        //红色团队块
				ItemID.TeamBlockGreen,      //绿色团队块
				ItemID.TeamBlockBlue,       //蓝色团队块
				ItemID.TeamBlockYellow,     //黄色团队块
				ItemID.TeamBlockPink,       //粉色团队块
				ItemID.TeamBlockWhite       //白色团队块
                ));
		}
	}
	public class FierceExplosiveProjectile : ModProjectile//没有创建消耗品的弹幕文件夹，就写这了
	{
		public override string Texture => "BoBoPlatform/Items/" + "FierceExplosive";
		//清除状态变量
		public bool IsClearing = false;
		public int CurrentSegment;
		public int CenterX;
		public int CenterY;
		public const int SubChunkHeight = 5;//每个子块的高度（每帧清除5行，这样不卡）
		public int CurrentSubChunk;
		//配置相关变量，在Modconfig中有
		public int Width;
		public int PlatformSpacing;
		public int ClearHeight;
		public SlopeType SlopeType;
		public bool ExplodeWall;
        public PlatformTypeEnum PlatformType;
        public int HalfWidth => Width / 2;
		public override void SetDefaults()
		{
			Projectile.CloneDefaults(ProjectileID.StickyBomb);
			Projectile.width = 40;
			Projectile.height = 48;
			Projectile.tileCollide = false;//直接在鼠标位置生成
			Projectile.timeLeft = 10;//减少存在时间，立即爆炸
			Projectile.aiStyle = -1;//不使用AI样式
		}
		public override void AI()
		{
			if (Projectile.timeLeft == 9)//第一帧触发爆炸
				Projectile.Kill();
		}
		public override void Kill(int timeLeft)
		{
			var config = ModContent.GetInstance<FierceExplosiveConfig>();//下列每行对应Modconfig中的设置
            Width = config.Width;
			PlatformSpacing = config.PlatformSpacing;
			ClearHeight = config.ClearHeight;
			SlopeType = config.SlopeTypeSlider;
			ExplodeWall = config.ExplodeWall;
            PlatformType = config.PlatformType;
            if (PlatformSpacing < 1) PlatformSpacing = 1;//确保平台间隔至少为1
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
				0, 0, 0, Projectile.owner);//爆炸效果在鼠标位置生成
			Vector2 ExplosionCenter = Projectile.Center;//获取爆炸位置的世界坐标（鼠标位置）
			CenterX = (int)(ExplosionCenter.X / 16);
			CenterY = (int)(ExplosionCenter.Y / 16);
			int MaxHeight = CenterY;//确保清除高度不超过世界顶部
			ClearHeight = Math.Min(ClearHeight, MaxHeight);
			IsClearing = true;//初始化清除状态
			CurrentSegment = 0;
			CurrentSubChunk = 0;
			CreatePlatforms(CenterX, CenterY);//创建平台，一次性完成
		}
		public override void PostAI()
		{
			if (IsClearing)
			{
				CurrentSubChunk++;//移动到下一个小区域
				int SubChunksPerSegment = PlatformSpacing / SubChunkHeight;
				if (CurrentSubChunk >= SubChunksPerSegment)
				{
					CurrentSegment++;//移动到下一个区域
					CurrentSubChunk = 0;
					if (CurrentSegment * PlatformSpacing > ClearHeight)//检查是否完成清除
					{
						IsClearing = false;
						Liquid.QuickWater(0, Main.maxTilesX, Main.maxTilesY);//重置液体物理计算
					}
				}
			}
		}
		public void CreatePlatforms(int CenterX, int CenterY)//根据配置创建平台
        {
            int PlatformTileID = GetPlatformTileID();//获取平台方块ID
            //计算平台起始Y位置
            int StartY = CenterY;
			int EndY = CenterY - ClearHeight;
			if (EndY < 0) EndY = 0;//确保结束位置不低于0
			for (int y = StartY; y >= EndY; y -= PlatformSpacing)//使用平台间隔创建平台
			{
				if (WorldGen.InWorld(CenterX - HalfWidth, y))
				{
					for (int x = CenterX - HalfWidth; x <= CenterX + HalfWidth; x++)//创建平台
					{
						if (WorldGen.InWorld(x, y))
						{
							WorldGen.PlaceTile(x, y, PlatformTileID, forced: true);//放置蓝团队平台
							SetSlope(x, y);//根据配置设置斜坡类型
						}
					}
					ClearAbovePlatform(CenterX, y);//在平台上方清除(PlatformSpacing-1)格
				}
			}
		}
		private int GetPlatformTileID()
		{
			return PlatformType switch
			{
				PlatformTypeEnum.RedPlatform => TileID.TeamBlockRedPlatform,
				PlatformTypeEnum.GreenPlatform => TileID.TeamBlockGreenPlatform,
				PlatformTypeEnum.BluePlatform => TileID.TeamBlockBluePlatform,
				PlatformTypeEnum.YellowPlatform => TileID.TeamBlockYellowPlatform,
				PlatformTypeEnum.PinkPlatform => TileID.TeamBlockPinkPlatform,
				PlatformTypeEnum.WhitePlatform => TileID.TeamBlockWhitePlatform,
				_ => TileID.TeamBlockBluePlatform//默认蓝团队平台
			};
		}

        public void ClearAbovePlatform(int CenterX, int PlatformY)//清除平台上方的区域
        {
			int ClearTop = PlatformY - PlatformSpacing;//清除范围是从平台上方1格到PlatformSpacing格，含平台所在格，否则是PlatformSpacing-1格
            int ClearBottom = PlatformY - 1;//清除底部，不包括平台所在格
            if (ClearTop < 0) ClearTop = 0;//确保不超过世界顶部
			if (ClearBottom < ClearTop) return;//确保范围有效
            if (ExplodeWall)
				WorldUtils.Gen(
				   new Point(CenterX - HalfWidth, ClearTop),
				   new Shapes.Rectangle(Width, ClearBottom - ClearTop + 1),
				   Actions.Chain(
					   new Actions.ClearTile(),
					   new Actions.SetLiquid(LiquidID.Lava, 0),
				       new Actions.ClearWall()
				   )
				);
			else
                WorldUtils.Gen(
					new Point(CenterX - HalfWidth, ClearTop),
				    new Shapes.Rectangle(Width, ClearBottom - ClearTop + 1),
				    Actions.Chain(
				        new Actions.ClearTile(),
				        new Actions.SetLiquid(LiquidID.Lava, 0)
				    )
				);
        }
		public void SetSlope(int x, int y)//配置斜坡类型
		{
			Console.WriteLine($"当前斜坡类型: {SlopeType}");
			switch (SlopeType)
			{
				case SlopeType.Solid://实心物块，不需要设置斜坡
					break;
				case SlopeType.SlopeDownLeft:
					WorldGen.SlopeTile(x, y, (int)SlopeType.SlopeDownLeft);
					break;
				case SlopeType.SlopeDownRight:
					WorldGen.SlopeTile(x, y, (int)SlopeType.SlopeDownRight);
					break;
				case SlopeType.SlopeUpLeft:
					WorldGen.SlopeTile(x, y, (int)SlopeType.SlopeUpLeft);
					break;
				case SlopeType.SlopeUpRight:
					WorldGen.SlopeTile(x, y, (int)SlopeType.SlopeUpRight);
					break;
				default:
					WorldGen.PoundTile(x, y);//默认使用锤子设置
					break;
			}
		}
	}
}
//原版炸弹检查
/*
if (ExplodeWall)
{
    //计算清除区域的圆形范围
    int MinTileX = CenterX - HalfWidth;  //清除区域左侧边界
    int MaxTileX = CenterX + HalfWidth;  //清除区域右侧边界
    int MinTileY = CenterY - ClearHeight;//清除区域顶部边界
    int MaxTileY = CenterY;              //清除区域底部边界
    Utils.ClampWithinWorld(ref MinTileX, ref MinTileY, ref MaxTileX, ref MaxTileY);//约束在世界范围内
    int explosionRadius = Math.Max(Width, ClearHeight) / 2;
    bool shouldExplodeWalls = Projectile.ShouldWallExplode(Projectile.Center, explosionRadius, MinTileX, MaxTileX, MinTileY, MaxTileY);//是否能破坏的检测
    Projectile.ExplodeTiles(Projectile.Center, explosionRadius, MinTileX, MaxTileX, MinTileY, MaxTileY, shouldExplodeWalls);//执行原版爆炸逻辑
}*/
//未见此方块
/*
//ItemID.TeamBlockRedVariant,        //暗淡红色团队块
//ItemID.TeamBlockGreenVariant,      //暗淡绿色团队块
//ItemID.TeamBlockBlueVariant,       //暗淡蓝色团队块
//ItemID.TeamBlockYellowVariant,     //暗淡黄色团队块
//ItemID.TeamBlockPinkVariant,       //暗淡粉色团队块
//ItemID.TeamBlockWhiteVariant       //暗淡白色团队块
*/