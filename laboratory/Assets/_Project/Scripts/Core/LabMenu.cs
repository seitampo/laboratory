using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lab
{
    public sealed class LabMenu : MonoBehaviour
    {
        public GameObject panel;
        public RectTransform layout, logo;
        public CanvasGroup content;
        public TMP_Text heading, detail, keys;
        public MenuLine[] rows;
        public UnityEngine.Audio.AudioMixer mixer;
        public PlayerController player;
        public Image curtain;
        public MenuBackdrop backdrop;
        public bool pauseMenu;

        public static readonly Color Ice=new(.32f,.9f,1f);
        static readonly string[] Volume={"Music","SFX","Voice"};
        static readonly string[] Channels={"Музыка","Эффекты","Голос"};
        static readonly int[] Widths={1280,1600,1920,2560,3840};
        static readonly string[] Chambers={"Потенциал","Притяжение","Трение и упругость","Импульс","Свет","Эхо"};
        const int Home=0,Options=1,Levels=2,Restart=3;
        int page, selected, returnIndex;
        bool loading, dirty;
        float opened, repeat, idleSince;
        public bool InSubmenu=>panel.activeSelf && page!=Home;
        public bool Loading=>loading;
        public static float Sensitivity=>PlayerPrefs.GetFloat("mouse",.12f);
        int Resolution=>Mathf.Clamp(PlayerPrefs.GetInt("resolution",2),0,Widths.Length-1);
        bool Full=>PlayerPrefs.GetInt("fullscreen",1)==1;
        static string Saved=>PlayerPrefs.GetString("lastChamber","");
        static bool CanContinue=>Saved.Length>0 && Application.CanStreamedLevelBeLoaded(Saved);

        void Awake()
        {
            for(int i=0;i<rows.Length;i++)
            {
                int slot=i;
                var r=rows[i];
                r.button.onClick.AddListener(()=>Click(slot));
                if(r.slider)r.slider.onValueChanged.AddListener(v=>AdjustSlider(slot,v));
                if(r.less)r.less.onClick.AddListener(()=>Adjust(slot,-1));
                if(r.more)r.more.onClick.AddListener(()=>Adjust(slot,1));
            }
        }

        void Start()
        {
            if(!EventSystem.current)
                new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));
            if(!pauseMenu)
            {
                Cursor.lockState=CursorLockMode.None;
                Cursor.visible=true;
                Time.timeScale=1;
                ApplyDisplay();
                int count=Mathf.Min(20,PlayerPrefs.GetInt(FinalSequence.Cycles));
                for(int i=0;i<count;i++)
                {
                    var scratch=new GameObject("Cycle",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
                    scratch.raycastTarget=false;
                    scratch.color=new Color(.71f,.83f,.84f,.52f);
                    var r=scratch.rectTransform;
                    r.SetParent(logo,false);
                    r.anchorMax=r.anchorMin=Vector2.right;
                    bool cross=i%5==4;
                    r.sizeDelta=new(1.7f,cross?29:19+i%3);
                    r.anchoredPosition=new(-9-38*(i/5)-(cross?8:5*i),-23);
                    r.localRotation=Quaternion.Euler(0,0,cross?-56:-9+i%4*4);
                }
                Show(Home);
                StartCoroutine(Reveal());
                Narrator.Say("menu");
            }
            foreach(var key in Volume)ApplyVolume(key);
        }

        IEnumerator Reveal()
        {
            for(float t=0;t<1 && !loading;t+=Time.unscaledDeltaTime/.34f)
            {
                curtain.color=new Color(.006f,.015f,.023f,1-t);
                yield return null;
            }
            if(!loading)curtain.color=Color.clear;
        }

        void ApplyVolume(string key)
        {
            if(mixer)mixer.SetFloat(key,20*Mathf.Log10(Mathf.Max(.0001f,PlayerPrefs.GetInt(key,80)*.01f)));
        }

        void ApplyDisplay()
        {
            int w=Widths[Resolution];
            if(!Application.isEditor)Screen.SetResolution(w,w*9/16,Full?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
        }

        void Flush()
        {
            if(!dirty)return;
            PlayerPrefs.Save();
            dirty=false;
        }
        void OnDisable()=>Flush();

        public void Focus(int i)
        {
            if(loading || !rows[i].gameObject.activeSelf || !rows[i].button.interactable)return;
            if(!pauseMenu && page==Home && i==4 && selected!=4 && Application.isPlaying)Narrator.Say("vo_menu_quit_01");
            if(selected!=i && Application.isPlaying)LabAudio.Play("ui_hover");
            selected=i;
            idleSince=Time.unscaledTime;
            if(backdrop)backdrop.Selection(i,page);
        }

        void Navigate(int step)
        {
            float top=float.NegativeInfinity,best=float.PositiveInfinity;
            int wrap=selected,closest=-1;
            foreach(var r in rows)
            {
                if(!r.gameObject.activeSelf || !r.button.interactable)continue;
                float y=r.rect.anchoredPosition.y*step;
                float distance=rows[selected].rect.anchoredPosition.y*step-y;
                if(y>top){top=y;wrap=r.index;}
                if(distance>0 && distance<best){closest=r.index;best=distance;}
            }
            Focus(closest<0?wrap:closest);
        }

        void Update()
        {
            if(!panel.activeSelf || loading)return;
            if(!pauseMenu && Time.unscaledTime-idleSince>40){idleSince=float.PositiveInfinity;Narrator.Say("vo_menu_idle");}
            float enter=Mathf.SmoothStep(0,1,(Time.unscaledTime-opened)/.2f);
            content.alpha=enter;
            layout.anchoredPosition=new Vector2((enter-1)*19,0);

            foreach(var r in rows)if(r.gameObject.activeSelf)r.Paint(selected==r.index,false);
            var k=Keyboard.current;
            if(k==null)return;
            if(!pauseMenu && k.escapeKey.wasPressedThisFrame && InSubmenu){Back();return;}
            if(k.downArrowKey.wasPressedThisFrame || k.sKey.wasPressedThisFrame)Navigate(1);
            if(k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame)Navigate(-1);
            if(page==Options && selected<6)
            {
                int step=(k.rightArrowKey.isPressed||k.dKey.isPressed?1:0)-
                         (k.leftArrowKey.isPressed||k.aKey.isPressed?1:0);
                if(step==0)repeat=0;
                else if(Time.unscaledTime>=repeat)
                {
                    Adjust(selected,step);
                    repeat=Time.unscaledTime+(repeat==0 ? .39f : selected>=4 ? .35f : .09f);
                }
            }
            if(k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame)
                Click(selected);
        }

        static string CurrentName(string scene)
        {
            if(scene.StartsWith("Chamber") && int.TryParse(scene.Substring(7),out var n) && n>=1 && n<=Chambers.Length)
                return $"{n:00}    /    {Chambers[n-1].ToUpperInvariant()}";
            return scene=="Finale"?"ФИНАЛ":"";
        }

        void Row(int i,string text,float y,bool enabled=true,string meta="")
        {
            var r=rows[i];
            r.gameObject.SetActive(true);
            r.rect.anchoredPosition=new(0,-y);
            r.button.interactable=enabled;
            bool chamber=page==Levels && i<6;
            bool options=page==Options && i<6;
            r.rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,options?754:chamber?636:578);
            r.caption.text=text;
            r.caption.fontSize=page==Home?38:33;
            r.caption.fontSizeMax=r.caption.fontSize;
            r.caption.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
                options?336:meta!=""?273:chamber?460:500);
            r.inset=chamber?101:37;
            r.number.text=chamber?(i+1).ToString("00"):"";
            r.value.text=meta;
            r.value.alignment=options && i>=4?TextAlignmentOptions.Center:TextAlignmentOptions.Right;
            r.value.rectTransform.anchoredPosition=new(options&&i>=4?-60:-26,0);
            r.value.rectTransform.sizeDelta=new(options&&i<4?95:228,48);
            r.lockIcon.SetActive(chamber && !enabled);
            if(r.slider)r.slider.gameObject.SetActive(options);
            if(r.less)r.less.gameObject.SetActive(options);
            if(r.more)r.more.gameObject.SetActive(options);
            if(options)Refresh(i);
        }

        public void Show(int id)
        {
            Flush();
            if(page==Home && id!=Home)returnIndex=selected;
            bool returning=InSubmenu && id==Home;
            panel.SetActive(true);
            page=id;repeat=0;
            foreach(var row in rows)row.gameObject.SetActive(false);
            bool title=!pauseMenu && id==Home;
            heading.gameObject.SetActive(!title);
            logo.gameObject.SetActive(!pauseMenu);
            logo.localScale=Vector3.one*(title?1f:.35f);
            logo.anchoredPosition=new(0,title?-251:-136);
            heading.text=id==Options?"Настройки":id==Levels?"Выбор камеры":id==Restart?"Начать заново?":pauseMenu?"Пауза":"LABORATORY Δ";
            detail.text="";
            keys.text=id==Options?"← →  Изменить        Esc  Назад":id==Home && !pauseMenu?
                "↑ ↓  Выбор        Enter  Открыть":id==Home?"Esc  Продолжить":"Esc  Назад";
            int first=0;
            if(id==Options)
            {
                for(int i=0;i<3;i++)Row(i,Channels[i],360+i*72);
                Row(3,"Чувствительность",592);
                Row(4,"Режим экрана",680);
                Row(5,"Разрешение",752);
                Row(6,"Назад",851);
            }
            else if(id==Levels)
            {
                for(int i=0;i<Chambers.Length;i++)
                {
                    bool unlocked=Debug.isDebugBuild || Application.isEditor || i<PlayerPrefs.GetInt("opened",1);
                    Row(i,Chambers[i],360+i*74,unlocked,Saved=="Chamber0"+(i+1)?"ТЕКУЩАЯ":"");
                }
                Row(6,"Назад",851);
            }
            else if(id==Restart)
            {
                detail.text="Текущий прогресс будет сброшен.";
                Row(0,"Отмена",470);
                Row(1,"Начать новую игру",550);
            }
            else if(pauseMenu)
            {
                detail.text=CurrentName(SceneManager.GetActiveScene().name);
                Row(0,"Продолжить",420);
                Row(1,"Начать камеру заново",502);
                Row(2,"Пропустить камеру",584);
                Row(3,"Настройки",666);
                Row(4,"В главное меню",748);
            }
            else
            {
                bool saved=CanContinue;
                Row(0,"Новая игра",saved?507:423);
                Row(1,"Продолжить",saved?423:507,saved,saved?CurrentName(Saved):"");
                Row(2,"Выбор камеры",591);
                Row(3,"Настройки",675);
                Row(4,"Выход",759);
                first=saved?1:0;
            }
            Focus(returning && rows[returnIndex].button.interactable?returnIndex:first);
            foreach(var row in rows)if(row.gameObject.activeSelf)row.Paint(row.index==selected,true);
            opened=Application.isPlaying?Time.unscaledTime:0;
            if(Application.isPlaying)
            {
                content.alpha=.08f;
                if(id==Options)Narrator.Say("vo_menu_settings");
                else if(id==Levels)Narrator.Say("vo_menu_select");
                else if(id==Restart)Narrator.Say("vo_menu_newgame");
                else if(pauseMenu && !returning)Narrator.Say("pause");
            }
        }

        public void Back()=>Show(Home);

        void Refresh(int i)
        {
            var row=rows[i];
            if(i<4)
            {
                int n=i<3?PlayerPrefs.GetInt(Volume[i],80):Mathf.RoundToInt(Sensitivity*100);
                row.slider.SetValueWithoutNotify(n);
                row.value.text=i<3?n+" %":Sensitivity.ToString("0.00");
            }
            if(i==4)row.value.text=Full?"Полный экран":"В окне";
            if(i==5)row.value.text=$"{Widths[Resolution]} × {Widths[Resolution]*9/16}";
        }

        void AdjustSlider(int i,float value)
        {
            if(page!=Options)return;
            Focus(i);
            int n=Mathf.RoundToInt(value);
            if(i<3)
            {
                if(i==2 && n<PlayerPrefs.GetInt(Volume[i],80))Narrator.Say("vo_menu_voice_down");
                PlayerPrefs.SetInt(Volume[i],n);ApplyVolume(Volume[i]);
            }
            else
            {
                PlayerPrefs.SetFloat("mouse",n*.01f);
                if(player)player.sensitivity=Sensitivity;
            }
            dirty=true;
            Refresh(i);
        }

        void Adjust(int i,int direction)
        {
            Focus(i);
            if(i<4)
            {
                rows[i].slider.value+=direction*(i==3?1:5);
                return;
            }
            if(i==4)PlayerPrefs.SetInt("fullscreen",Full?0:1);
            else PlayerPrefs.SetInt("resolution",(Resolution+direction+Widths.Length)%Widths.Length);
            dirty=true;
            ApplyDisplay();
            Refresh(i);
        }

        public void Click(int i)
        {
            if(loading || !rows[i].gameObject.activeSelf || !rows[i].button.interactable)return;
            Focus(i);
            LabAudio.Play("ui_click");
            if(page==Options)
            {
                if(i==6)Back();else Adjust(i,1);
                return;
            }
            if(page==Levels){if(i==6)Back();else{Narrator.Say("vo_gen_select_jump");Load("Chamber0"+(i+1));}return;}
            if(page==Restart){if(i==0)Back();else NewGame();return;}
            if(i==3){Show(Options);return;}
            if(pauseMenu)
            {
                if(i==0){player.Pause(false);return;}
                if(i==2){Narrator.Say("skip");player.Pause(false);player.GetComponent<LevelLoader>().LoadNext();return;}
                if(i==1)Narrator.Say("restart");
                Load(i==1?SceneManager.GetActiveScene().name:"MainMenu");
                return;
            }
            switch(i)
            {
                case 0:
                    if(CanContinue || PlayerPrefs.GetInt("opened",1)>1)Show(Restart);
                    else NewGame();
                    break;
                case 1:Load(Saved);break;
                case 2:Show(Levels);break;
                case 4:StartCoroutine(Quit());break;
            }
        }

        IEnumerator Quit()
        {
            loading=true;
            Narrator.Say("vo_menu_quit_02");
            yield return new WaitForSecondsRealtime(2.4f);
            Application.Quit();
        }

        void NewGame()
        {
            Inscription.ClearHistory();
            PlayerPrefs.DeleteKey("lastChamber");PlayerPrefs.DeleteKey("opened");
            PlayerPrefs.Save();
            Load("Chamber01");
        }

        void Load(string scene)=>StartCoroutine(Enter(scene));
        IEnumerator Enter(string scene)
        {
            loading=true;
            Flush();
            curtain.gameObject.SetActive(true);
            for(float t=0;t<1;t+=Time.unscaledDeltaTime/.32f)
            {
                curtain.color=new Color(.006f,.015f,.023f,t);
                yield return null;
            }
            curtain.color=Color.black;
            GameState.loop=false;Time.timeScale=1;
            yield return SceneManager.LoadSceneAsync(scene);
        }
    }
}
