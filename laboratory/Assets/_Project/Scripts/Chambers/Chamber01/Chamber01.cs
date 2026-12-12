using UnityEngine;
using System.Linq;
using System.Collections.Generic;

namespace Lab
{
    public class Chamber01 : MonoBehaviour
    {
        public GameObject[] models;
        public Shader lit, unlit;
        readonly Dictionary<string, Material> mats = new();
        void Mat(string name, string rgb, bool glow = false)
        {
            ColorUtility.TryParseHtmlString("#" + rgb, out var color);
            mats[name] = new Material(glow ? unlit : lit)
            {
                name = name,
                color = color
            };
        }

        GameObject Obj(string name, Vector3 p, Transform parent = null)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent);
            g.transform.position = p;
            return g;
        }

        GameObject Box(string name, Vector3 p, Vector3 size, string mat, Transform parent = null, bool solid = true)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = name;
            g.transform.position = p;
            g.transform.localScale = size;
            g.transform.SetParent(parent);
            g.GetComponent<Renderer>().sharedMaterial = mats[mat];
            if (!solid)
                g.GetComponent<Collider>().enabled = false;
            return g;
        }

        BoxCollider BoundsBox(GameObject g, Vector3 size, Vector3 center = default, bool trigger = false)
        {
            var box = g.AddComponent<BoxCollider>();
            box.size = size;
            box.center = center;
            box.isTrigger = trigger;
            return box;
        }

        T Zone<T>(Vector3 p, Vector3 size)
            where T : Component
        {
            var g = Obj(typeof(T).Name, p);
            BoundsBox(g, size, default, true);
            return g.AddComponent<T>();
        }

        Transform Find(GameObject g, string n) => g.GetComponentsInChildren<Transform>(true).First(t => t.name == n);
        GameObject Model(string name, Vector3 p, float yaw = 0)
        {
            var prefab = models.FirstOrDefault(m => m && m.name == "SM_" + name.Split('/')[1]);
#if UNITY_EDITOR
        if (!prefab)
            prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Art/Models/" + name.Replace("/", "/SM_") + ".fbx");
#endif
            var g = Object.Instantiate(prefab);
            g.name = prefab.name;
            g.transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0));
            foreach (var r in g.GetComponentsInChildren<Renderer>())
            {
                string n = r.sharedMaterial.name;
                r.sharedMaterial = mats[n.Contains("Cyan") || n.Contains("Water") ? "Ice" : n.Contains("White") ? "Shell" : n.Contains("Red") ? "Red" : n.Contains("Dark") ? "Ink" : n.Contains("Grey") ? "Alloy" : "Steel"];
                if (n == "M_Glass")
                    r.enabled = false;
            }

            return g;
        }

        TextMesh Label(string text, Vector3 pos, float scale, Transform parent = null)
        {
            var t = Obj("Label", pos, parent).AddComponent<TextMesh>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.GetComponent<Renderer>().sharedMaterial = t.font.material;
            t.anchor = TextAnchor.MiddleCenter;
            t.fontSize = 72;
            t.characterSize = scale;
            t.text = text;
            return t;
        }

        void Awake()
        {
            Mat("Shell", "D5E1E5");
            Mat("Ink", "14212F");
            Mat("Steel", "688399");
            Mat("Alloy", "375468");
            Mat("Floor", "263645");
            Mat("Ice", "40EFFF", true);
            Mat("Red", "FF353B", true);
            Mat("Green", "41FF97", true);
            Mat("Light", "EBFAFF", true);
            Mat("Amber", "FFAA30");
            Mat("Slab", "84909A");
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.52f, .59f, .67f);
            var light = Obj("Key", new(0, 8, 0)).AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(55, -35, 0);
            light.intensity = 1.05f;
            light.shadows = LightShadows.Soft;
            BuildRoom();
            BuildBalcony();
            BuildPuzzle();
        }

        void BuildRoom()
        {
            var room = Obj("01   /   MASS + HEIGHT", default).transform;
            for (int i = -1; i <= 1; i += 2)
            {
                Box("Floor", new(0, -.15f, i * 4), new(10, .3f, 6), "Floor", room);
                Box("Floor", new(i * 3, -.15f, 0), new(4, .3f, 2), "Floor", room);
                Box("Pit", new(0, -2, i * 1.1f), new(2, 4, .2f), "Ink", room);
                Box("Pit", new(i * 1.1f, -2, 0), new(.2f, 4, 2), "Ink", room);
                for (int j = -3; j <= 3; j++)
                {
                    Box("Panel", new(i * 5.1f, 4.5f, j * 2), new(.2f, 9, 2), "Shell", room);
                    Box("Joint", new(i * 4.995f, 4.5f, j * 2 - 1), new(.01f, 9, .025f), "Steel", room, false);
                }

                Box("End wall", new(0, 4.5f, i * 7.1f), new(10, 9, .2f), "Shell", room);
                Box("Skirting", new(i * 4.96f, .22f, 0), new(.08f, .44f, 14), "Alloy", room);
                Box("Guide", new(i * 1.08f, .005f, 0), new(.08f, .01f, 2.18f), "Amber", room, false);
                Box("Guide", new(0, .005f, i * 1.08f), new(2.18f, .01f, .08f), "Amber", room, false);
                Box("Luminaire", new(i * 3, 8.92f, 0), new(.48f, .1f, 12), "Light", room);
                for (int j = -1; j <= 1; j += 2)
                {
                    var l = Obj("Cold white", new(i * 2.7f, 7.8f, j * 3), room).AddComponent<Light>();
                    l.range = 11;
                    l.intensity = 5;
                    l.color = new Color(.78f, .91f, 1);
                }
            }

            Box("Ceiling", new(0, 9.1f, 0), new(10, .2f, 14), "Shell", room);
            Box("Index", new(0, 4.5f, 6.94f), new(4, 9, .1f), "Ink", room);
            Label("01", new(0, 7, 6.85f), .28f, room);
            Label("m = ρ · V     /     E = m · g · h", new(0, 3.4f, 6.84f), .039f, room);
            var tally = Obj("TallyMarks", new(-4.98f, 1.55f, -5), room).transform;
            var patch = GameObject.CreatePrimitive(PrimitiveType.Quad);
            patch.transform.SetParent(tally, false);
            patch.transform.localPosition = new Vector3(-.01f, 0, .45f);
            patch.transform.localRotation = Quaternion.Euler(0, -90, 0);
            patch.transform.localScale = new Vector3(1.1f, .46f, 1);
            patch.GetComponent<Renderer>().sharedMaterial = mats["Shell"];
            patch.GetComponent<Collider>().enabled = false;
            for (int i = 0; i < 15; i++)
            {
                bool slash = i % 5 == 4;
                var mark = Box("Scratch", tally.position + new Vector3(0, 0, (i - (slash ? 2.5f : 0)) * .064f), new(.012f, slash ? .34f : .25f, .014f), "Ink", tally, false);
                mark.transform.Rotate(slash ? 62 : 3 + i % 4, 0, 0);
            }
        }

        void BuildBalcony()
        {
            var deck = Obj("Balcony", default).transform;
            Box("Deck", new(-2, 4.88f, 1.35f), new(6, .24f, 2), "Alloy", deck);
            Box("Stripe", new(-2, 4.94f, .341f), new(6, .07f, .02f), "Amber", deck, false);
            foreach (float z in new[] { .42f, 2.28f })
            {
                foreach (float x in new[] { -4.8f, -3.65f, -1.95f, -.87f })
                {
                    Box("Post", new(x, 5.5f, z), new(.065f, 1, .065f), "Ink", deck);
                }

                foreach (float x in new[] { -4.22f, -1.41f })
                    Box("Rail", new(x, 6, z), new(1.2f, .08f, .08f), "Amber", deck);
            }

            Box("Back rail", new(0, 6, 2.3f), new(1.85f, .08f, .08f), "Amber", deck);
            Box("Support", new(-1.55f, 2.4f, 2.17f), new(.24f, 4.8f, .24f), "Alloy", deck);
            foreach (float x in new[] { -3.3f, -2.3f })
                Box("Ladder upright", new(x, 2.5f, .23f), new(.08f, 5, .08f), "Ink", deck, false);
            for (int i = 1; i <= 16; i++)
                Box("Rung", new(-2.8f, .3f * i, .22f), new(1, .06f, .07f), "Amber", deck, false);
            Zone<Ladder>(new(-2.8f, 2.54f, -.2f), new(.96f, 5.2f, .7f));
            Zone<LevelExit>(new(0, -4, 0), new(2, 1, 2));
            Zone<KillZone>(new(0, -22, 0), new(100, 4, 100));
        }

        void BuildPuzzle()
        {
            var start = new Vector3(-1.1f, .02f, -5.4f);
            Zone<Checkpoint>(start, new(1, 2, 1));
            var pg = Obj("Player", start);
            pg.SetActive(false);
            var cap = pg.AddComponent<CapsuleCollider>();
            cap.height = 1.8f;
            cap.radius = .35f;
            cap.center = Vector3.up * .9f;
            var rb = pg.AddComponent<Rigidbody>();
            rb.mass = 75;
            rb.useGravity = false;
            rb.freezeRotation = true;
            var player = pg.AddComponent<PlayerController>();
            player.fader = pg.AddComponent<ScreenFader>();
            var cam = Obj("Main Camera", start + Vector3.up * 1.65f, pg.transform);
            cam.tag = "MainCamera";
            cam.AddComponent<AudioListener>();
            var camera = cam.AddComponent<Camera>();
            camera.nearClipPlane = .025f;
            camera.fieldOfView = 72;
            player.view = cam.transform;
            var hand = player.hand = cam.AddComponent<Manipulator>();
            var model = Model("Shared/Manipulator", cam.transform.position + new Vector3(.208f, -.176f, .36f), -12);
            model.transform.SetParent(cam.transform, true);
            hand.emitter = Find(model, "EmitterGlow");
            hand.beam = cam.AddComponent<LineRenderer>();
            hand.beam.widthMultiplier = .013f;
            hand.beam.sharedMaterial = mats["Ice"];
            hand.beam.enabled = false;
            var door = Model("Shared/Door", new(0, 0, -6.75f));
            door.SetActive(false);
            var d = door.AddComponent<Door>();
            d.left = Find(door, "Door_L");
            d.right = Find(door, "Door_R");
            d.left.gameObject.AddComponent<BoxCollider>();
            d.right.gameObject.AddComponent<BoxCollider>();
            d.lamp = Find(door, "StatusLamp").GetComponent<Renderer>();
            d.red = mats["Red"];
            d.green = mats["Green"];
            var eye = Model("Shared/AIEye", new(0, 8.95f, 3));
            var ai = eye.AddComponent<ChamberIntro>();
            ai.head = Find(eye, "Head");
            ai.lens = Find(eye, "Lens");
            ai.player = cam.transform;
            ai.voice = eye.AddComponent<AIVoice>();
            var cg = Model("Chamber01/WaterCube", new(-2.25f, .025f, -2.75f), 180);
            cg.SetActive(false);
            var col = BoundsBox(cg, Vector3.one, Vector3.up * .5f);
            var slide = new PhysicsMaterial("Slide")
            {
                dynamicFriction = .04f,
                staticFriction = .04f,
                frictionCombine = PhysicsMaterialCombine.Minimum
            };
            col.sharedMaterial = slide;
            var cube = cg.AddComponent<WaterCube>();
            cube.body = cg.AddComponent<Rigidbody>();
            cube.body.mass = 20;
            cube.body.freezeRotation = true;
            cube.body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            cg.AddComponent<Grabbable>();
            cube.water = Find(cg, "Water_Level");
            cube.label = Label("m = 20 kg", cg.transform.position + Vector3.up * 1.21f, .019f, cg.transform);
            cube.label.color = new Color(.1f, .9f, 1);
            cube.label.gameObject.SetActive(false);
            var sg = Model("Chamber01/FillStation", new(0, 5, 1.02f), 180);
            sg.SetActive(false);
            var station = sg.AddComponent<FillStation>();
            BoundsBox(sg, new(.57f, .24f, .57f), Vector3.up * .1f, true);
            station.wheel = Find(sg, "ValveWheel");
            station.coupling = Find(sg, "Coupling");
            foreach (var t in new[] { station.wheel, station.coupling })
            {
                var control = t.gameObject.AddComponent<StationControl>();
                control.station = station;
                control.valve = t == station.wheel;
                var hitBox = t.gameObject.AddComponent<BoxCollider>();
                if (control.valve)
                {
                    var size = hitBox.size;
                    size.y *= 4;
                    hitBox.size = size;
                }
            }

            foreach (string n in new[] { "Coupling_Glow", "Coupling_Tip" })
            {
                var t = Find(sg, n);
                if (!t.IsChildOf(station.coupling))
                    t.SetParent(station.coupling, true);
                t.gameObject.AddComponent<BoxCollider>();
            }

            ai.slab = CreateSlab(player, ai.voice);
            foreach (var go in new[] { pg, door, cg, sg }) go.SetActive(true);
        }

        BreakableSlab CreateSlab(PlayerController player, AIVoice voice)
        {
            var slab = Box("Cracked slab", new(0, -.1f, 0), new(2, .2f, 2), "Slab").AddComponent<BreakableSlab>();

            slab.voice = voice;
            slab.player = player;
            slab.cracks = new Transform[3];
            var rng = new System.Random(1);
            for (int i = 0; i < 4; i++)
            {
                var group = Obj("Fracture", default, slab.transform).transform;
                for (int j = 0; j < 5; j++)
                {
                    Vector3 p = new(0, .006f, 0);
                    for (int k = 0; k < 4; k++)
                    {
                        float a = j * 1.257f + i * .32f + (float)rng.NextDouble() - .5f;
                        var dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                        var line = Box("Fissure", p + dir * .12f, new(.018f, .007f, .26f), "Ink", group, false);
                        line.transform.forward = dir;
                        p += dir * .24f;
                    }
                }

                if (i > 0)
                {
                    slab.cracks[i - 1] = group;
                    group.gameObject.SetActive(false);
                }
            }

            var dust = slab.dust = Obj("Dust", Vector3.up * .1f).AddComponent<ParticleSystem>();
            dust.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = dust.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = .28f;
            main.startLifetime = .75f;
            main.startSpeed = 2;
            main.startSize = .09f;
            var emission = dust.emission;
            emission.rateOverTime = 350;
            var shape = dust.shape;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = .85f;
            dust.transform.rotation = Quaternion.Euler(-90, 0, 0);
            dust.GetComponent<Renderer>().sharedMaterial = mats["Shell"];
            return slab;
        }
    }
}
