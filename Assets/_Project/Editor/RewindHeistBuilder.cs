using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace RewindHeist.EditorTools
{
    /// <summary>
    /// Builds all levels and the main menu from the ASCII maps below, fills the build settings
    /// and can make the Windows build. Menu: Rewind Heist / ...
    /// Legend: # wall, = platform, S start, a-c plates, A-C doors, 1-3 plate lasers, ~ ^ blinking lasers,
    /// P jump pad, G gem, g guard, E exit.
    /// </summary>
    public static class RewindHeistBuilder
    {
        private const string ScenesDir = "Assets/_Project/Scenes";
        private const string TemplatePath = ScenesDir + "/Template/LevelTemplate.unity";
        private const string SpritesDir = "Assets/_Project/Art/Sprites/";
        private const string TilesDir = "Assets/_Project/Art/Tiles/";
        private const string BuildPath = "Builds/RewindHeist/RewindHeist.exe";
        private const int MapWidth = 24;
        private const int MapHeight = 13;

        private class LevelDef
        {
            public string Name;
            public float LoopDuration;
            public float ParTime;
            public int ParClones;
            public int MaxClones = 2;
            public float GuardRange;
            public string Hint;
            public string DoorLinks;
            public string LaserLinks;
            public string[] Rows;
        }

        private static readonly LevelDef[] Levels =
        {
            new LevelDef
            {
                Name = "FIRST LOOP",
                LoopDuration = 30f,
                ParTime = 25f,
                ParClones = 1,
                GuardRange = 0f,
                Hint = "Stand on the plate and press R. Your clone repeats the run and holds the plate while you walk through the door.",
                DoorLinks = "A:a",
                LaserLinks = "",
                Rows = new[]
                {
                "########################",
                "#..........#...........#",
                "#..........#...........#",
                "#..........#...........#",
                "#..........#...........#",
                "#..........#...........#",
                "#..........#...........#",
                "#..........#...........#",
                "#..........#...........#",
                "#......................#",
                "#.S..a.....A..G....E...#",
                "########################",
                "########################"
                }
            },
            new LevelDef
            {
                Name = "TWO KEYS",
                LoopDuration = 30f,
                ParTime = 45f,
                ParClones = 2,
                GuardRange = 0f,
                Hint = "This door needs BOTH plates. Record two runs and let two clones hold them.",
                DoorLinks = "A:ab",
                LaserLinks = "",
                Rows = new[]
                {
                "########################",
                "#.............#........#",
                "#.............#........#",
                "#.............#........#",
                "#.............#........#",
                "#.............#........#",
                "#.............#........#",
                "#.............#........#",
                "#........b....#........#",
                "#.......===............#",
                "#.S..a........A..G...E.#",
                "########################",
                "########################"
                }
            },
            new LevelDef
            {
                Name = "HIGH LEDGE",
                LoopDuration = 30f,
                ParTime = 35f,
                ParClones = 1,
                GuardRange = 0f,
                Hint = "Clones can climb too. Send one up to the plate, then take the gem.",
                DoorLinks = "A:a",
                LaserLinks = "",
                Rows = new[]
                {
                "########################",
                "#..........#...........#",
                "#..........#...........#",
                "#..........#...........#",
                "#..........#...........#",
                "#..........#...........#",
                "#..........#...........#",
                "#..........#...........#",
                "#.....a....#....G......#",
                "#....====.....====.....#",
                "#.S........A.........E.#",
                "########################",
                "########################"
                }
            },
            new LevelDef
            {
                Name = "LASER HALL",
                LoopDuration = 30f,
                ParTime = 50f,
                ParClones = 2,
                GuardRange = 0f,
                Hint = "Lasers hurt only you. Clones walk through them. A pressed plate switches its laser off.",
                DoorLinks = "",
                LaserLinks = "1:a,2:b",
                Rows = new[]
                {
                "########################",
                "#.........#.....#......#",
                "#.........#.....#......#",
                "#.........#.....#......#",
                "#.........#.....#......#",
                "#.........#.....#......#",
                "#.........#.....#......#",
                "#.........#.....#......#",
                "#.........#.....#......#",
                "#......................#",
                "#.S..a....1..b..2..G.E.#",
                "########################",
                "########################"
                }
            },
            new LevelDef
            {
                Name = "GUARD DUTY",
                LoopDuration = 30f,
                ParTime = 55f,
                ParClones = 2,
                GuardRange = 2.5f,
                Hint = "Guards catch only you. Let a clone fetch the gem and take the bridge over the guard.",
                DoorLinks = "A:a",
                LaserLinks = "",
                Rows = new[]
                {
                "########################",
                "#..................#...#",
                "#..................#...#",
                "#..................#...#",
                "#..................#...#",
                "#..................#...#",
                "#..................#...#",
                "#........======....#...#",
                "#..................#...#",
                "#.....===..............#",
                "#.Sa........Gg.....A.E.#",
                "########################",
                "########################"
                }
            },
            new LevelDef
            {
                Name = "THE VAULT",
                LoopDuration = 45f,
                ParTime = 80f,
                ParClones = 2,
                GuardRange = 1.5f,
                Hint = "Press SPACE twice for a double jump. The door needs both plates, the laser follows the low plate.",
                DoorLinks = "A:ab",
                LaserLinks = "1:a",
                Rows = new[]
                {
                "########################",
                "#...........#..#.......#",
                "#...........#..#.......#",
                "#...........#..#.......#",
                "#...........#..#.......#",
                "#...........#..#.......#",
                "#.......b...#..#.......#",
                "#.....====..#..#.......#",
                "#...........#..#.......#",
                "#......................#",
                "#.S.a.......A..1G..g..E#",
                "########################",
                "########################"
                }
            },
            new LevelDef
            {
                Name = "BLINK",
                LoopDuration = 30f,
                ParTime = 40f,
                ParClones = 1,
                MaxClones = 2,
                GuardRange = 0f,
                Hint = "Blinking lasers: wait for the gap and run. Clones ignore lasers, so a clone can hold the far plate.",
                DoorLinks = "A:a",
                LaserLinks = "",
                Rows = new[]
                {
                "########################",
                "#.......#....#.....#...#",
                "#.......#....#.....#...#",
                "#.......#....#.....#...#",
                "#.......#....#.....#...#",
                "#.......#....#.....#...#",
                "#.......#....#.....#...#",
                "#.......#....#.....#...#",
                "#.......#....#.....#...#",
                "#......................#",
                "#.S.....~....^..a..A.GE#",
                "########################",
                "########################"
                }
            },
            new LevelDef
            {
                Name = "BOUNCE",
                LoopDuration = 40f,
                ParTime = 55f,
                ParClones = 2,
                MaxClones = 2,
                GuardRange = 0f,
                Hint = "Orange pads launch you high. Stand still on a pad, then steer onto the ledge.",
                DoorLinks = "A:a,B:b",
                LaserLinks = "",
                Rows = new[]
                {
                "########################",
                "#............#.......#.#",
                "#............#.......#.#",
                "#............#.......#.#",
                "#............#.......#.#",
                "#.......a....#...G.b.#.#",
                "#.....=====..#...===.#.#",
                "#............#.......#.#",
                "#............#.......#.#",
                "#......................#",
                "#.S.P........A.P.....BE#",
                "########################",
                "########################"
                }
            },
            new LevelDef
            {
                Name = "THREE'S A CROWD",
                LoopDuration = 40f,
                ParTime = 70f,
                ParClones = 3,
                MaxClones = 3,
                GuardRange = 1.5f,
                Hint = "Three plates, three clones. Use all of them, then jump over the guard.",
                DoorLinks = "A:abc",
                LaserLinks = "",
                Rows = new[]
                {
                "########################",
                "#............#.........#",
                "#............#.........#",
                "#............#.........#",
                "#............#.........#",
                "#............#.........#",
                "#.........c..#.........#",
                "#........===.#.........#",
                "#......b.....#.........#",
                "#.....===..............#",
                "#.S.a........A..G..g..E#",
                "########################",
                "########################"
                }
            },
            new LevelDef
            {
                Name = "GRAND HEIST",
                LoopDuration = 45f,
                ParTime = 90f,
                ParClones = 3,
                MaxClones = 3,
                GuardRange = 0f,
                Hint = "Pads, blinking lasers and three plates. Plan your runs.",
                DoorLinks = "A:abc",
                LaserLinks = "",
                Rows = new[]
                {
                "########################",
                "#............#..#...#..#",
                "#............#..#...#..#",
                "#............#..#...#..#",
                "#............#..#...#..#",
                "#.........b..#..#...#..#",
                "#.......====.#..#...#..#",
                "#............#..#...#..#",
                "#............#..#...#..#",
                "#......................#",
                "#.Sa..P......~..~.c.AGE#",
                "########################",
                "########################"
                }
            }
        };

        private static readonly Color[] Themes =
        {
            new Color(1f, 1f, 1f), new Color(0.9f, 1f, 1f), new Color(1f, 0.95f, 0.85f), new Color(1f, 0.8f, 0.8f),
            new Color(0.8f, 0.85f, 1f), new Color(1f, 0.9f, 0.7f), new Color(1f, 0.75f, 0.85f), new Color(0.75f, 0.9f, 1f),
            new Color(0.8f, 1f, 0.8f), new Color(0.9f, 0.8f, 1f)
        };

        [MenuItem("Rewind Heist/Build Levels And Menu")]
        public static void BuildEverything()
        {
            EditorSceneManager.SaveOpenScenes();
            EnsureTemplate();
            NoFriction = EnsureNoFrictionMaterial();
            for (int i = 0; i < Levels.Length; i++)
            {
                BuildLevel(i, Levels[i]);
            }

            BuildMenuScene();
            SetupProject();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Log("Levels and menu built.");
        }

        [MenuItem("Rewind Heist/Build Windows Player")]
        public static void BuildWindows()
        {
            SetupProject();
            Directory.CreateDirectory(Path.GetDirectoryName(BuildPath));

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = ScenePaths(),
                locationPathName = BuildPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            Log("Windows build: " + report.summary.result + ", size " + report.summary.totalSize + " bytes, errors " + report.summary.totalErrors);
        }

        // ---------------------------------------------------------------- levels

        private static PhysicsMaterial2D NoFriction;

        /// <summary>Zero friction, so characters never stick to walls while jumping next to them.</summary>
        private static PhysicsMaterial2D EnsureNoFrictionMaterial()
        {
            const string dir = "Assets/_Project/Art/Materials";
            const string path = dir + "/NoFriction.physicsMaterial2D";
            PhysicsMaterial2D material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
            if (material == null)
            {
                Directory.CreateDirectory(dir);
                material = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
                AssetDatabase.CreateAsset(material, path);
            }

            string prefabPath = "Assets/_Project/Prefabs/Clone.prefab";
            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            root.GetComponent<BoxCollider2D>().sharedMaterial = material;
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            PrefabUtility.UnloadPrefabContents(root);
            return material;
        }

        private static void EnsureTemplate()
        {
            if (File.Exists(TemplatePath))
            {
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(TemplatePath));
            AssetDatabase.Refresh();
            if (!AssetDatabase.CopyAsset(ScenesDir + "/Level_01.unity", TemplatePath))
            {
                throw new Exception("Could not copy Level_01 to the template path.");
            }

            AssetDatabase.Refresh();
        }

        private static void BuildLevel(int index, LevelDef def)
        {
            Scene scene = EditorSceneManager.OpenScene(TemplatePath, OpenSceneMode.Single);

            GameObject plateTemplate = GameObject.Find("Plate");
            GameObject doorTemplate = GameObject.Find("Door");
            GameObject gemTemplate = GameObject.Find("Gem");
            GameObject exit = GameObject.Find("Exit");
            GameObject player = GameObject.Find("Player");
            GameObject spawn = GameObject.Find("SpawnPoint");
            GameObject timeLoop = GameObject.Find("TimeLoop");
            GameObject cameraObject = GameObject.Find("Main Camera");
            GameObject flowObject = GameObject.Find("LevelFlow");
            GameObject ground = GameObject.Find("Ground");
            player.GetComponent<BoxCollider2D>().sharedMaterial = NoFriction;

            GameObject canvas = GameObject.Find("Canvas");
            if (canvas != null)
            {
                Transform oldPanel = canvas.transform.Find("LevelCompletePanel");
                if (oldPanel != null)
                {
                    UnityEngine.Object.DestroyImmediate(oldPanel.gameObject);
                }
            }

            // Tiles
            Tilemap tilemap = ground.GetComponent<Tilemap>();
            TileBase wall = AssetDatabase.LoadAssetAtPath<TileBase>(TilesDir + "tile_wall_0.asset");
            TileBase platform = AssetDatabase.LoadAssetAtPath<TileBase>(TilesDir + "tile_platform_0.asset");
            tilemap.ClearAllTiles();

            bool plateUsed = false;
            bool doorUsed = false;
            bool gemUsed = false;
            Dictionary<char, PressurePlate> plates = new Dictionary<char, PressurePlate>();
            List<Gem> gems = new List<Gem>();
            List<GameObject> doors = new List<GameObject>();
            List<GameObject> lasers = new List<GameObject>();

            Sprite guardIdle = LoadSprite("guard_idle");
            Sprite guardWalk1 = LoadSprite("guard_walk1");
            Sprite guardWalk2 = LoadSprite("guard_walk2");

            // pass 1: tiles, plates, gems, start, exit
            for (int row = 0; row < def.Rows.Length; row++)
            {
                int y = MapHeight - 1 - row;
                string line = def.Rows[row];
                for (int x = 0; x < line.Length; x++)
                {
                    char c = line[x];
                    Vector3 center = new Vector3(x + 0.5f, y + 0.5f, 0f);
                    Vector3Int cell = new Vector3Int(x, y, 0);

                    if (c == '#')
                    {
                        tilemap.SetTile(cell, wall);
                    }
                    else if (c == '=')
                    {
                        tilemap.SetTile(cell, platform);
                    }
                    else if (c == 'S')
                    {
                        player.transform.position = center;
                        spawn.transform.position = center;
                    }
                    else if (c >= 'a' && c <= 'c' && c != 'g')
                    {
                        GameObject plate = Make(plateTemplate, ref plateUsed);
                        plate.name = "Plate_" + c;
                        plate.transform.position = center;
                        plates[c] = plate.GetComponent<PressurePlate>();
                    }
                    else if (c == 'G')
                    {
                        GameObject gem = Make(gemTemplate, ref gemUsed);
                        gem.name = "Gem_" + gems.Count;
                        gem.transform.position = center;
                        gems.Add(gem.GetComponent<Gem>());
                    }
                    else if (c == 'A' || c == 'B' || c == 'C')
                    {
                        GameObject door = Make(doorTemplate, ref doorUsed);
                        door.name = "Door_" + c;
                        door.transform.position = new Vector3(x + 0.5f, y + 1f, 0f);
                        doors.Add(door);
                    }
                    else if (c == 'P')
                    {
                        GameObject pad = new GameObject("JumpPad");
                        pad.transform.position = new Vector3(x + 0.5f, y + 0.25f, 0f);
                        pad.AddComponent<BoxCollider2D>();
                        pad.AddComponent<JumpPad>();
                    }
                    else if (c == 'E')
                    {
                        exit.transform.position = new Vector3(x + 0.5f, y + 1f, 0f);
                    }
                }
            }

            // pass 2: lasers and guards (they need the plates from pass 1)
            for (int row = 0; row < def.Rows.Length; row++)
            {
                int y = MapHeight - 1 - row;
                string line = def.Rows[row];
                for (int x = 0; x < line.Length; x++)
                {
                    char c = line[x];
                    if (c == '1' || c == '2' || c == '3' || c == '~' || c == '^')
                    {
                        lasers.Add(MakeLaser(x, y, c, def, plates));
                    }
                    else if (c == 'g')
                    {
                        MakeGuard(x, y, def.GuardRange, guardIdle, guardWalk1, guardWalk2);
                    }
                }
            }

            // doors are wired last, when all plates exist
            foreach (GameObject door in doors)
            {
                char letter = door.name[door.name.Length - 1];
                WireDoorPlates(door, letter, def, plates);
            }

            if (!plateUsed) { UnityEngine.Object.DestroyImmediate(plateTemplate); }
            if (!doorUsed) { UnityEngine.Object.DestroyImmediate(doorTemplate); }
            if (!gemUsed) { UnityEngine.Object.DestroyImmediate(gemTemplate); }

            // exit needs all gems
            SerializedObject exitSo = new SerializedObject(exit.GetComponent<ExitGate>());
            SerializedProperty required = exitSo.FindProperty("_requiredGems");
            required.arraySize = gems.Count;
            for (int i = 0; i < gems.Count; i++)
            {
                required.GetArrayElementAtIndex(i).objectReferenceValue = gems[i];
            }

            exitSo.ApplyModifiedPropertiesWithoutUndo();

            // time loop
            SerializedObject loopSo = new SerializedObject(timeLoop.GetComponent<TimeLoopManager>());
            loopSo.FindProperty("_loopDuration").floatValue = def.LoopDuration;
            loopSo.FindProperty("_maxClones").intValue = def.MaxClones;
            loopSo.ApplyModifiedPropertiesWithoutUndo();

            // level flow
            SerializedObject flowSo = new SerializedObject(flowObject.GetComponent<LevelFlow>());
            flowSo.FindProperty("_loopManager").objectReferenceValue = timeLoop.GetComponent<TimeLoopManager>();
            flowSo.FindProperty("_levelIndex").intValue = index;
            flowSo.FindProperty("_parTime").floatValue = def.ParTime;
            flowSo.FindProperty("_parClones").intValue = def.ParClones;
            flowSo.FindProperty("_hint").stringValue = def.Hint;
            flowSo.ApplyModifiedPropertiesWithoutUndo();

            // camera
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = Mathf.Max(MapHeight / 2f, MapWidth / 2f / (16f / 9f));
            cameraObject.transform.position = new Vector3(MapWidth / 2f, MapHeight / 2f, -10f);
            if (cameraObject.GetComponent<CameraShake>() == null)
            {
                cameraObject.AddComponent<CameraShake>();
            }

            // colour theme of the level
            Color theme = Themes[index % Themes.Length];
            foreach (UnityEngine.Rendering.Universal.Light2D light in UnityEngine.Object.FindObjectsByType<UnityEngine.Rendering.Universal.Light2D>())
            {
                if (light.lightType == UnityEngine.Rendering.Universal.Light2D.LightType.Global)
                {
                    light.color = theme;
                }
            }

            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f * theme.r, 0.08f * theme.g, 0.14f * theme.b, 1f);

            // pause menu
            GameObject pause = new GameObject("PauseMenu");
            pause.AddComponent<PauseMenu>();

            tilemap.CompressBounds();

            // The template stored the collider shape of the old, smaller level. Rebuild it for the new tiles.
            TilemapCollider2D tilemapCollider = ground.GetComponent<TilemapCollider2D>();
            tilemapCollider.enabled = false;
            tilemapCollider.enabled = true;
            tilemapCollider.ProcessTilemapChanges();
            CompositeCollider2D composite = ground.GetComponent<CompositeCollider2D>();
            composite.GenerateGeometry();
            EditorSceneManager.MarkSceneDirty(scene);
            string path = ScenesDir + "/" + LevelCatalog.SceneName(index) + ".unity";
            EditorSceneManager.SaveScene(scene, path);
            Log("Saved " + path);
        }

        private static void WireDoorPlates(GameObject door, char letter, LevelDef def, Dictionary<char, PressurePlate> plates)
        {
            string links = FindLinks(def.DoorLinks, letter);
            SerializedObject so = new SerializedObject(door.GetComponent<Door>());
            SerializedProperty list = so.FindProperty("_plates");

            List<PressurePlate> linked = new List<PressurePlate>();
            foreach (char p in links)
            {
                if (plates.TryGetValue(p, out PressurePlate plate))
                {
                    linked.Add(plate);
                }
            }

            list.arraySize = linked.Count;
            for (int i = 0; i < linked.Count; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = linked[i];
            }

            so.FindProperty("_requireAllPlates").boolValue = linked.Count > 1;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject MakeLaser(int x, int y, char id, LevelDef def, Dictionary<char, PressurePlate> plates)
        {
            GameObject go = new GameObject("Laser_" + id);
            go.transform.position = new Vector3(x + 0.5f, y + 1f, 0f);
            go.transform.localScale = new Vector3(0.3f, 2f, 1f);

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = 6;
            BoxCollider2D box = go.AddComponent<BoxCollider2D>();
            box.size = Vector2.one;
            box.isTrigger = true;
            Laser laser = go.AddComponent<Laser>();

            string links = FindLinks(def.LaserLinks, id);
            List<PressurePlate> linked = new List<PressurePlate>();
            foreach (char p in links)
            {
                if (plates.TryGetValue(p, out PressurePlate plate))
                {
                    linked.Add(plate);
                }
            }

            SerializedObject so = new SerializedObject(laser);
            SerializedProperty list = so.FindProperty("_plates");
            list.arraySize = linked.Count;
            for (int i = 0; i < linked.Count; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = linked[i];
            }

            if (id == '~' || id == '^')
            {
                so.FindProperty("_blink").boolValue = true;
                so.FindProperty("_phase").floatValue = id == '~' ? 0f : 1.2f;
                so.FindProperty("_color").colorValue = new Color(1f, 0.25f, 0.9f, 1f);
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            return go;
        }

        private static void MakeGuard(int x, int y, float range, Sprite idle, Sprite walk1, Sprite walk2)
        {
            GameObject go = new GameObject("Guard");
            go.transform.position = new Vector3(x + 0.5f, y + 0.5f, 0f);

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = idle;
            renderer.sortingOrder = 8;

            Rigidbody2D body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0f;

            BoxCollider2D box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(0.7f, 0.9f);
            box.isTrigger = true;

            Guard guard = go.AddComponent<Guard>();
            SerializedObject so = new SerializedObject(guard);
            so.FindProperty("_range").floatValue = range;
            so.FindProperty("_idle").objectReferenceValue = idle;
            so.FindProperty("_walk1").objectReferenceValue = walk1;
            so.FindProperty("_walk2").objectReferenceValue = walk2;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Links look like "A:ab,B:c": object letter, colon, plate letters.</summary>
        private static string FindLinks(string table, char id)
        {
            if (string.IsNullOrEmpty(table))
            {
                return string.Empty;
            }

            foreach (string entry in table.Split(','))
            {
                string[] parts = entry.Split(':');
                if (parts.Length == 2 && parts[0].Length == 1 && parts[0][0] == id)
                {
                    return parts[1];
                }
            }

            return string.Empty;
        }

        private static GameObject Make(GameObject template, ref bool templateUsed)
        {
            if (!templateUsed)
            {
                templateUsed = true;
                return template;
            }

            return UnityEngine.Object.Instantiate(template);
        }

        private static Sprite LoadSprite(string fileName)
        {
            foreach (UnityEngine.Object asset in AssetDatabase.LoadAllAssetsAtPath(SpritesDir + fileName + ".png"))
            {
                if (asset is Sprite sprite)
                {
                    return sprite;
                }
            }

            return null;
        }

        // ---------------------------------------------------------------- menu and project

        private static void BuildMenuScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.05f, 0.05f, 0.12f, 1f);
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            cameraObject.AddComponent<AudioListener>();

            GameObject menuObject = new GameObject("MainMenu");
            MainMenu menu = menuObject.AddComponent<MainMenu>();
            SerializedObject so = new SerializedObject(menu);
            so.FindProperty("_playerIdle").objectReferenceValue = LoadSprite("player_idle");
            so.FindProperty("_playerWalk1").objectReferenceValue = LoadSprite("player_walk1");
            so.FindProperty("_playerWalk2").objectReferenceValue = LoadSprite("player_walk2");
            so.FindProperty("_cloneIdle").objectReferenceValue = LoadSprite("clone_idle");
            so.FindProperty("_cloneWalk1").objectReferenceValue = LoadSprite("clone_walk1");
            so.FindProperty("_cloneWalk2").objectReferenceValue = LoadSprite("clone_walk2");
            so.FindProperty("_gem").objectReferenceValue = LoadSprite("loot_gem");
            so.FindProperty("_exit").objectReferenceValue = LoadSprite("exit");
            so.FindProperty("_tile").objectReferenceValue = LoadSprite("tile_floor");
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenesDir + "/" + LevelCatalog.MenuScene + ".unity");
            Log("Saved main menu.");
        }

        private static string[] ScenePaths()
        {
            List<string> paths = new List<string> { ScenesDir + "/" + LevelCatalog.MenuScene + ".unity" };
            for (int i = 0; i < LevelCatalog.Count; i++)
            {
                paths.Add(ScenesDir + "/" + LevelCatalog.SceneName(i) + ".unity");
            }

            return paths.ToArray();
        }

        private static void SetupProject()
        {
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
            foreach (string path in ScenePaths())
            {
                scenes.Add(new EditorBuildSettingsScene(path, true));
            }

            EditorBuildSettings.scenes = scenes.ToArray();

            PlayerSettings.productName = "Rewind Heist";
            PlayerSettings.companyName = "Solo Project";
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;
        }

        // ---------------------------------------------------------------- auto run (used while developing)

        internal static void Log(string message)
        {
            Debug.Log("[RewindHeistBuilder] " + message);
            try
            {
                File.AppendAllText("build_log.txt", DateTime.Now.ToString("HH:mm:ss") + "  " + message + "\n");
            }
            catch (Exception)
            {
                // logging must never break the build
            }
        }
    }

    /// <summary>
    /// If a file named build_request.txt exists in the project folder, runs what it says after the next compile:
    /// "levels", "build" or "all". Handy for building without clicking menus.
    /// </summary>
    [InitializeOnLoad]
    internal static class BuilderAutoRun
    {
        private const string Marker = "build_request.txt";

        static BuilderAutoRun()
        {
            EditorApplication.delayCall += Check;
        }

        private static void Check()
        {
            if (!File.Exists(Marker) || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            string request = File.ReadAllText(Marker).Trim().ToLowerInvariant();
            File.Delete(Marker);

            try
            {
                if (request == "levels" || request == "all")
                {
                    RewindHeistBuilder.BuildEverything();
                }

                if (request == "autoplay")
                {
                    AutoplayMenu.Run();
                }

                if (request == "build" || request == "all")
                {
                    RewindHeistBuilder.BuildWindows();
                }
            }
            catch (Exception exception)
            {
                RewindHeistBuilder.Log("ERROR: " + exception);
            }
        }
    }
}
