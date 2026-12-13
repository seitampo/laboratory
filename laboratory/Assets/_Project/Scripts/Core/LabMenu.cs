using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class LabMenu : MonoBehaviour
    {
        public UnityEngine.UI.Button[] rows;
        public TMPro.TMP_Text[] labels;
        public TMPro.TMP_Text heading;
        public UnityEngine.Audio.AudioMixer mixer;
        public Transform fly,iris,rotor;
        public PlayerController player;
        public GameObject panel;
        readonly string[] volume={"Music","SFX","Voice"};
        readonly int[] widths={1280,1600,1920,2560,3840};
        int page;
        public static float Sensitivity=>PlayerPrefs.GetFloat("mouse",.12f);
        void Awake(){
            for(int i=0;i<rows.Length;i++){int slot=i;rows[i].onClick.AddListener(()=>Click(slot));}
        }
        void Start(){
            if(!UnityEngine.EventSystems.EventSystem.current)
                new GameObject("EventSystem",typeof(UnityEngine.EventSystems.EventSystem),typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));
            if(!player){
                Cursor.lockState=CursorLockMode.None;Cursor.visible=true;Time.timeScale=1;
                ApplyDisplay();Show(0);
            }
            foreach(var key in volume)ApplyVolume(key);
        }
        void ApplyVolume(string key)=>mixer.SetFloat(key,20*Mathf.Log10(Mathf.Max(.0001f,PlayerPrefs.GetInt(key,80)*.01f)));
        int Resolution=>Mathf.Clamp(PlayerPrefs.GetInt("resolution",2),0,widths.Length-1);
        bool Full=>PlayerPrefs.GetInt("fullscreen",1)==1;
        void ApplyDisplay(){
            int w=widths[Resolution];
            if(!Application.isEditor)Screen.SetResolution(w,w*9/16,Full?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
        }
        void Update(){
            if(fly){
                float t=Time.unscaledTime;
                fly.position=new Vector3(.105f*Mathf.Sin(t*.24f),2.1f+.045f*Mathf.Sin(t*.39f),-5);
                var mouse=Mouse.current?.position.ReadValue()??new Vector2(Screen.width,Screen.height)*.5f;
                float x=Mathf.Clamp(mouse.x/Screen.width-.5f,-.5f,.5f);
                float y=Mathf.Clamp(mouse.y/Screen.height-.5f,-.5f,.5f);
                if(iris)iris.localRotation=Quaternion.Slerp(iris.localRotation,
                    Quaternion.Euler(-7+10*y+1.5f*Mathf.Sin(t*.73f),23-13*x,-9),Time.unscaledDeltaTime*3);
                if(rotor)rotor.localRotation=Quaternion.Euler(0,0,t*5);
                if(Keyboard.current?.escapeKey.wasPressedThisFrame==true)Show(0);}
        }
        void Row(int i,string title,bool enable=true){
            rows[i].gameObject.SetActive(true);rows[i].interactable=enable;labels[i].text=title;
            labels[i].color=enable?Color.white:new Color(.43f,.52f,.6f);}
        public void Show(int id){
            panel.SetActive(true);page=id;
            foreach(var row in rows)row.gameObject.SetActive(false);
            heading.text=id==1?"НАСТРОЙКИ":id==2?"КАМЕРЫ":player?"ПАУЗА":"LABORATORY <color=#38DCFF>Δ</color>";
            if(id==1){
                for(int i=0;i<3;i++)Row(i,volume[i]+"     "+PlayerPrefs.GetInt(volume[i],80)+" %");
                Row(3,$"Чувствительность     {Sensitivity:0.00}");Row(4,Full?"Полный экран":"В окне");
                Row(5,widths[Resolution]+" × "+widths[Resolution]*9/16);Row(6,"Назад");
            }else if(id==2){
                for(int i=1;i<=6;i++)Row(i-1,new[]{"Масса и высота","Притяжение","Трение и упругость","Импульс","Свет","Эхо"}[i-1],Debug.isDebugBuild||Application.isEditor||i<=PlayerPrefs.GetInt("opened",1));
                Row(6,"Назад");
            }else if(player){
                Row(0,"Продолжить");Row(1,"Начать камеру заново");Row(2,"Пропустить камеру");Row(3,"Настройки");Row(4,"В меню");
            }else{
                Row(0,"Новая игра");Row(1,"Продолжить",Application.CanStreamedLevelBeLoaded(PlayerPrefs.GetString("lastChamber","_")));Row(2,"Выбор камеры");Row(3,"Настройки");Row(4,"Выход");}
        }
        public void Click(int i){
            if(!rows[i].interactable)return;
            if(page==1){
                if(i==6){Show(0);return;}
                if(i<3)PlayerPrefs.SetInt(volume[i],(PlayerPrefs.GetInt(volume[i],80)+10)%110);
                if(i==3){float n=Sensitivity+.02f;PlayerPrefs.SetFloat("mouse",n>.31f?.04f:n);if(player)player.sensitivity=Sensitivity;}
                if(i==4)PlayerPrefs.SetInt("fullscreen",Full?0:1);
                if(i==5)PlayerPrefs.SetInt("resolution",(Resolution+1)%widths.Length);
                if(i>=4)ApplyDisplay();if(i<3)ApplyVolume(volume[i]);PlayerPrefs.Save();Show(1);return;
            }
            if(page==2){if(i==6)Show(0);else Load("Chamber0"+(i+1));return;}
            if(i==3){Show(1);return;}
            if(player){
                player.Pause(false);
                if(i==1)Load(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
                if(i==2)player.GetComponent<LevelLoader>().LoadNext();
                if(i==4)Load("MainMenu");return;}
            switch(i){
                case 0:
                    PlayerPrefs.DeleteKey("lastChamber");PlayerPrefs.DeleteKey("opened");PlayerPrefs.DeleteKey("cassettes");
                    for(int j=1;j<=6;j++)PlayerPrefs.DeleteKey("tape"+j);
                    PlayerPrefs.Save();Load("Chamber01");break;
                case 1:Load(PlayerPrefs.GetString("lastChamber"));break;
                case 2:Show(2);break;
                case 4:Application.Quit();break;
            }
        }
        void Load(string scene){GameState.loop=false;Time.timeScale=1;UnityEngine.SceneManagement.SceneManager.LoadScene(scene);}
    }
}
