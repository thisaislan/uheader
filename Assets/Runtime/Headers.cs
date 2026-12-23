namespace Thisaislan.UHeader
{
    /// <summary>
    /// Centralized, compile-time-safe library of Unity Inspector <c>[Header]</c> strings.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The purpose of this class is to avoid retyping the same header strings across scripts and to
    /// make them autocompletable, refactorable, and consistent across the whole project. Use it as:
    /// </para>
    /// <code>
    /// [Header(Headers.Movement)]
    /// [SerializeField] private float moveSpeed = 5f;
    /// </code>
    /// </remarks>
    public static class Headers
    {
        // =====================================================================
        // PRIMARY (top-level sections)
        // =====================================================================

        #region General / Core
        public const string General = "General";
        public const string Core = "Core";
        public const string Basic = "Basic";
        public const string Main = "Main";
        public const string Primary = "Primary";
        public const string Default = "Default";
        public const string Base = "Base";
        public const string Essentials = "Essentials";
        public const string Overview = "Overview";
        public const string Summary = "Summary";
        public const string Info = "Info";
        public const string Identity = "Identity";
        public const string Metadata = "Metadata";
        #endregion

        #region Stats / Attributes
        public const string Stats = "Stats";
        public const string BaseStats = "Base Stats";
        public const string DerivedStats = "Derived Stats";
        public const string Attributes = "Attributes";
        public const string Modifiers = "Modifiers";
        public const string Values = "Values";
        public const string Constants = "Constants";
        public const string Thresholds = "Thresholds";
        #endregion

        #region Data
        public const string Data = "Data";
        public const string RuntimeData = "Runtime Data";
        public const string StaticData = "Static Data";
        public const string SharedData = "Shared Data";
        public const string SaveData = "Save Data";
        public const string PersistentData = "Persistent Data";
        public const string ConfigData = "Config Data";
        #endregion

        #region Settings / Config
        public const string Settings = "Settings";
        public const string Configuration = "Configuration";
        public const string Config = "Config";
        public const string Options = "Options";
        public const string Parameters = "Parameters";
        public const string Preferences = "Preferences";
        public const string Tuning = "Tuning";
        public const string Balance = "Balance";
        public const string Difficulty = "Difficulty";
        #endregion

        #region References
        public const string References = "References";
        public const string Components = "Components";
        public const string Dependencies = "Dependencies";
        public const string RequiredComponents = "Required Components";
        public const string CachedReferences = "Cached References";
        #endregion

        #region Assets
        public const string Assets = "Assets";
        public const string Prefabs = "Prefabs";
        public const string Scriptables = "Scriptables";
        public const string ScriptableObjects = "Scriptable Objects";
        public const string DataAssets = "Data Assets";
        public const string ConfigAssets = "Config Assets";
        public const string Sprites = "Sprites";
        public const string Icons = "Icons";
        public const string Textures = "Textures";
        public const string Materials = "Materials";
        public const string Models = "Models";
        public const string Meshes = "Meshes";
        public const string Shaders = "Shaders";
        public const string Effects = "Effects";
        #endregion

        #region Game Objects / Transforms
        public const string GameObjects = "Game Objects";
        public const string Transforms = "Transforms";
        public const string Targets = "Targets";
        public const string Points = "Points";
        public const string SpawnPoints = "Spawn Points";
        public const string Waypoints = "Waypoints";
        public const string Parents = "Parents";
        public const string Children = "Children";
        #endregion

        #region Movement
        public const string Movement = "Movement";
        public const string Locomotion = "Locomotion";
        public const string Physics = "Physics";
        public const string Jump = "Jump";
        public const string Gravity = "Gravity";
        public const string Speed = "Speed";
        public const string Velocity = "Velocity";
        public const string Acceleration = "Acceleration";
        #endregion

        #region Combat
        public const string Combat = "Combat";
        public const string Attack = "Attack";
        public const string Damage = "Damage";
        public const string Weapons = "Weapons";
        public const string Abilities = "Abilities";
        public const string Skills = "Skills";
        public const string Cooldowns = "Cooldowns";
        public const string Defence = "Defence";
        public const string Armor = "Armor";
        #endregion

        #region Health / Resources
        public const string Health = "Health";
        public const string Vitals = "Vitals";
        public const string Resources = "Resources";
        public const string Energy = "Energy";
        public const string Mana = "Mana";
        public const string Stamina = "Stamina";
        public const string Shield = "Shield";
        public const string Regeneration = "Regeneration";
        #endregion

        #region AI
        public const string AI = "AI";
        public const string Behaviour = "Behaviour";
        public const string Senses = "Senses";
        public const string Perception = "Perception";
        public const string Detection = "Detection";
        public const string Targeting = "Targeting";
        public const string State = "State";
        public const string Navigation = "Navigation";
        public const string Pathfinding = "Pathfinding";
        #endregion

        #region Interaction
        public const string Interaction = "Interaction";
        public const string Interactable = "Interactable";
        public const string Trigger = "Trigger";
        public const string Prompt = "Prompt";
        public const string Dialogue = "Dialogue";
        public const string Quest = "Quest";
        public const string Objectives = "Objectives";
        #endregion

        #region Inventory / Progression
        public const string Inventory = "Inventory";
        public const string Items = "Items";
        public const string Equipment = "Equipment";
        public const string Loot = "Loot";
        public const string Drops = "Drops";
        public const string Rewards = "Rewards";
        public const string Progression = "Progression";
        public const string Leveling = "Leveling";
        public const string Experience = "Experience";
        #endregion

        #region UI
        public const string UI = "UI";
        public const string UIElements = "UI Elements";
        public const string Layout = "Layout";
        public const string Canvas = "Canvas";
        public const string Panels = "Panels";
        public const string Widgets = "Widgets";
        public const string HUD = "HUD";
        public const string Menus = "Menus";
        public const string Screens = "Screens";
        #endregion

        #region Visuals / Animation / VFX
        public const string Visuals = "Visuals";
        public const string VisualSettings = "Visual Settings";
        public const string Rendering = "Rendering";
        public const string Colors = "Colors";
        public const string Gradients = "Gradients";
        public const string Curves = "Curves";
        public const string Animation = "Animation";
        public const string Animations = "Animations";
        public const string Animator = "Animator";
        public const string VFX = "VFX";
        public const string Particles = "Particles";
        #endregion

        #region Audio
        public const string Audio = "Audio";
        public const string AudioSettings = "Audio Settings";
        public const string Sound = "Sound";
        public const string SFX = "SFX";
        public const string Music = "Music";
        public const string Ambience = "Ambience";
        public const string Mixer = "Mixer";
        public const string Volumes = "Volumes";
        #endregion

        #region Camera
        public const string Camera = "Camera";
        public const string CameraSettings = "Camera Settings";
        public const string Follow = "Follow";
        public const string Zoom = "Zoom";
        public const string Look = "Look";
        public const string Shake = "Shake";
        public const string PostProcessing = "Post Processing";
        #endregion

        #region Input
        public const string Input = "Input";
        public const string InputSettings = "Input Settings";
        public const string Controls = "Controls";
        public const string KeyBindings = "Key Bindings";
        public const string Actions = "Actions";
        public const string Bindings = "Bindings";
        #endregion

        #region Environment / World
        public const string Environment = "Environment";
        public const string World = "World";
        public const string Scene = "Scene";
        public const string Lighting = "Lighting";
        public const string Weather = "Weather";
        public const string Time = "Time";
        public const string DayNight = "Day Night";
        #endregion

        #region Timing
        public const string Timing = "Timing";
        public const string Timers = "Timers";
        public const string Delays = "Delays";
        public const string Durations = "Durations";
        public const string Intervals = "Intervals";
        #endregion

        #region Events
        public const string Events = "Events";
        public const string Callbacks = "Callbacks";
        public const string UnityEvents = "Unity Events";
        public const string Signals = "Signals";
        public const string Listeners = "Listeners";
        #endregion

        #region Debug / Editor
        public const string Debug = "Debug";
        public const string DebugSettings = "Debug Settings";
        public const string Gizmos = "Gizmos";
        public const string Diagnostics = "Diagnostics";
        public const string Logging = "Logging";
        public const string Testing = "Testing";
        public const string Editor = "Editor";
        public const string EditorOnly = "Editor Only";
        public const string SceneView = "Scene View";
        public const string Handles = "Handles";
        #endregion

        #region Advanced / Misc
        public const string Advanced = "Advanced";
        public const string Misc = "Misc";
        public const string Miscellaneous = "Miscellaneous";
        public const string Other = "Other";
        public const string Extras = "Extras";
        public const string Internal = "Internal";
        public const string Hidden = "Hidden";
        public const string Deprecated = "Deprecated";
        public const string Legacy = "Legacy";
        public const string Experimental = "Experimental";
        #endregion

        // =====================================================================
        // SECONDARY (common subsections inside a system)
        // =====================================================================

        #region Movement
        public const string MoveSpeed = "Move Speed";
        public const string Sprint = "Sprint";
        public const string Crouch = "Crouch";
        public const string Dash = "Dash";
        public const string Dodge = "Dodge";
        public const string AirControl = "Air Control";
        public const string GroundCheck = "Ground Check";
        public const string Slope = "Slope";
        public const string StepOffset = "Step Offset";
        public const string Rotation = "Rotation";
        public const string TurnSpeed = "Turn Speed";
        public const string Deceleration = "Deceleration";
        public const string Friction = "Friction";
        public const string Drag = "Drag";
        public const string Swimming = "Swimming";
        public const string Climbing = "Climbing";
        public const string Flying = "Flying";
        public const string Falling = "Falling";
        public const string Landing = "Landing";
        public const string Knockback = "Knockback";
        public const string RootMotion = "Root Motion";
        #endregion

        #region Combat
        public const string Melee = "Melee";
        public const string Ranged = "Ranged";
        public const string Projectile = "Projectile";
        public const string Hitbox = "Hitbox";
        public const string Hurtbox = "Hurtbox";
        public const string DamageModifiers = "Damage Modifiers";
        public const string Crit = "Crit";
        public const string StatusEffects = "Status Effects";
        public const string Buffs = "Buffs";
        public const string Debuffs = "Debuffs";
        public const string Resistances = "Resistances";
        public const string AttackSpeed = "Attack Speed";
        public const string AttackRange = "Attack Range";
        public const string AttackPattern = "Attack Pattern";
        public const string AttackTiming = "Attack Timing";
        public const string WeaponSettings = "Weapon Settings";
        public const string Ammo = "Ammo";
        public const string Reload = "Reload";
        public const string FireRate = "Fire Rate";
        public const string Recoil = "Recoil";
        public const string Spread = "Spread";
        public const string Trajectory = "Trajectory";
        #endregion

        #region Health
        public const string MaxHealth = "Max Health";
        public const string CurrentHealth = "Current Health";
        public const string RegenRate = "Regen Rate";
        public const string RegenDelay = "Regen Delay";
        public const string Invulnerability = "Invulnerability";
        public const string DamageReduction = "Damage Reduction";
        public const string Healing = "Healing";
        public const string Revive = "Revive";
        public const string Death = "Death";
        public const string Respawn = "Respawn";
        #endregion

        #region AI
        public const string DetectionRange = "Detection Range";
        public const string FieldOfView = "Field Of View";
        public const string Chase = "Chase";
        public const string Patrol = "Patrol";
        public const string Flee = "Flee";
        public const string Aggro = "Aggro";
        public const string Memory = "Memory";
        public const string Alert = "Alert";
        public const string Idle = "Idle";
        public const string Wander = "Wander";
        public const string PatrolPoints = "Patrol Points";
        public const string StateMachine = "State Machine";
        public const string BehaviourTree = "Behaviour Tree";
        public const string Blackboard = "Blackboard";
        public const string NavigationSettings = "Navigation Settings";
        public const string Steering = "Steering";
        #endregion

        #region UI
        public const string Buttons = "Buttons";
        public const string Text = "Text";
        public const string Images = "Images";
        public const string Bars = "Bars";
        public const string Sliders = "Sliders";
        public const string Toggles = "Toggles";
        public const string Dropdowns = "Dropdowns";
        public const string Tooltips = "Tooltips";
        public const string Notifications = "Notifications";
        public const string Popups = "Popups";
        public const string Transitions = "Transitions";
        public const string LayoutGroups = "Layout Groups";
        public const string Anchors = "Anchors";
        public const string Fonts = "Fonts";
        #endregion

        #region Audio
        public const string Clips = "Clips";
        public const string Sources = "Sources";
        public const string Volume = "Volume";
        public const string Pitch = "Pitch";
        public const string Spatial = "Spatial";
        public const string ThreeD = "3D";
        public const string TwoD = "2D";
        public const string Loops = "Loops";
        public const string OneShots = "One Shots";
        public const string Fade = "Fade";
        public const string Crossfade = "Crossfade";
        public const string MixerGroups = "Mixer Groups";
        public const string Snapshots = "Snapshots";
        public const string Reverb = "Reverb";
        public const string Filters = "Filters";
        #endregion

        #region Camera
        public const string Target = "Target";
        public const string Offset = "Offset";
        public const string Distance = "Distance";
        public const string Height = "Height";
        public const string Smoothing = "Smoothing";
        public const string Damping = "Damping";
        public const string FOV = "FOV";
        public const string NearFar = "Near Far";
        public const string Orbit = "Orbit";
        public const string Yaw = "Yaw";
        public const string Collision = "Collision";
        public const string Clamp = "Clamp";
        public const string ShakeSettings = "Shake Settings";
        public const string PostFX = "Post FX";
        #endregion

        #region Inventory / Progression
        public const string Slots = "Slots";
        public const string Capacity = "Capacity";
        public const string StackSize = "Stack Size";
        public const string Weight = "Weight";
        public const string Categories = "Categories";
        public const string Sorting = "Sorting";
        public const string AutoPickup = "Auto Pickup";
        public const string Drop = "Drop";
        public const string Use = "Use";
        public const string Equip = "Equip";
        public const string Unequip = "Unequip";
        public const string Durability = "Durability";
        public const string Currency = "Currency";
        public const string XP = "XP";
        public const string XPCurve = "XP Curve";
        public const string LevelCap = "Level Cap";
        public const string LevelUp = "Level Up";
        public const string Unlocks = "Unlocks";
        public const string Milestones = "Milestones";
        public const string Ranks = "Ranks";
        public const string Tiers = "Tiers";
        public const string TalentPoints = "Talent Points";
        #endregion

        #region Physics
        public const string Mass = "Mass";
        public const string Forces = "Forces";
        public const string Impulse = "Impulse";
        public const string Constraints = "Constraints";
        public const string Joints = "Joints";
        public const string Colliders = "Colliders";
        public const string Layers = "Layers";
        public const string Masks = "Masks";
        public const string Raycast = "Raycast";
        public const string Overlap = "Overlap";
        public const string Triggers = "Triggers";
        public const string PhysicsMaterial = "Physics Material";
        public const string SolverIterations = "Solver Iterations";
        #endregion

        #region Animation / VFX
        public const string States = "States";
        public const string LayersAnim = "Layers";
        public const string Blend = "Blend";
        public const string IK = "IK";
        public const string Retargeting = "Retargeting";
        public const string Emission = "Emission";
        public const string Lifetime = "Lifetime";
        public const string Size = "Size";
        public const string Color = "Color";
        public const string Shape = "Shape";
        public const string Trail = "Trail";
        public const string SubEmitters = "Sub Emitters";
        public const string Renderer = "Renderer";
        public const string Light = "Light";
        #endregion

        #region Input
        public const string Move = "Move";
        public const string Fire = "Fire";
        public const string Interact = "Interact";
        public const string Pause = "Pause";
        public const string Menu = "Menu";
        public const string Gamepad = "Gamepad";
        public const string Keyboard = "Keyboard";
        public const string Mouse = "Mouse";
        public const string Deadzone = "Deadzone";
        public const string Sensitivity = "Sensitivity";
        public const string Rebinding = "Rebinding";
        #endregion

        #region Environment / World
        public const string Skybox = "Skybox";
        public const string Fog = "Fog";
        public const string Sun = "Sun";
        public const string Moon = "Moon";
        public const string Wind = "Wind";
        public const string Rain = "Rain";
        public const string Snow = "Snow";
        public const string Temperature = "Temperature";
        public const string Biomes = "Biomes";
        public const string Regions = "Regions";
        public const string Chunks = "Chunks";
        public const string LightingSettings = "Lighting Settings";
        public const string ReflectionProbes = "Reflection Probes";
        #endregion

        #region Timing
        public const string Duration = "Duration";
        public const string Cooldown = "Cooldown";
        public const string Delay = "Delay";
        public const string Interval = "Interval";
        public const string TickRate = "Tick Rate";
        public const string Frequency = "Frequency";
        public const string TimeScale = "Time Scale";
        public const string SlowMotion = "Slow Motion";
        #endregion

        #region Debug
        public const string EnableLogging = "Enable Logging";
        public const string ShowGizmos = "Show Gizmos";
        public const string DrawDebug = "Draw Debug";
        public const string ForceRefresh = "Force Refresh";
        public const string TestMode = "Test Mode";
        public const string Simulate = "Simulate";
        public const string Verbose = "Verbose";
        public const string LogLevel = "Log Level";
        #endregion

        // =====================================================================
        // TERTIARY (leaf / nested headers)
        // =====================================================================

        #region Weapons / Combat detail
        public const string Sockets = "Sockets";
        public const string AttachPoints = "Attach Points";
        public const string Muzzle = "Muzzle";
        public const string Hands = "Hands";
        public const string Offhand = "Offhand";
        public const string Hip = "Hip";
        public const string Shoulder = "Shoulder";
        public const string Grip = "Grip";
        public const string Mount = "Mount";
        public const string Combo = "Combo";
        public const string ComboChain = "Combo Chain";
        public const string ComboWindow = "Combo Window";
        public const string ComboReset = "Combo Reset";
        public const string HitStop = "Hit Stop";
        public const string HitStun = "Hit Stun";
        public const string Launch = "Launch";
        public const string HitReaction = "Hit Reaction";
        public const string Impact = "Impact";
        public const string Stagger = "Stagger";
        public const string Poise = "Poise";
        public const string Projectiles = "Projectiles";
        public const string MuzzleFlash = "Muzzle Flash";
        public const string Burst = "Burst";
        public const string MagazineSize = "Magazine Size";
        public const string ProjectilePrefab = "Projectile Prefab";
        public const string Ricochet = "Ricochet";
        public const string Pierce = "Pierce";
        #endregion

        #region Effects / Status / Progression leaves
        public const string Buff = "Buff";
        public const string Debuff = "Debuff";
        public const string StatusEffect = "Status Effect";
        public const string Stack = "Stack";
        public const string Stacks = "Stacks";
        public const string Refresh = "Refresh";
        public const string Tick = "Tick";
        public const string Apply = "Apply";
        public const string Remove = "Remove";
        public const string Perk = "Perk";
        public const string Upgrade = "Upgrade";
        public const string Talent = "Talent";
        public const string SkillTree = "Skill Tree";
        public const string Node = "Node";
        public const string Edge = "Edge";
        public const string UnlockCost = "Unlock Cost";
        public const string Prerequisite = "Prerequisite";
        #endregion

        #region Dialogue / Quest / Items / Save
        public const string DialogueLines = "Dialogue Lines";
        public const string Choices = "Choices";
        public const string Branches = "Branches";
        public const string Conditions = "Conditions";
        public const string Outcomes = "Outcomes";
        public const string Speaker = "Speaker";
        public const string Portrait = "Portrait";
        public const string Voice = "Voice";
        public const string Subtitle = "Subtitle";
        public const string QuestSteps = "Quest Steps";
        public const string TurnIn = "Turn In";
        public const string Progress = "Progress";
        public const string Tracker = "Tracker";
        public const string Slot = "Slot";
        public const string ItemData = "Item Data";
        public const string Rarity = "Rarity";
        public const string Price = "Price";
        public const string SellValue = "Sell Value";
        public const string BuyValue = "Buy Value";
        public const string Pickup = "Pickup";
        public const string DropChance = "Drop Chance";
        public const string LootTable = "Loot Table";
        public const string Gold = "Gold";
        public const string Coins = "Coins";
        public const string Gems = "Gems";
        public const string Shop = "Shop";
        public const string Store = "Store";
        public const string Purchase = "Purchase";
        public const string SaveSlot = "Save Slot";
        public const string SaveFile = "Save File";
        public const string Load = "Load";
        public const string Serialize = "Serialize";
        public const string Deserialize = "Deserialize";
        public const string Version = "Version";
        public const string Migration = "Migration";
        public const string Encryption = "Encryption";
        public const string Backup = "Backup";
        #endregion

        #region Pooling / Systems / Geometry
        public const string Pool = "Pool";
        public const string PoolSize = "Pool Size";
        public const string Prewarm = "Prewarm";
        public const string Recycle = "Recycle";
        public const string Instance = "Instance";
        public const string PrefabReference = "Prefab Reference";
        public const string Manager = "Manager";
        public const string System = "System";
        public const string Controller = "Controller";
        public const string Service = "Service";
        public const string Registry = "Registry";
        public const string Locator = "Locator";
        public const string Origin = "Origin";
        public const string Direction = "Direction";
        public const string LayerMask = "Layer Mask";
        public const string Hit = "Hit";
        public const string Result = "Result";
        public const string Bounds = "Bounds";
        public const string Center = "Center";
        public const string Radius = "Radius";
        public const string Diameter = "Diameter";
        public const string Scale = "Scale";
        #endregion

        #region Positional / Value / State
        public const string Local = "Local";
        public const string WorldSpace = "World";
        public const string Parent = "Parent";
        public const string Child = "Child";
        public const string Root = "Root";
        public const string Anchor = "Anchor";
        public const string Left = "Left";
        public const string Right = "Right";
        public const string Up = "Up";
        public const string Down = "Down";
        public const string Forward = "Forward";
        public const string Backward = "Backward";
        public const string Corner = "Corner";
        public const string Top = "Top";
        public const string Bottom = "Bottom";
        public const string Middle = "Middle";
        public const string X = "X";
        public const string Y = "Y";
        public const string Z = "Z";
        public const string W = "W";
        public const string Width = "Width";
        public const string Depth = "Depth";
        public const string Min = "Min";
        public const string Max = "Max";
        public const string Current = "Current";
        public const string Start = "Start";
        public const string End = "End";
        public const string Low = "Low";
        public const string Mid = "Mid";
        public const string High = "High";
        public const string Extreme = "Extreme";
        public const string Ultra = "Ultra";
        public const string Small = "Small";
        public const string Medium = "Medium";
        public const string Large = "Large";
        public const string Huge = "Huge";
        public const string Short = "Short";
        public const string Long = "Long";
        public const string Infinite = "Infinite";
        public const string Limited = "Limited";
        public const string Walk = "Walk";
        public const string Run = "Run";
        public const string Fall = "Fall";
        public const string Land = "Land";
        public const string Prone = "Prone";
        public const string Open = "Open";
        public const string Close = "Close";
        public const string Show = "Show";
        public const string Hide = "Hide";
        public const string Animate = "Animate";
        public const string On = "On";
        public const string Off = "Off";
        public const string Enabled = "Enabled";
        public const string Disabled = "Disabled";
        public const string Active = "Active";
        public const string Inactive = "Inactive";
        public const string Always = "Always";
        public const string Never = "Never";
        public const string Auto = "Auto";
        public const string Manual = "Manual";
        public const string Automatic = "Automatic";
        public const string Custom = "Custom";
        #endregion

        #region Factions / Flow / Utility leaves
        public const string Player = "Player";
        public const string Enemy = "Enemy";
        public const string NPC = "NPC";
        public const string Ally = "Ally";
        public const string Neutral = "Neutral";
        public const string Team = "Team";
        public const string Faction = "Faction";
        public const string Secondary = "Secondary";
        public const string Tertiary = "Tertiary";
        public const string Quaternary = "Quaternary";
        public const string Fallback = "Fallback";
        public const string Alt = "Alt";
        public const string Alternate = "Alternate";
        public const string Init = "Init";
        public const string Setup = "Setup";
        public const string Reset = "Reset";
        public const string Clear = "Clear";
        public const string Cleanup = "Cleanup";
        public const string Dispose = "Dispose";
        public const string Enable = "Enable";
        public const string Disable = "Disable";
        public const string Activate = "Activate";
        public const string Deactivate = "Deactivate";
        public const string Toggle = "Toggle";
        public const string Switch = "Switch";
        public const string Add = "Add";
        public const string Insert = "Insert";
        public const string Delete = "Delete";
        public const string Update = "Update";
        public const string Modify = "Modify";
        public const string Save = "Save";
        public const string Import = "Import";
        public const string Export = "Export";
        public const string Sync = "Sync";
        public const string Async = "Async";
        public const string Bind = "Bind";
        public const string Unbind = "Unbind";
        public const string Attach = "Attach";
        public const string Detach = "Detach";
        public const string Connect = "Connect";
        public const string Disconnect = "Disconnect";
        public const string Lock = "Lock";
        public const string Unlock = "Unlock";
        public const string Freeze = "Freeze";
        public const string Unfreeze = "Unfreeze";
        public const string Play = "Play";
        public const string Stop = "Stop";
        public const string Restart = "Restart";
        public const string Loop = "Loop";
        public const string Shuffle = "Shuffle";
        public const string Begin = "Begin";
        public const string Finish = "Finish";
        public const string Complete = "Complete";
        public const string Fail = "Fail";
        public const string Success = "Success";
        public const string Failure = "Failure";
        public const string Error = "Error";
        public const string Warning = "Warning";
        public const string Key = "Key";
        public const string Value = "Value";
        public const string Pair = "Pair";
        public const string Map = "Map";
        public const string List = "List";
        public const string Array = "Array";
        public const string Collection = "Collection";
        public const string Set = "Set";
        public const string Header = "Header";
        public const string Body = "Body";
        public const string Footer = "Footer";
        public const string Title = "Title";
        public const string Label = "Label";
        public const string Content = "Content";
        public const string Container = "Container";
        public const string Output = "Output";
        public const string In = "In";
        public const string Out = "Out";
        public const string Source = "Source";
        public const string Destination = "Destination";
        public const string Static = "Static";
        public const string Dynamic = "Dynamic";
        public const string Runtime = "Runtime";
        public const string Build = "Build";
        public const string Server = "Server";
        public const string Client = "Client";
        public const string Host = "Host";
        public const string Remote = "Remote";
        public const string Network = "Network";
        public const string Prefab = "Prefab";
        public const string Clone = "Clone";
        public const string Template = "Template";
        public const string OneShot = "One Shot";
        public const string PingPong = "Ping Pong";
        public const string Once = "Once";
        public const string Repeated = "Repeated";
        #endregion
    }
}