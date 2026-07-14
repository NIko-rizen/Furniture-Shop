using ecommerce.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ecommerce.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        if (await db.Categories.AnyAsync())
            return;

        var categories = new List<Category>
        {
            new() { Name = "リビング", Slug = "living-room", Description = "洗練されたリビング空間を演出する、プレミアムソファ・コーヒーテーブル・シェルフ。", ImageUrl = "/images/collections/living-room.jpg" },
            new() { Name = "寝室", Slug = "bedroom", Description = "ミニマルで上質なベッド・ナイトスタンド・ワードローブ。", ImageUrl = "/images/collections/bedroom.jpg" },
            new() { Name = "ダイニング", Slug = "dining", Description = "エレガントなダイニングテーブル・チェア・収納家具。", ImageUrl = "/images/collections/dining.jpg" },
            new() { Name = "オフィス", Slug = "office", Description = "機能性とデザインを兼ね備えたデスク・チェア・シェルフ。", ImageUrl = "/images/collections/office.jpg" },
            new() { Name = "バスルーム", Slug = "bathroom", Description = "ラグジュアリーな洗面台・ミラー・バスアクセサリー。", ImageUrl = "/images/collections/bathroom.jpg" },
            new() { Name = "照明", Slug = "lighting", Description = "空間を彩るデザイナーズペンダント・フロアランプ・ブラケット。", ImageUrl = "/images/collections/lighting.jpg" },
            new() { Name = "デコレーション", Slug = "decor", Description = "セラミック花瓶・テキスタイル・アートプリント・アクセントアイテム。", ImageUrl = "/images/collections/decor.jpg" }
        };

        db.Categories.AddRange(categories);
        await db.SaveChangesAsync();

        var products = new List<Product>
        {
            // Living Room (6)
            new() { Name = "雲 3人掛けソファ", CategoryId = categories[0].Id, Price = 298000m, Stock = 6, Weight = 52.0m, Dimensions = "210 x 90 x 75 cm", Description = "チャコールウール混紡生地を使用したふかふかの3人掛けソファ。スリムなオーク脚とフェザーダウンクッション付き。", Material = "ウール混紡", Color = "チャコール", IsActive = true, IsFeatured = true },
            new() { Name = "白 マーブルコーヒーテーブル", CategoryId = categories[0].Id, Price = 148000m, Stock = 10, Weight = 38.0m, Dimensions = "120 x 60 x 38 cm", Description = "イタリアン・カラーラ大理石の天板をブラッシュドブラスベースに載せた、隠れ収納シェルフ付き。", Material = "大理石", Color = "ホワイト", IsActive = true, IsFeatured = true },
            new() { Name = "林 ラウンジチェア", CategoryId = categories[0].Id, Price = 198000m, Stock = 4, Weight = 18.0m, Dimensions = "80 x 75 x 70 cm", Description = "一枚革のタンレザーを使用した彫刻的なラウンジチェア。曲線的な合板シェル。", Material = "レザー", Color = "タン", IsActive = true },
            new() { Name = "障子 ルームディバイダー", CategoryId = categories[0].Id, Price = 88000m, Stock = 7, Weight = 12.0m, Dimensions = "150 x 3 x 170 cm", Description = "3連パネルの間仕切り。和紙とダークオークフレーム、柔らかな拡散光。", Material = "和紙", Color = "ナチュラル", IsActive = true },
            new() { Name = "旅 ネスティングテーブル（3脚セット）", CategoryId = categories[0].Id, Price = 72000m, Stock = 11, Weight = 9.0m, Dimensions = "50 x 35 x 45 cm（最大）", Description = "非対称シェイプが特徴のラッカー加工ウォールナット製ネスティングテーブル3脚セット。", Material = "ウッド", Color = "ウォールナット", IsActive = true },
            new() { Name = "霞 ウールラグ", CategoryId = categories[0].Id, Price = 168000m, Stock = 3, Weight = 14.0m, Dimensions = "200 x 300 cm", Description = "ニュージーランドウール使用のハンドタフトラグ。繊細なグラデーショングレー柄。", Material = "ウール", Color = "グレー", IsActive = true, IsFeatured = true },

            // Bedroom (6)
            new() { Name = "空 プラットフォームベッド", CategoryId = categories[1].Id, Price = 268000m, Stock = 5, Weight = 62.0m, Dimensions = "200 x 160 x 35 cm", Description = "無垢ウォールナット製のクイーンサイズプラットフォームベッド。フローティングヘッドボードとLED内蔵。", Material = "ウッド", Color = "ウォールナット", IsActive = true, IsFeatured = true },
            new() { Name = "月 ナイトスタンド", CategoryId = categories[1].Id, Price = 68000m, Stock = 14, Weight = 11.0m, Dimensions = "45 x 38 x 55 cm", Description = "ソフトクローズ引き出し1杯とオープン収納付きのミニマルナイトスタンド。", Material = "ウッド", Color = "ウォールナット", IsActive = true },
            new() { Name = "雪 スライディング4ドアワードローブ", CategoryId = categories[1].Id, Price = 398000m, Stock = 3, Weight = 88.0m, Dimensions = "200 x 60 x 210 cm", Description = "マットラッカー仕上げの4枚引き戸ワードローブ。内部照明と姿見付き。", Material = "ウッド", Color = "ホワイト", IsActive = true },
            new() { Name = "風 ドレッシングテーブル", CategoryId = categories[1].Id, Price = 158000m, Stock = 6, Weight = 22.0m, Dimensions = "110 x 45 x 75 cm", Description = "LEDミラー一体型のドレッシングテーブル。スモークオーク材の3段引出し。", Material = "ウッド", Color = "オーク", IsActive = true },
            new() { Name = "星 テーブルランプ", CategoryId = categories[1].Id, Price = 32000m, Stock = 20, Weight = 1.8m, Dimensions = "25 x 25 x 35 cm", Description = "ハンドブロウのオパールガラステーブルランプ。暖色2700K LED調光機能付き。", Material = "ガラス", Color = "オパール", IsActive = true },
            new() { Name = "森 収納ベンチ", CategoryId = categories[1].Id, Price = 98000m, Stock = 8, Weight = 20.0m, Dimensions = "110 x 40 x 45 cm", Description = "ベージュリネン張りの収納ベンチ。跳ね上げ蓋と籐のサイドパネル。", Material = "ファブリック", Color = "ベージュ", IsActive = true },

            // Dining (6)
            new() { Name = "風 伸長式ダイニングテーブル", CategoryId = categories[2].Id, Price = 328000m, Stock = 4, Weight = 55.0m, Dimensions = "180 x 90 x 75 cm（260 cmまで伸長）", Description = "無垢アッシュ材のダイニングテーブル。隠し伸長板で最大10名まで対応。", Material = "ウッド", Color = "アッシュ", IsActive = true, IsFeatured = true },
            new() { Name = "鈴 ダイニングチェア（2脚セット）", CategoryId = categories[2].Id, Price = 158000m, Stock = 12, Weight = 9.0m, Dimensions = "52 x 48 x 82 cm（各）", Description = "曲線合板シェルとコニャックレザー座面のダイニングチェア2脚セット。", Material = "レザー", Color = "コニャック", IsActive = true },
            new() { Name = "楽 サイドボード", CategoryId = categories[2].Id, Price = 248000m, Stock = 5, Weight = 42.0m, Dimensions = "160 x 48 x 80 cm", Description = "リブ付きスモークオーク扉、ブラッシュドブラス取手、調節可能シェルフ付きサイドボード。", Material = "ウッド", Color = "オーク", IsActive = true },
            new() { Name = "鳥 バースツール（2脚セット）", CategoryId = categories[2].Id, Price = 118000m, Stock = 9, Weight = 7.0m, Dimensions = "46 x 46 x 75 cm（各）", Description = "ウォールナット製カウンターハイトバースツール。天然ラタンバックレスト。", Material = "ラタン", Color = "ナチュラル", IsActive = true },
            new() { Name = "円相 ラウンドミラー", CategoryId = categories[2].Id, Price = 78000m, Stock = 15, Weight = 6.0m, Dimensions = "直径 90 cm", Description = "大型ラウンド壁掛けミラー。シムブラスフレームと防曇バックライト。", Material = "メタル", Color = "ブラス", IsActive = true },
            new() { Name = "海 リネンテーブルクロス", CategoryId = categories[2].Id, Price = 28000m, Stock = 22, Weight = 0.5m, Dimensions = "150 x 250 cm", Description = "ストーンウォッシュリネン製インディゴブルーのテーブルクロス。手縫い端処理。", Material = "リネン", Color = "インディゴ", IsActive = true },

            // Office (6)
            new() { Name = "奥 電動スタンディングデスク", CategoryId = categories[3].Id, Price = 198000m, Stock = 8, Weight = 38.0m, Dimensions = "140 x 70 x 65-130 cm", Description = "竹材使用のデュアルモーター電動昇降デスク。高さメモリ機能とケーブルトレイ付き。", Material = "竹", Color = "ナチュラル", IsActive = true, IsFeatured = true },
            new() { Name = "風 エルゴノミックチェア", CategoryId = categories[3].Id, Price = 148000m, Stock = 11, Weight = 22.0m, Dimensions = "72 x 72 x 110-125 cm", Description = "メッシュバックのエルゴノミックチェア。4Dアームレスト、ランバーサポート、前傾機構。", Material = "メッシュ", Color = "ブラック", IsActive = true, IsFeatured = true },
            new() { Name = "勝利 トールブックシェルフ", CategoryId = categories[3].Id, Price = 138000m, Stock = 4, Weight = 32.0m, Dimensions = "90 x 38 x 190 cm", Description = "マットブラック鋼鉄製6段本棚。ウォールナット突板棚板。", Material = "メタル", Color = "ブラック", IsActive = true },
            new() { Name = "種 デスクオーガナイザー", CategoryId = categories[3].Id, Price = 22000m, Stock = 30, Weight = 1.2m, Dimensions = "35 x 22 x 18 cm", Description = "竹製デスクオーガナイザー。ペン差し、スマホスタンド、隠し引き出し付き。", Material = "竹", Color = "ナチュラル", IsActive = true },
            new() { Name = "光 LEDタスクランプ", CategoryId = categories[3].Id, Price = 48000m, Stock = 16, Weight = 2.5m, Dimensions = "22 x 22 x 55 cm", Description = "5段階調光LEDタスクランプ。自動調光、ワイヤレス充電ベース付き。", Material = "メタル", Color = "マットブラック", IsActive = true },
            new() { Name = "凪 ローブックシェルフ", CategoryId = categories[3].Id, Price = 78000m, Stock = 7, Weight = 18.0m, Dimensions = "100 x 35 x 75 cm", Description = "ホワイトオーク製3段ローブックシェルフ。斜め脚とミッドセンチュリーデザイン。", Material = "ウッド", Color = "オーク", IsActive = true },

            // Bathroom (6)
            new() { Name = "水 マーブルバニティ", CategoryId = categories[4].Id, Price = 178000m, Stock = 5, Weight = 48.0m, Dimensions = "100 x 50 x 85 cm", Description = "カラーラ大理石の独立型洗面化粧台。陶器製ボウルとソフトクローズ引出し内蔵。", Material = "大理石", Color = "ホワイト", IsActive = true, IsFeatured = true },
            new() { Name = "鏡 LEDミラー", CategoryId = categories[4].Id, Price = 68000m, Stock = 12, Weight = 8.0m, Dimensions = "80 x 60 cm", Description = "タッチコントロール、防曇機能、色温度調節可能なLEDバックライトミラー。", Material = "ガラス", Color = "シルバー", IsActive = true },
            new() { Name = "翠 竹製バスキャディ", CategoryId = categories[4].Id, Price = 18000m, Stock = 25, Weight = 1.5m, Dimensions = "80 x 25 x 6 cm", Description = "伸縮式竹製バスキャディ。ブックスタンド、ワイングラスホルダー、ソープディッシュ付き。", Material = "竹", Color = "ナチュラル", IsActive = true },
            new() { Name = "壺 セラミックソープセット", CategoryId = categories[4].Id, Price = 12000m, Stock = 40, Weight = 0.6m, Dimensions = "10 x 8 x 10 cm（各）", Description = "マットセラミックのポンプボトル2本セット。ソープとローション用。ミニマルなシルエット。", Material = "セラミック", Color = "マットホワイト", IsActive = true },
            new() { Name = "波 タオルセット（4枚組）", CategoryId = categories[4].Id, Price = 24000m, Stock = 35, Weight = 1.8m, Dimensions = "40 x 70 cm（ハンド）/ 70 x 140 cm（バス）", Description = "オーガニックコットン製4枚組タオルセット。チャコール色のワッフル織り。", Material = "コットン", Color = "チャコール", IsActive = true },
            new() { Name = "雲 バスマット", CategoryId = categories[4].Id, Price = 15000m, Stock = 28, Weight = 1.2m, Dimensions = "50 x 80 cm", Description = "快速乾燥マイクロファイバーバスマット。滑り止めゴム裏付き。", Material = "マイクロファイバー", Color = "グレー", IsActive = true },

            // Lighting (6)
            new() { Name = "光 ペンダントライト", CategoryId = categories[5].Id, Price = 48000m, Stock = 9, Weight = 3.0m, Dimensions = "直径 40 x 高さ 30 cm", Description = "ハンドブロウのオパールガラスペンダントライト。ブラッシュドブラス天蓋と150 cm調節可能コード。", Material = "ガラス", Color = "オパール", IsActive = true, IsFeatured = true },
            new() { Name = "夜 フロアランプ", CategoryId = categories[5].Id, Price = 72000m, Stock = 6, Weight = 7.0m, Dimensions = "ベース 30 cm x 高さ 160 cm", Description = "マットブラック鋼製アークフロアランプ。リネンシェードと足元調光スイッチ。", Material = "メタル", Color = "ブラック", IsActive = true },
            new() { Name = "影 ウォールブラケット", CategoryId = categories[5].Id, Price = 32000m, Stock = 18, Weight = 1.5m, Dimensions = "15 x 12 x 25 cm", Description = "無垢ブラス製ミニマルウォールブラケット。オパールガラスグローブと暖色LED。", Material = "ブラス", Color = "ブラス", IsActive = true },
            new() { Name = "月 テーブルランプ", CategoryId = categories[5].Id, Price = 42000m, Stock = 14, Weight = 2.2m, Dimensions = "30 x 30 x 45 cm", Description = "三日月型テーブルランプ。マットセラミック製、リネンシェード、調光機能付き。", Material = "セラミック", Color = "ホワイト", IsActive = true },
            new() { Name = "林 シャンデリア", CategoryId = categories[5].Id, Price = 138000m, Stock = 2, Weight = 8.0m, Dimensions = "直径 70 x 高さ 50 cm", Description = "6灯シャンデリア。ブラッシュドゴールド仕上げ、手折りシルクシェード。", Material = "メタル", Color = "ゴールド", IsActive = true },
            new() { Name = "赤 LEDストリップキット", CategoryId = categories[5].Id, Price = 15000m, Stock = 45, Weight = 0.4m, Dimensions = "5 mロール", Description = "スマートRGBW LEDストリップ。アプリ制御、音楽同期、粘着テープ付き。", Material = "シリコン", Color = "RGBW", IsActive = true },

            // Decor (6)
            new() { Name = "土 セラミック花瓶", CategoryId = categories[6].Id, Price = 12000m, Stock = 20, Weight = 1.8m, Dimensions = "15 x 15 x 28 cm", Description = "手ろくろ成形の炻器花瓶。温かみのあるテラコッタ色のテクスチャーマット釉薬。", Material = "セラミック", Color = "テラコッタ", IsActive = true },
            new() { Name = "絹 カシミヤスロー", CategoryId = categories[6].Id, Price = 38000m, Stock = 12, Weight = 0.8m, Dimensions = "130 x 180 cm", Description = "純カシミヤ製ブランケット。鳩グレー色、手房飾り端処理。", Material = "カシミヤ", Color = "グレー", IsActive = true, IsFeatured = true },
            new() { Name = "筆 書道プリント", CategoryId = categories[6].Id, Price = 18000m, Stock = 30, Weight = 0.3m, Dimensions = "50 x 70 cm（額装）", Description = "現代墨絵の限定版ジークレープリント。アーカイバルペーパー使用。", Material = "ペーパー", Color = "ブラック", IsActive = true },
            new() { Name = "春 フラワーアレンジメント", CategoryId = categories[6].Id, Price = 25000m, Stock = 8, Weight = 1.0m, Dimensions = "30 x 30 x 45 cm", Description = "プリザーブドユーカリ、パンパスグラス、ドライラベンダーをセラミック花瓶に。", Material = "ドライボタニカル", Color = "セージ", IsActive = true },
            new() { Name = "和紙 デコレーティブスクリーン", CategoryId = categories[6].Id, Price = 55000m, Stock = 5, Weight = 5.0m, Dimensions = "90 x 3 x 180 cm", Description = "一枚パネルの和紙スクリーン。ミニマルな竹フレーム。壁に立てかけて使用。", Material = "ペーパー", Color = "ナチュラル", IsActive = true },
            new() { Name = "風 アロマキャンドル", CategoryId = categories[6].Id, Price = 8000m, Stock = 50, Weight = 0.4m, Dimensions = "8 x 8 x 10 cm", Description = "マットブラック容器入りソイワックスキャンドル。檜と柚子の香り。50時間燃焼。", Material = "ソイワックス", Color = "ブラック", IsActive = true }
        };

        db.Products.AddRange(products);
        await db.SaveChangesAsync();

        var slugs = new List<string>
        {
            "kumo-3-seat-sofa", "haku-marble-coffee-table", "rin-lounge-chair",
            "shoji-room-divider", "tabi-nesting-tables-set-of-3", "kasumi-wool-rug",
            "sora-platform-bed", "tsuki-nightstand", "yuki-wardrobe-sliding-4-door",
            "kaze-dressing-table", "hoshi-table-lamp", "mori-storage-bench",
            "kaze-extendable-dining-table", "suzu-dining-chair-set-of-2", "raku-sideboard",
            "tori-bar-stool-set-of-2", "enso-round-mirror", "umi-linen-tablecloth",
            "oku-electric-standing-desk", "kaze-ergonomic-chair", "shori-tall-bookshelf",
            "tane-desk-organizer", "hikari-led-task-lamp", "nagi-low-bookshelf",
            "mizu-marble-vanity", "kagami-led-mirror", "sui-bamboo-bath-caddy",
            "tsubo-ceramic-soap-set", "nami-towel-set-4-piece", "kumo-bath-mat",
            "hikari-pendant-light", "yoru-floor-lamp", "kage-wall-sconce",
            "tsuki-table-lamp", "rin-chandelier", "aka-led-strip-kit",
            "tsuchi-ceramic-vase", "kinu-cashmere-throw", "fude-calligraphy-print",
            "haru-floral-arrangement", "washi-decorative-screen", "kaze-scented-candle"
        };

        var images = new List<ProductImage>();
        for (int i = 0; i < products.Count; i++)
        {
            var groupStart = (i / 6) * 6;
            var groupIdx = i % 6;
            var prevIdx = groupStart + (groupIdx - 1 + 6) % 6;
            var nextIdx = groupStart + (groupIdx + 1) % 6;

            images.Add(new ProductImage { ProductId = products[i].Id, Url = $"/images/products/{slugs[i]}.jpg" });
            images.Add(new ProductImage { ProductId = products[i].Id, Url = $"/images/products/{slugs[nextIdx]}.jpg" });
            images.Add(new ProductImage { ProductId = products[i].Id, Url = $"/images/products/{slugs[prevIdx]}.jpg" });
        }
        db.ProductImages.AddRange(images);
        await db.SaveChangesAsync();

        var orderStatusList = new[] { OrderStatus.Pending, OrderStatus.Confirmed, OrderStatus.OutForDelivery, OrderStatus.Delivered, OrderStatus.Declined, OrderStatus.Confirmed, OrderStatus.Delivered, OrderStatus.Pending };

        var customers = new[]
        {
            new { Name = "Yuki Tanaka", Email = "yuki.tanaka@gmail.com", Phone = "090-1234-5678", Address = "2-15-1 Minami-Aoyama, Minato-ku, Tokyo 107-0062" },
            new { Name = "Sakura Mori", Email = "sakura.mori@yahoo.co.jp", Phone = "080-9876-5432", Address = "1-3-6 Shibuya, Shibuya-ku, Tokyo 150-0002" },
            new { Name = "Kenji Watanabe", Email = "kenji.w@icloud.com", Phone = "070-5555-1234", Address = "5-8-10 Ginza, Chuo-ku, Tokyo 104-0061" },
            new { Name = "Aiko Sato", Email = "aiko.sato@gmail.com", Phone = "090-3333-7777", Address = "3-12-2 Roppongi, Minato-ku, Tokyo 106-0032" },
            new { Name = "Ryo Nakamura", Email = "ryo.nakamura@docomo.ne.jp", Phone = "080-2222-9999", Address = "6-4-1 Omotesando, Shibuya-ku, Tokyo 107-0061" },
            new { Name = "Hana Kobayashi", Email = "hana.k@outlook.jp", Phone = "070-8888-4444", Address = "4-1-5 Shinjuku, Shinjuku-ku, Tokyo 160-0022" },
            new { Name = "Takeshi Ito", Email = "takeshi.ito@gmail.com", Phone = "090-7777-1111", Address = "7-2-3 Nihonbashi, Chuo-ku, Tokyo 103-0027" },
            new { Name = "Miyu Yoshida", Email = "miyu.yoshida@yahoo.co.jp", Phone = "080-6666-3333", Address = "1-9-5 Ebisu, Shibuya-ku, Tokyo 150-0013" }
        };

        var timeSlots = new List<DeliveryTimeSlot>
        {
            new() { Name = "午前", StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(12, 0, 0), SortOrder = 1 },
            new() { Name = "午後", StartTime = new TimeSpan(13, 0, 0), EndTime = new TimeSpan(15, 0, 0), SortOrder = 2 },
            new() { Name = "夕方", StartTime = new TimeSpan(15, 0, 0), EndTime = new TimeSpan(17, 0, 0), SortOrder = 3 }
        };

        if (!await db.DeliveryTimeSlots.AnyAsync())
        {
            db.DeliveryTimeSlots.AddRange(timeSlots);
            await db.SaveChangesAsync();
        }

        var settings = new List<SiteSetting>
        {
            new() { Key = "HeroImageUrl", Value = "/images/hero.jpg" },
            new() { Key = "BannerImageUrl", Value = "/images/banner.jpg" },
            new() { Key = "BrandName", Value = "Osaka Taiko" },
            new() { Key = "BrandDescription", Value = "一つひとつ丁寧に作られた、長く愛せる家具をすべての部屋に。" },
            new() { Key = "FacebookUrl", Value = "#" },
            new() { Key = "InstagramUrl", Value = "#" },
            new() { Key = "PinterestUrl", Value = "#" },
            new() { Key = "TwitterUrl", Value = "" },
            new() { Key = "ContactEmail", Value = "" },
            new() { Key = "ContactPhone", Value = "" },
            new() { Key = "CopyrightText", Value = "全著作権所有。" }
        };
        db.SiteSettings.AddRange(settings);
        await db.SaveChangesAsync();

        for (int i = 0; i < 8; i++)
        {
            var productOffset = (i * 5) % products.Count;
            var itemCount = i % 2 == 0 ? 2 : 3;
            var items = new List<OrderItem>();

            for (int j = 0; j < itemCount; j++)
            {
                var idx = (productOffset + j) % products.Count;
                var qty = j == 0 ? 1 : (j == 1 ? 2 : 1);
                items.Add(new OrderItem { ProductId = products[idx].Id, Quantity = qty, PriceAtOrder = products[idx].Price });
            }

            var total = items.Sum(oi => oi.Quantity * oi.PriceAtOrder);

            var order = new Order
            {
                CustomerName = customers[i].Name,
                Email = customers[i].Email,
                Phone = customers[i].Phone,
                DeliveryAddress = customers[i].Address,
                RequestedDeliveryDate = DateTime.UtcNow.AddDays(7 + i * 2),
                Status = orderStatusList[i],
                DeclineReason = orderStatusList[i] == OrderStatus.Declined ? "大変申し訳ございません。ご注文の商品が生産完了となりました。同等の代替品をご案内可能です。" : null,
                Total = total,
                CreatedAt = DateTime.UtcNow.AddDays(-(20 - i * 2)),
                OrderItems = items
            };

            db.Orders.Add(order);
        }
        await db.SaveChangesAsync();

        if (!await db.FaqCategories.AnyAsync())
        {
            var faqCategories = new List<FaqCategory>
            {
                new() { Name = "ご注文について", Items = new List<FaqItem>
                {
                    new() { Question = "注文するにはアカウントが必要ですか？", Answer = "いいえ、ゲストとして登録せずにご購入いただけます。アカウントは任意で、ログインすると注文履歴を確認できます。" },
                    new() { Question = "注文の追跡方法は？", Answer = "注文追跡ページにアクセスし、注文IDとチェックアウト時に使用したメールアドレスを入力してください。ログインは不要で、どなたでもご利用いただけます。" },
                    new() { Question = "注文ステータスの意味は？", Answer = "保留中（管理者確認待ち）→ 確認済み → 配送中 → 配達完了。辞退された場合は理由をご連絡し、お支払いは発生しません。" },
                    new() { Question = "注文のキャンセルや変更はできますか？", Answer = "ご注文から1時間以内であれば変更をお受けいたします。できるだけ早くサポートチームに注文番号をご連絡ください。" }
                }},
                new() { Name = "お支払いについて", Items = new List<FaqItem>
                {
                    new() { Question = "お支払い方法は？", Answer = "代金引換のみ承っております。配達時に現金でお支払いいただきます。オンライン決済は不要です。" },
                    new() { Question = "支払い情報は安全ですか？", Answer = "代金引換のみのため、お客様のカード情報が保存されたり送信されたりすることはございません。" }
                }},
                new() { Name = "配送について", Items = new List<FaqItem>
                {
                    new() { Question = "配達にはどのくらい時間がかかりますか？", Answer = "通常配達は地域により3〜7営業日です。一部地域のみの配送となりますので、チェックアウト時にご確認ください。" },
                    new() { Question = "チェックアウト時に必要な情報は？", Answer = "お名前、配送先住所、電話番号、希望配送日が必要です。すべての項目が必須です。" },
                    new() { Question = "配達日を指定できますか？", Answer = "はい。チェックアウト時にご希望の配達日をお選びいただけます。できる限り対応いたします。" }
                }},
                new() { Name = "返品について", Items = new List<FaqItem>
                {
                    new() { Question = "返品ポリシーは？", Answer = "未使用品に限り、配達日から30日以内にご返品いただければ全額返金いたします。元のパッケージと再販可能な状態である必要があります。" },
                    new() { Question = "代金引換の場合の返金方法は？", Answer = "返品を受け取り、確認後、銀行振込にて返金手配をいたします。商品到着後5〜7営業日ほどお時間をいただきます。" }
                }},
                new() { Name = "アカウントについて", Items = new List<FaqItem>
                {
                    new() { Question = "アカウントの作成方法は？", Answer = "ページ上部の「新規登録」をクリックし、お名前、メールアドレス、パスワードを入力してください。確認メールが送信されます。" },
                    new() { Question = "パスワードを忘れました。どうすればいいですか？", Answer = "ログインページの「パスワードをお忘れの方」をクリックし、メールアドレスを入力してください。パスワードリセットリンクをお送りします。" }
                }}
            };

            db.FaqCategories.AddRange(faqCategories);
            await db.SaveChangesAsync();
        }
    }
}