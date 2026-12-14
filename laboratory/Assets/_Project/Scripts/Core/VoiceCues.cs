using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Lab
{
    // Watches the puzzle state of chambers 02–06 and the finale and asks N.A.V.I. for situational lines.
    // It only reads public state, so the chamber scripts stay as they are.
    public sealed class VoiceCues : MonoBehaviour
    {
        static VoiceCues instance;

        PlayerController player;
        Rigidbody body;
        LevelLoader loader;
        string scene;
        int chamber;
        float sceneStart, respawnedAt=-9;
        int idleStage, respawns;
        bool leaving;
        readonly System.Collections.Generic.HashSet<string> fired=new();

        GravityManager gravity;
        SurfaceDetector surface;
        Launcher launcher;
        LaserBeam laser;
        Lidar lidar;
        FinalSequence finale;
        Credits credits;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if(instance)return;
            var go=new GameObject("VoiceCues");
            DontDestroyOnLoad(go);
            instance=go.AddComponent<VoiceCues>();
        }

        void Awake()
        {
            SceneManager.sceneLoaded+=OnScene;
            OnScene(SceneManager.GetActiveScene(),LoadSceneMode.Single);
        }
        void OnDestroy()=>SceneManager.sceneLoaded-=OnScene;

        void OnScene(Scene s,LoadSceneMode mode)
        {
            if(player)player.respawned-=OnRespawn;
            scene=s.name;
            chamber=scene.StartsWith("Chamber") && int.TryParse(scene.Substring(7),out var n)?n:0;
            sceneStart=Time.time;
            idleStage=respawns=boutStage=0;lastIdle=0;leaving=false;respawnedAt=-9;
            fired.Clear();
            player=FindAnyObjectByType<PlayerController>();
            body=player?player.GetComponent<Rigidbody>():null;
            loader=player?player.GetComponent<LevelLoader>():null;
            if(player)player.respawned+=OnRespawn;
            gravity=FindAnyObjectByType<GravityManager>();
            surface=FindAnyObjectByType<SurfaceDetector>();
            launcher=FindAnyObjectByType<Launcher>();
            laser=FindAnyObjectByType<LaserBeam>();
            lidar=FindAnyObjectByType<Lidar>();
            finale=FindAnyObjectByType<FinalSequence>();
            credits=FindAnyObjectByType<Credits>();
            ResetState();
        }

        // Says a line once per scene visit.
        bool Once(string id)
        {
            if(!fired.Add(id))return false;
            Narrator.Say(id);
            return true;
        }
        static int Cycles=>PlayerPrefs.GetInt(FinalSequence.Cycles);
        float Elapsed=>Time.time-sceneStart;

        bool Near(Component target,float distance)
            => target && (player.transform.position-target.transform.position).sqrMagnitude<distance*distance;

        bool Looking(Component target,float distance,float cos=.96f)
        {
            if(!target)return false;
            var v=target.transform.position-player.view.position;
            return v.sqrMagnitude<distance*distance && Vector3.Dot(v.normalized,player.view.forward)>cos;
        }

        void OnRespawn()
        {
            respawnedAt=Time.time;
            respawns++;
            switch(chamber)
            {
                case 2:Narrator.Say("vo_c2_fall");break;
                case 3:
                    if(surface && surface.gate.activeSelf)break;
                    Narrator.Say(respawns==1?"vo_c3_miss_01":respawns==2?"vo_c3_miss_02":"vo_c3_miss_03");
                    break;
                case 4:if(launcher && launcher.won)Narrator.Say("vo_c4_self_miss");break;
                case 6:
                    if(lidar && !lidar.dark)break;
                    Narrator.Say(respawns==1?"vo_c6_fall_01":"vo_c6_fall_02");
                    break;
            }
        }

        void Update()
        {
            if(!player || Time.timeScale==0)return;
            if(chamber>=2 && chamber<=6)
            {
                if(Elapsed>.6f && chamber<=3)Once($"vo_c{chamber}_enter");
                Idle();
                Leave();
            }
            switch(chamber)
            {
                case 2:if(gravity)Chamber2();break;
                case 3:if(surface)Chamber3();break;
                case 4:if(launcher)Chamber4();break;
                case 5:if(laser)Chamber5();break;
                case 6:if(lidar)Chamber6();break;
            }
            if(finale)Finale();
            if(credits && Elapsed>5.4f)Once("vo_fin_credits");
        }

        // Escalating hints: each quiet stretch of 60, 90 and 120 seconds gives the next one.
        float lastIdle;
        int boutStage;
        void Idle()
        {
            var idle=player.hand.hud.idle;
            if(!idle || leaving)return;
            float since=idle.Since;
            if(since<lastIdle)boutStage=0;
            lastIdle=since;
            if(idleStage<3 && since>60+30*boutStage)
            {
                idleStage++;boutStage++;
                Narrator.Say($"vo_c{chamber}_idle_0{idleStage}");
            }
        }

        void Leave()
        {
            if(leaving || !loader || !loader.Leaving)return;
            leaving=true;
            // Remember how long this chamber took, to notice a suspiciously fast run in the next cycle.
            string key="vo.time."+scene;
            float took=Elapsed, last=PlayerPrefs.GetFloat(key,0);
            PlayerPrefs.SetFloat(key,took);
            if(Cycles>0 && last>0 && took<last*.5f)Narrator.Say("vo_loop_fast");
            Narrator.Say($"vo_c{chamber}_exit");
        }

        // ---- Chamber 02: gravity ----
        bool wasInverted;
        float invertedSince;
        int ports=-1, jumps;
        bool grounded;
        void Chamber2()
        {
            var g=gravity;
            var held=player.hand.Held;
            if(held && (held==g.first.Body || held==g.second.Body))
            {
                if(Once("vo_c2_battery") && Cycles>0 && Elapsed<10)Narrator.Say("vo_loop_slip_c2");
            }
            int filled=0;
            foreach(var p in new[]{g.field,g.liftPort,g.lockA,g.lockB})if(p.cell)filled++;
            if(ports>=0 && filled>ports)
            {
                if(g.field.cell && !fired.Contains("vo_c2_physics")){Once("vo_c2_physics");Once("vo_c2_weak");}
                else Once("vo_c2_socket");
            }
            ports=filled;
            if(g.Solved){Once("!vo_c2_success");return;}
            if(!g.field.cell)
            {
                if(Looking(g.field,9,.93f))Once("vo_c2_generator");
                // Aimless jumping at normal gravity.
                bool up=body.linearVelocity.y>3.2f;
                if(up && grounded)jumps++;
                grounded=!up && Mathf.Abs(body.linearVelocity.y)<.05f;
                if(jumps>=3)Once("vo_c2_jump");
            }
            bool inverted=player.gravityDir.y>0;
            if(inverted && !wasInverted){Once("vo_c2_invert");invertedSince=Time.time;}
            if(inverted && Time.time-invertedSince>2.6f)Once("vo_c2_ceiling");
            if(!inverted && wasInverted && g.field.cell)Once("vo_c2_return");
            wasInverted=inverted;
            if(!g.liftPort.cell && Near(g.liftPort,3.2f))Once("vo_c2_lift");
            if(g.arcs.Length>0 && (player.transform.position-g.arcs[0].bounds.center).sqrMagnitude<4.5f*4.5f)Once("vo_c2_contacts");
            if(!g.lockA.cell && !g.lockB.cell && (Near(g.lockA,3.5f)||Near(g.lockB,3.5f)))Once("vo_c2_airlock");
        }

        // ---- Chamber 03: friction and elasticity ----
        int slot=-1;
        float slideSince, stickSince;
        SurfaceDetector.Phase phase;
        TrackControl stand;
        void Chamber3()
        {
            var s=surface;
            if(!stand)stand=FindAnyObjectByType<TrackControl>();
            if(s.gate.activeSelf)
            {
                if(Once("!vo_c3_success") && Cycles>0 && respawns==0)Narrator.Say("vo_loop_slip_c3");
                return;
            }
            var now=s.phase;
            if(now!=phase)
            {
                if(now==SurfaceDetector.Phase.Slide){Once("vo_c3_ice");slideSince=Time.time;}
                if(now==SurfaceDetector.Phase.Rebound)Once("vo_c3_bounce");
                if(now==SurfaceDetector.Phase.Adhesive){Once("vo_c3_polymer");stickSince=Time.time;}
                if(now==SurfaceDetector.Phase.Launch)Once("vo_c3_land");
                phase=now;
            }
            if(now==SurfaceDetector.Phase.Slide && Time.time-slideSince>1.3f)Once("vo_c3_slope");
            if(now==SurfaceDetector.Phase.Adhesive && Time.time-stickSince>3)Once("vo_c3_aim");
            if(Near(stand,3.5f))Once("vo_c3_stand");
            if(s.testing)Once("vo_c3_test");
            if(slot>=0 && s.slot!=slot)Once("vo_c3_carriage");
            slot=s.slot;
        }

        // ---- Chamber 04: momentum ----
        bool running, editing, flew;
        Rigidbody leader;
        float angle=-1, landedAt=-1;
        int launches;
        void Chamber4()
        {
            var l=launcher;
            if(!l.ready && Looking(l.first,9,.94f))Once("vo_c4_carts");
            if(l.running && !running)leader=l.first;
            if(!l.running && running && !l.ready)
            {
                if(leader!=l.first)Once("vo_c4_swap");
                else Once("vo_c4_weak");
            }
            running=l.running;
            if(l.ready)Once("vo_c4_contact");
            bool edit=l.ready && player.modal;
            if(edit && !editing)Once("vo_c4_terminal");
            if(edit && angle>=0 && (!Mathf.Approximately(angle,l.angle.value)))Once("vo_c4_arc");
            angle=edit?l.angle.value:-1;
            editing=edit;
            if(l.flying)Once("vo_c4_cargo");
            if(!l.won)return;
            if(!player.inFlight && Vector3.Distance(player.transform.position,l.pad.position)<1.4f)Once("vo_c4_self_on");
            if(player.inFlight && !flew){launches++;Once("vo_c4_self_launch");landedAt=-1;}
            if(!player.inFlight && flew)landedAt=Time.time;
            flew=player.inFlight;
            // A landing counts when no respawn follows it.
            if(landedAt>0 && Time.time-landedAt>1.4f)
            {
                if(respawnedAt<landedAt-.1f)Narrator.Say(launches==1?"!vo_c4_success_first":"!vo_c4_success");
                landedAt=-1;
            }
        }

        // ---- Chamber 05: light ----
        float charge, carriageX=float.NaN, level=float.NaN, splitFor;
        void Chamber5()
        {
            var b=laser;
            var held=player.hand.Held;
            if(held && held.GetComponent<OpticMirror>())Once("vo_c5_mirror");
            if(b.gate.activeSelf)return;
            if(b.split)Once("vo_c5_prism");
            if(b.unlocked && Looking(b.receiver,10,.95f))Once("vo_c5_red");
            if(float.IsNaN(carriageX))carriageX=b.carriage.position.x;
            if(Mathf.Abs(b.carriage.position.x-carriageX)>.2f)Once("vo_c5_tank");
            if(float.IsNaN(level))level=b.level;
            if(Mathf.Abs(b.level-level)>.06f)Once("vo_c5_valve");
            splitFor=b.split && !b.hit?splitFor+Time.deltaTime:0;
            if(splitFor>5)
            {
                Once("vo_c5_slit");
                if(fired.Contains("vo_c5_tank"))Once("vo_c5_water");
            }
            if(b.blocked)Once("vo_c5_block");
            if(charge>.25f && b.charge==0)Once("vo_c5_hold");
            charge=b.charge;
            if(!player.Inspecting && Keyboard.current?.rKey.wasPressedThisFrame==true && Elapsed>2)Once("vo_c5_reset");
        }

        // ---- Chamber 06: lidar in the dark ----
        int pulses, scans;
        float lastPulse=-9, firstScan=-1, quietSince;
        void Chamber6()
        {
            var d=lidar;
            if(!d.dark)return;
            if(d.pulses!=pulses)
            {
                if(Time.time-lastPulse>.45f)
                {
                    scans++;
                    if(scans==1){Once("vo_c6_first_scan");firstScan=Time.time;}
                    if(scans==2)Once("vo_c6_physics");
                    if(scans==3)Once("vo_c6_colors");
                }
                lastPulse=Time.time;pulses=d.pulses;
            }
            if(scans==0 && Elapsed>8)Once("vo_c6_scanner");
            if(firstScan>0 && Time.time-firstScan>7.2f)Once("vo_c6_fade");
            if(Looking(d.observer.lens,18,.97f))Once("vo_c6_eye");
            if(Near(d,3.2f))Once("vo_c6_breaker");
            // Walking without scanning.
            bool moving=new Vector2(body.linearVelocity.x,body.linearVelocity.z).sqrMagnitude>1;
            if(!moving || Time.time-lastPulse<1)quietSince=Time.time;
            if(scans>0 && Time.time-quietSince>15)Once("vo_c6_blind");
        }

        // ---- Finale ----
        float shown=-1;
        void Finale()
        {
            if(!finale.started)
            {
                if(Elapsed>10)Once("vo_fin_wait");
                return;
            }
            if(shown<0){shown=Time.time;Once("!vo_fin_window");}
            float t=Time.time-shown;
            if(t>=4.65f)Once(Cycles>0?"vo_loop_fin_doors":"vo_fin_doors");
            if(t>=6)Once("vo_fin_gas");
            // The speech starts with the projection going dark (FinalSequence, 10.6 s); its parts follow the camera.
            if(t>=14.2f)Once("vo_fin_speech_02");
            if(t>=18.4f)Once("vo_fin_speech_03");
        }

        void ResetState()
        {
            wasInverted=false;ports=-1;jumps=0;grounded=true;
            slot=-1;phase=SurfaceDetector.Phase.Walk;stand=null;
            running=editing=flew=false;leader=null;angle=-1;landedAt=-1;launches=0;
            charge=0;carriageX=level=float.NaN;splitFor=0;
            pulses=scans=0;lastPulse=-9;firstScan=-1;quietSince=Time.time;
            shown=-1;
            if(lidar)pulses=lidar.pulses;
        }
    }
}
