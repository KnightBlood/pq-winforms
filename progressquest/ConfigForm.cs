using System.ComponentModel;

namespace progressquest
{
    public partial class ConfigForm : Form
    {
        // UI控件
        private TextBox? Spells;
        private Label? Label1;
        private TextBox? OffenseAttrib;
        private Label? Label2;
        private TextBox? DefenseAttrib;
        private Label? Label3;
        private TextBox? Shields;
        private Label? Label4;
        private TextBox? Armors;
        private Label? Label5;
        private TextBox? Weapons;
        private Label? Label6;
        private TextBox? Specials;
        private Label? Label7;
        private TextBox? ItemAttrib;
        private Label? Label8;
        private TextBox? ItemOfs;
        private Label? Label9;
        private TextBox? BoringItems;
        private Label? Label10;
        private TextBox? Monsters;
        private TextBox? MonMods;
        private Label? Label11;
        private TextBox? OffenseBad;
        private Label? Label13;
        private TextBox? DefenseBad;
        private Label? Label14;
        private TextBox? Races;
        private Label? Label15;
        private Label? Label16;
        private TextBox? Klasses;
        private Label? Label17;
        private TextBox? Titles;
        private TextBox? ImpressiveTitles;
        private Label? Label18;

        public ConfigForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Configuration";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // 创建TabControl用于组织不同的配置项
            var tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            // 创建多个TabPage来分类配置项
            var tabPage1 = CreateGeneralTab();
            var tabPage2 = CreateCombatTab();
            var tabPage3 = CreateItemsTab();
            var tabPage4 = CreateCharactersTab();

            tabControl.TabPages.Add(tabPage1);
            tabControl.TabPages.Add(tabPage2);
            tabControl.TabPages.Add(tabPage3);
            tabControl.TabPages.Add(tabPage4);

            this.Controls.Add(tabControl);
        }

        private TabPage CreateGeneralTab()
        {
            var tabPage = new TabPage("General");
            
            // Races
            Races = new TextBox();
            Races.Multiline = true;
            Races.ScrollBars = ScrollBars.Vertical;
            Races.Text = @"Human
Elf
Dwarf
Halfling
Gnome
Half-Orc
Half-Elf
Dragonborn
Tiefling";
            Label15 = new Label();
            Label15.Text = "Races:";
            Label15.Location = new Point(10, 10);
            Label15.Size = new Size(100, 20);
            
            // Classes
            Klasses = new TextBox();
            Klasses.Multiline = true;
            Klasses.ScrollBars = ScrollBars.Vertical;
            Klasses.Text = @"Fighter
Wizard
Cleric
Rogue
Ranger
Paladin
Warlock
Monk
Bard
Druid";
            Label16 = new Label();
            Label16.Text = "Classes:";
            Label16.Location = new Point(10, 120);
            Label16.Size = new Size(100, 20);
            
            // Titles
            Titles = new TextBox();
            Titles.Multiline = true;
            Titles.ScrollBars = ScrollBars.Vertical;
            Titles.Text = @"Novice
Apprentice
Journeyman
Expert
Master
Grandmaster
Champion
Legendary";
            Label17 = new Label();
            Label17.Text = "Titles:";
            Label17.Location = new Point(400, 10);
            Label17.Size = new Size(100, 20);
            
            // Impressive Titles
            ImpressiveTitles = new TextBox();
            ImpressiveTitles.Multiline = true;
            ImpressiveTitles.ScrollBars = ScrollBars.Vertical;
            ImpressiveTitles.Text = @"Hero
Legend
Mythical Hero
Epic Legend
Demigod
Godlike
Transcendent";
            Label18 = new Label();
            Label18.Text = "Impressive Titles:";
            Label18.Location = new Point(400, 120);
            Label18.Size = new Size(100, 20);
            
            // 设置位置和大小
            Races.Location = new Point(10, 30);
            Races.Size = new Size(350, 80);
            
            Klasses.Location = new Point(10, 140);
            Klasses.Size = new Size(350, 80);
            
            Titles.Location = new Point(400, 30);
            Titles.Size = new Size(350, 80);
            
            ImpressiveTitles.Location = new Point(400, 140);
            ImpressiveTitles.Size = new Size(350, 80);
            
            // Boring Items
            BoringItems = new TextBox();
            BoringItems.Multiline = true;
            BoringItems.ScrollBars = ScrollBars.Vertical;
            BoringItems.Text = @"nail
lunchpail
sock
I.O.U.
cookie
pint
toothpick
writ
newspaper
letter
plank
hat
egg
coin
needle
bucket
ladder
chicken
twig
dirtclod
counterpane
vest
teratoma
bunny
rock
pole
carrot
canoe
inkwell
hoe
bandage
trowel
towel
planter box
anvil
axle
tuppence
casket
nosegay
trinket
credenza
writ";
            Label10 = new Label();
            Label10.Text = "Boring Items:";
            Label10.Location = new Point(10, 230);
            Label10.Size = new Size(100, 20);
            
            BoringItems.Location = new Point(10, 250);
            BoringItems.Size = new Size(740, 80);
            
            tabPage.Controls.AddRange(new Control[] {
                Label15, Races, Label16, Klasses, Label17, Titles, Label18, ImpressiveTitles,
                Label10, BoringItems
            });

            return tabPage;
        }

        private TabPage CreateCombatTab()
        {
            var tabPage = new TabPage("Combat");
            
            // Offense Attributes
            OffenseAttrib = new TextBox();
            OffenseAttrib.Multiline = true;
            OffenseAttrib.ScrollBars = ScrollBars.Vertical;
            OffenseAttrib.Text = @"Polished|+1
Serrated|+1
Heavy|+1
Pronged|+2
Steely|+2
Vicious|+3
Venomed|+4
Stabbity|+4
Dancing|+5
Invisible|+6
Vorpal|+7";
            Label2 = new Label();
            Label2.Text = "Offense Attributes:";
            Label2.Location = new Point(10, 10);
            Label2.Size = new Size(120, 20);
            
            // Defense Attributes
            DefenseAttrib = new TextBox();
            DefenseAttrib.Multiline = true;
            DefenseAttrib.ScrollBars = ScrollBars.Vertical;
            DefenseAttrib.Text = @"Studded|+1
Banded|+2
Gilded|+2
Festooned|+3
Holy|+4
Cambric|+1
Fine|+4
Impressive|+5
Custom|+3";
            Label3 = new Label();
            Label3.Text = "Defense Attributes:";
            Label3.Location = new Point(10, 120);
            Label3.Size = new Size(120, 20);
            
            // Offense Bad
            OffenseBad = new TextBox();
            OffenseBad.Multiline = true;
            OffenseBad.ScrollBars = ScrollBars.Vertical;
            OffenseBad.Text = @"-4 fŒtal *
-4 dying *
-3 crippled *
-3 baby *
-2 adolescent
-2 very sick *
-1 lesser *
-1 undernourished *
+1 greater *
+1 * Elder
+2 war *
+2 Battle-*
+3 Were-*
+3 undead *
+4 giant *
+4 * Rex";
            Label13 = new Label();
            Label13.Text = "Offense Bad:";
            Label13.Location = new Point(400, 10);
            Label13.Size = new Size(100, 20);
            
            // Defense Bad
            DefenseBad = new TextBox();
            DefenseBad.Multiline = true;
            DefenseBad.ScrollBars = ScrollBars.Vertical;
            DefenseBad.Text = @"-4 vulnerable *
-4 dying *
-3 weakened *
-3 young *
-2 weak *
-2 sick *
-1 lesser *
-1 malnourished *
+1 greater *
+1 * Superior
+2 anti-*
+2 Greater-*
+3 Were-*
+3 un-*";
            Label14 = new Label();
            Label14.Text = "Defense Bad:";
            Label14.Location = new Point(400, 120);
            Label14.Size = new Size(100, 20);
            
            // 设置位置和大小
            OffenseAttrib.Location = new Point(10, 30);
            OffenseAttrib.Size = new Size(350, 80);
            
            DefenseAttrib.Location = new Point(10, 140);
            DefenseAttrib.Size = new Size(350, 80);
            
            OffenseBad.Location = new Point(400, 30);
            OffenseBad.Size = new Size(350, 80);
            
            DefenseBad.Location = new Point(400, 140);
            DefenseBad.Size = new Size(350, 80);
            
            tabPage.Controls.AddRange(new Control[] {
                Label2, OffenseAttrib, Label3, DefenseAttrib, Label13, OffenseBad, Label14, DefenseBad
            });

            return tabPage;
        }

        private TabPage CreateItemsTab()
        {
            var tabPage = new TabPage("Items");
            
            // Weapons
            Weapons = new TextBox();
            Weapons.Multiline = true;
            Weapons.ScrollBars = ScrollBars.Vertical;
            Weapons.Text = @"Stick|0
Broken Bottle|1
Shiv|1
Sprig|1
Oxgoad|1
Eelspear|2
Bowie Knife|2
Claw Hammer|2
Handpeen|2
Andiron|3
Hatchet|3
Tomahawk|3
Hackbarm|3
Crowbar|4
Mace|4
Battleadze|4
Leafmace|5
Shortsword|5
Longiron|5
Poachard|5
Baselard|5
Whinyard|6
Blunderbuss|6
Longsword|6
Crankbow|6
Blibo|7
Broadsword|7
Kreen|7
Morning Star|8
Pole-adze|8
Spontoon|8
Bastard Sword|9
Peen-arm|9
Culverin|10
Lance|10
Halberd|11
Poleax|12
Bandyclef|15";
            Label6 = new Label();
            Label6.Text = "Weapons:";
            Label6.Location = new Point(10, 10);
            Label6.Size = new Size(100, 20);
            
            // Armors
            Armors = new TextBox();
            Armors.Multiline = true;
            Armors.ScrollBars = ScrollBars.Vertical;
            Armors.Text = @"Lace|1
Macrame|2
Burlap|3
Canvas|4
Flannel|5
Chamois|6
Pleathers|7
Leathers|8
Bearskin|9
Ringmail|10
Scale Mail|12
Chainmail|14
Splint Mail|15
Platemail|16
ABS|17
Kevlar|18
Titanium|19
Mithril Mail|20
Diamond Mail|25
Plasma|30";
            Label5 = new Label();
            Label5.Text = "Armors:";
            Label5.Location = new Point(10, 120);
            Label5.Size = new Size(100, 20);
            
            // Shields
            Shields = new TextBox();
            Shields.Multiline = true;
            Shields.ScrollBars = ScrollBars.Vertical;
            Shields.Text = @"Parasol|0
Pie Plate|1
Garbage Can Lid|2
Buckler|3
Plexiglass|4
Fender|4
Round Shield|5
Carapace|5
Scutum|6
Propugner|6
Kite Shield|7
Pavise|8
Tower Shield|9
Baroque Shield|11
Aegis|12
Magnetic Field|18";
            Label4 = new Label();
            Label4.Text = "Shields:";
            Label4.Location = new Point(400, 10);
            Label4.Size = new Size(100, 20);
            
            // Specials
            Specials = new TextBox();
            Specials.Multiline = true;
            Specials.ScrollBars = ScrollBars.Vertical;
            Specials.Text = @"Diadem
Festoon
Gemstone
Phial
Tiara
Scabbard
Arrow
Lens
Lamp
Hymnal
Fleece
Laurel
Brooch
Gimlet
Cobble
Albatross
Brazier
Bandolier
Tome
Garnet
Amethyst
Candelabra
Corset
Sphere
Sceptre
Ankh
Talisman
Orb
Gammel
Ornament
Brocade
Galoon
Bijou
Spangle
Gimcrack
Hood
Vulpeculum";
            Label7 = new Label();
            Label7.Text = "Specials:";
            Label7.Location = new Point(400, 120);
            Label7.Size = new Size(100, 20);
            
            // Item Attributes
            ItemAttrib = new TextBox();
            ItemAttrib.Multiline = true;
            ItemAttrib.ScrollBars = ScrollBars.Vertical;
            ItemAttrib.Text = @"Golden
Gilded
Spectral
Astral
Garlanded
Precious
Crafted
Dual
Filigreed
Cruciate
Arcane
Blessed
Reverential
Lucky
Enchanted
Gleaming
Grandiose
Sacred
Legendary
Mythic
Crystalline
Austere
Ostentatious
One True
Proverbial
Fearsome
Deadly
Benevolent
Unearthly
Magnificent
Iron
Ormolu
Puissant";
            Label8 = new Label();
            Label8.Text = "Item Attributes:";
            Label8.Location = new Point(10, 230);
            Label8.Size = new Size(100, 20);
            
            // Item Of
            ItemOfs = new TextBox();
            ItemOfs.Multiline = true;
            ItemOfs.ScrollBars = ScrollBars.Vertical;
            ItemOfs.Text = @"Foreboding
Foreshadowing
Nervousness
Happiness
Torpor
Danger
Craft
Silence
Invisibility
Rapidity
Pleasure
Practicality
Hurting
Joy
Petulance
Intrusion
Chaos
Suffering
Extroversion
Frenzy
Solitude
Punctuality
Efficiency
Comfort
Patience
Internment
Incarceration
Misapprehension
Loyalty
Envy
Acrimony
Worry
Fear
Awe
Guile
Prurience
Fortune
Perspicacity
Domination
Submission
Fealty
Hunger
Despair
Cruelty
Grob
Dignard
Ra
the Bone
Diamonique
Electrum
Hydragyrum";
            Label9 = new Label();
            Label9.Text = "Item Of:";
            Label9.Location = new Point(400, 230);
            Label9.Size = new Size(100, 20);
            
            // 设置位置和大小
            Weapons.Location = new Point(10, 30);
            Weapons.Size = new Size(350, 80);
            
            Armors.Location = new Point(10, 140);
            Armors.Size = new Size(350, 80);
            
            Shields.Location = new Point(400, 30);
            Shields.Size = new Size(350, 80);
            
            Specials.Location = new Point(400, 140);
            Specials.Size = new Size(350, 80);
            
            ItemAttrib.Location = new Point(10, 250);
            ItemAttrib.Size = new Size(350, 80);
            
            ItemOfs.Location = new Point(400, 250);
            ItemOfs.Size = new Size(350, 80);
            
            tabPage.Controls.AddRange(new Control[] {
                Label6, Weapons, Label5, Armors, Label4, Shields, 
                Label7, Specials, Label8, ItemAttrib, Label9, ItemOfs
            });

            return tabPage;
        }

        private TabPage CreateCharactersTab()
        {
            var tabPage = new TabPage("Characters");
            
            // Spells
            Spells = new TextBox();
            Spells.Multiline = true;
            Spells.ScrollBars = ScrollBars.Vertical;
            Spells.Text = @"Slime Finger
Rabbit Punch
Hastiness
Good Move
Sadness
Seasick
Shoelaces
Inoculate
Cone of Annoyance
Magnetic Orb
Invisible Hands
Revolting Cloud
Aqueous Humor
Spectral Miasma
Clever Fellow
Lockjaw
History Lesson
Hydrophobia
Big Sister
Cone of Paste
Mulligan
Nestor's Bright Idea
Holy Batpole
Tumor (Benign)
Braingate
Nonplus
Animate Nightstand
Eye of the Troglodyte
Curse Name
Dropsy
Vitreous Humor
Roger's Grand Illusion
Covet
Astral Miasma
Spectral Oyster
Acrid Hands
Angioplasty
Grognor's Big Day Off
Tumor (Malignant)
Animate Tunic
Ursine Armor
Holy Roller
Tonsillectomy
Curse Family
Infinite Confusion";
            Label1 = new Label();
            Label1.Text = "Spells:";
            Label1.Location = new Point(10, 10);
            Label1.Size = new Size(100, 20);
            
            // Monsters
            Monsters = new TextBox();
            Monsters.Multiline = true;
            Monsters.ScrollBars = ScrollBars.Vertical;
            Monsters.Text = @"Anhkheg|6|chitin
Ant|0|antenna
Ape|4|ass
Baluchitherium|14|ear
Beholder|10|eyestalk
Black Pudding|10|saliva
Blink Dog|4|eyelid
Cub Scout|1|neckerchief
Girl Scout|2|cookie
Boy Scout|3|merit badge
Eagle Scout|4|merit badge
Bugbear|3|skin
Bugboar|3|tusk
Boogie|3|slime
Camel|2|hump
Carrion Crawler|3|egg
Catoblepas|6|neck
Centaur|4|rib
Centipede|0|leg
Cockatrice|5|wattle
Couatl|9|wing
Crayfish|0|antenna
Demogorgon|53|tentacle
Jubilex|17|gel
Manes|1|tooth
Orcus|27|wand
Succubus|6|bra
Vrock|8|neck
Hezrou|9|leg
Glabrezu|10|collar
Nalfeshnee|11|tusk
Marilith|7|arm
Balor|8|whip
Yeenoghu|25|flail
Asmodeus|52|leathers
Baalzebul|43|pants
Barbed Devil|8|flame
Bone Devil|9|hook
Dispater|30|matches
Erinyes|6|thong
Geryon|30|cornucopia
Malebranche|5|fork
Ice Devil|11|snow
Lemure|3|blob
Pit Fiend|13|seed
Ankylosaurus|9|tail
Brontosaurus|30|brain
Diplodocus|24|fin
Elasmosaurus|15|neck
Gorgosaurus|13|arm
Iguanadon|6|thumb
Megalosaurus|12|jaw
Monoclonius|8|horn
Pentasaurus|12|head
Stegosaurus|18|plate
Triceratops|16|horn
Tyrannosaurus Rex|18|forearm
Djinn|7|lamp
Doppelganger|4|face
Black Dragon|7|*
Plaid Dragon|7|sporrin
Blue Dragon|9|*
Beige Dragon|9|*
Brass Dragon|7|pole
Tin Dragon|8|*
Bronze Dragon|9|medal
Chromatic Dragon|16|scale
Copper Dragon|8|loafer
Gold Dragon|8|filling
Green Dragon|8|*
Platinum Dragon|21|*
Red Dragon|10|cocktail
Silver Dragon|10|*
White Dragon|6|tooth
Dragon Turtle|13|shell
Dryad|2|acorn
Dwarf|1|drawers
Eel|2|sashimi
Efreet|10|cinder
Sand Elemental|8|glass
Bacon Elemental|10|bit
Porn Elemental|12|lube
Cheese Elemental|14|curd
Hair Elemental|16|follicle
Swamp Elf|1|lilypad
Brown Elf|1|tusk
Sea Elf|1|jerkin
Ettin|10|fur
Frog|0|leg
Violet Fungi|3|spore
Gargoyle|4|gravel
Gelatinous Cube|4|jam
Ghast|4|vomit
Ghost|10|*
Ghoul|2|muscle
Humidity Giant|12|drops
Beef Giant|11|steak
Quartz Giant|10|crystal
Porcelain Giant|9|fixture
Rice Giant|8|grain
Cloud Giant|12|condensation
Fire Giant|11|cigarettes
Frost Giant|10|snowman
Hill Giant|8|corpse
Stone Giant|9|hatchling
Storm Giant|15|barometer
Mini Giant|4|pompadour
Gnoll|2|collar
Gnome|1|hat
Goblin|1|ear
Grid Bug|1|carapace
Jellyrock|9|seedling
Beer Golem|15|foam
Oxygen Golem|17|platelet
Cardboard Golem|14|recycling
Rubber Golem|16|ball
Leather Golem|15|fob
Gorgon|8|testicle
Gray Ooze|3|gravy
Green Slime|2|sample
Griffon|7|nest
Banshee|7|larynx
Harpy|3|mascara
Hell Hound|5|tongue
Hippocampus|4|mane
Hippogriff|3|egg
Hobgoblin|1|patella
Homunculus|2|fluid
Hydra|8|gyrum
Imp|2|tail
Invisible Stalker|8|*
Iron Peasant|3|chaff
Jumpskin|3|shin
Kobold|1|penis
Leprechaun|1|wallet
Leucrotta|6|hoof
Lich|11|crown
Lizard Man|2|tail
Lurker|10|sac
Manticore|6|spike
Mastodon|12|tusk
Medusa|6|eye
Multicell|2|dendrite
Pirate|1|booty
Berserker|1|shirt
Caveman|2|club
Dervish|1|robe
Merman|1|trident
Mermaid|1|gills
Mimic|9|hinge
Mind Flayer|8|tentacle
Minotaur|6|map
Yellow Mold|1|spore
Morkoth|7|teeth
Mummy|6|gauze
Naga|9|rattle
Nebbish|1|belly
Neo-Otyugh|11|organ 
Nixie|1|webbing
Nymph|3|hanky
Ochre Jelly|6|nucleus
Octopus|2|beak
Ogre|4|talon
Ogre Mage|5|apparel
Orc|1|snout
Otyugh|7|organ
Owlbear|5|feather
Pegasus|4|aileron
Peryton|4|antler
Piercer|3|tip
Pixie|1|dust
Man-o-war|3|tentacle
Purple Worm|15|dung
Quasit|3|tail
Rakshasa|7|pajamas
Rat|0|tail
Remorhaz|11|protrusion
Roc|18|wing
Roper|11|twine
Rot Grub|1|eggsac
Rust Monster|5|shavings
Satyr|5|hoof
Sea Hag|3|wart
Silkie|3|fur
Shadow|3|silhouette
Shambling Mound|10|mulch
Shedu|9|hoof
Shrieker|3|stalk
Skeleton|1|clavicle
Spectre|7|vestige
Sphinx|10|paw
Spider|0|web
Sprite|1|can
Stirge|1|proboscis
Stun Bear|5|tooth
Stun Worm|2|trode
Su-monster|5|tail
Sylph|3|thigh
Titan|20|sandal
Trapper|12|shag
Treant|10|acorn
Triton|3|scale
Troglodyte|2|tail
Troll|6|hide
Umber Hulk|8|claw
Unicorn|4|blood
Vampire|8|pancreas
Wight|4|lung
Will-o-the-Wisp|9|wisp
Wraith|5|finger
Wyvern|7|wing
Xorn|7|jaw
Yeti|4|fur
Zombie|2|forehead
Wasp|0|stinger
Rat|1|tail
Bunny|0|ear
Moth|0|dust
Beagle|0|collar
Midge|0|corpse
Ostrich|1|beak
Billy Goat|1|beard
Bat|1|wing
Koala|2|heart
Wolf|2|paw
Whippet|2|collar
Uruk|2|boot
Poroid|4|node
Moakum|8|frenum
Fly|0|*
Hogbird|3|curl";
            Label10 = new Label();
            Label10.Text = "Monsters (name|level|item):";
            Label10.Location = new Point(10, 120);
            Label10.Size = new Size(150, 20);
            
            // Monster Mods
            MonMods = new TextBox();
            MonMods.Multiline = true;
            MonMods.ScrollBars = ScrollBars.Vertical;
            MonMods.Text = @"-4 fŒtal *
-4 dying *
-3 crippled *
-3 baby *
-2 adolescent
-2 very sick *
-1 lesser *
-1 undernourished *
+1 greater *
+1 * Elder
+2 war *
+2 Battle-*
+3 Were-*
+3 undead *
+4 giant *
+4 * Rex";
            Label11 = new Label();
            Label11.Text = "Monster mods (adjustment|pattern):";
            Label11.Location = new Point(400, 10);
            Label11.Size = new Size(150, 20);
            
            // 设置位置和大小
            Spells.Location = new Point(10, 30);
            Spells.Size = new Size(350, 80);
            
            Monsters.Location = new Point(10, 140);
            Monsters.Size = new Size(350, 200);
            
            MonMods.Location = new Point(400, 30);
            MonMods.Size = new Size(350, 210);
            
            tabPage.Controls.AddRange(new Control[] {
                Label1, Spells, Label10, Monsters, Label11, MonMods
            });

            return tabPage;
        }
    }
}