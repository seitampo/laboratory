using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Lab.Editor
{
    public sealed partial class Chamber01Builder
    {
        static readonly Color Muted=new(.55f,.66f,.69f);
        static void Pin(RectTransform r,Vector2 anchor,Vector2 pivot,float x,float y)
        {
            r.anchorMin=r.anchorMax=anchor;r.pivot=pivot;r.anchoredPosition=new(x,y);
        }

        RectTransform Stretch(Transform parent,string name)
        {
            var r=Rect(name,parent,Vector2.zero,.5f);
            r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.anchoredPosition=Vector2.zero;
            return r;
        }

        Image Block(Transform parent,string name,float x,float y,float w,float h,Color c)
        {
            var r=Rect(name,parent,new(w,h),.5f);
            Pin(r,new(0,.5f),new(0,.5f),x,y);
            var img=r.gameObject.AddComponent<Image>();
            img.color=c;img.raycastTarget=false;
            return img;
        }

        TMP_Text MenuText(Transform parent,string name,string message,TMP_FontAsset font,int px,
            float x,float y,float width,float height,Color color)
        {
            var t=UI(parent,name,new(width,height),.5f,font,px,message);
            Pin(t.rectTransform,new(0,.5f),new(0,.5f),x,y);
            t.alignment=TextAlignmentOptions.MidlineLeft;
            t.textWrappingMode=TextWrappingModes.NoWrap;
            t.color=color;
            return t;
        }

        Button Command(RectTransform rect)
        {
            var img=rect.gameObject.AddComponent<Image>();
            img.color=Color.clear;
            var b=rect.gameObject.AddComponent<Button>();
            b.targetGraphic=img;
            b.transition=Selectable.Transition.None;
            b.navigation=new Navigation{mode=Navigation.Mode.None};
            return b;
        }

        Button Arrow(Transform frame,int side)
        {
            var r=Rect(side==1?"Next":"Previous",frame,new(54,62),.5f);
            Pin(r,new(1,.5f),new(.5f,.5f),side==1?-29:-319,0);
            var b=Command(r);
            foreach(int k in new[]{-1,1})
            {
                var line=Block(r,"Stroke",27,k*5,15,2.8f,LabMenu.Ice);
                line.rectTransform.pivot=new Vector2(.5f,.5f);
                line.rectTransform.localRotation=Quaternion.Euler(0,0,side*k*-45);
            }
            return b;
        }

        Slider Adjuster(Transform parent,bool sensitivity)
        {
            var r=Rect("Slider",parent,new(258,54),.5f);
            Pin(r,new(1,.5f),new(1,.5f),-137,0);
            r.gameObject.AddComponent<Image>().color=Color.clear;
            var slider=r.gameObject.AddComponent<Slider>();
            slider.navigation=new Navigation{mode=Navigation.Mode.None};
            slider.transition=Selectable.Transition.None;
            slider.wholeNumbers=true;
            slider.maxValue=sensitivity?30:100;
            slider.minValue=sensitivity?4:0;
            Block(r,"Rail",0,0,258,4,new(.26f,.35f,.4f));
            var rail=Rect("Fill area",r,new(258,4),.5f);
            var grip=Rect("Handle area",r,new(258,21),.5f);
            slider.fillRect=Block(rail,"Level",0,0,0,0,LabMenu.Ice).rectTransform;
            var thumb=Block(grip,"Thumb",0,0,8,0,Color.white);
            thumb.rectTransform.pivot=new(.5f,.5f);
            slider.handleRect=thumb.rectTransform;
            slider.targetGraphic=thumb;
            return slider;
        }

        MenuLine Item(LabMenu owner,int index,Transform parent,Texture2D hover)
        {
            var rect=Rect("Command "+index,parent,new(578,68),.5f);
            Pin(rect,Vector2.up,new(0,.5f),0,0);
            var line=rect.gameObject.AddComponent<MenuLine>();
            line.button=Command(rect);
            line.owner=owner;line.index=index;line.rect=rect;
            var focus=Stretch(rect,"Selected");
            line.highlight=focus.gameObject.AddComponent<CanvasGroup>();
            line.highlight.blocksRaycasts=false;
            var wash=focus.gameObject.AddComponent<RawImage>();
            wash.texture=hover;wash.raycastTarget=false;
            Block(focus,"Selection",0,0,4,66,LabMenu.Ice);
            Block(focus,"Bloom",4,0,4,66,new(.3f,.9f,1,.13f));
            line.caption=MenuText(rect,"Label","",semi,38,37,0,490,62,Color.white);
            line.number=MenuText(rect,"Number","",mono,21,37,-1,53,50,Muted);
            line.value=MenuText(rect,"Value","",mono,index<4?20:22,0,0,214,44,Muted);
            Pin(line.value.rectTransform,new(1,.5f),new(1,.5f),-25,0);
            var locked=Rect("Locked",rect,new(28,32),.5f);
            Pin(locked,new(1,.5f),new(.5f,.5f),-36,0);
            line.lockIcon=locked.gameObject;
            var steel=new Color(.42f,.5f,.54f);
            Block(locked,"Bolt",5,-4,18,14,steel);
            Block(locked,"Top",9,10,10,2,steel);
            Block(locked,"Left",8,6,2,9,steel);
            Block(locked,"Right",18,6,2,9,steel);
            if(index<4)line.slider=Adjuster(rect,index==3);
            else if(index<6){line.less=Arrow(rect,-1);line.more=Arrow(rect,1);}
            return line;
        }

        LabMenu Interface(bool pause)
        {
            var root=Rect(pause?"PauseMenu":"Navigation",null,Vector2.zero,.5f);
            var canvas=root.gameObject.AddComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=92;
            var scale=root.gameObject.AddComponent<CanvasScaler>();
            scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution=new(1920,1080);scale.matchWidthOrHeight=.54f;
            root.gameObject.AddComponent<GraphicRaycaster>();
            var m=root.gameObject.AddComponent<LabMenu>();
            m.pauseMenu=pause;
            m.mixer=AssetDatabase.LoadAssetAtPath<UnityEngine.Audio.AudioMixer>(Root+"Audio/Main.mixer");
            var overlay=Stretch(root,"Interface");
            m.panel=overlay.gameObject;
            if(pause)Stretch(overlay,"Dimmer").gameObject.AddComponent<Image>().color=new(.005f,.017f,.027f,.68f);
            var shade=Stretch(overlay,"Negative space").gameObject.AddComponent<RawImage>();
            if(pause)shade.rectTransform.anchorMax=new Vector2(1.75f,1);
            shade.texture=MenuTexture("Shadow",512,128,(x,y)=>{
                float u=x/511f,v=y/127f;
                float d=Mathf.Clamp01((u-.145f)/.53f);
                float a=Mathf.Lerp(.985f,0,Mathf.SmoothStep(0,1,d));
                return new Color(.014f,.036f+.022f*v,.052f+.027f*v,a);
            });
            var plane=Rect("Composition",overlay,new(825,1080),.5f);
            Pin(plane,new(.081f,.5f),new(0,.5f),0,0);
            m.layout=plane;m.content=plane.gameObject.AddComponent<CanvasGroup>();
            var logo=Rect("Laboratory Δ",plane,new(752,67.505f),1);
            Pin(logo,Vector2.up,new(0,.5f),0,-251);
            var print=logo.gameObject.AddComponent<RawImage>();
            print.texture=LaboratoryMark();print.raycastTarget=false;
            m.logo=logo;
            m.heading=MenuText(plane,"Heading","",bold,77,0,306,810,110,Color.white);
            m.detail=MenuText(plane,"Session","",mono,23,3,204,760,50,LabMenu.Ice);
            var hover=MenuTexture("Focus",256,1,(x,y)=>new Color(.1f,.72f,.86f,.23f*Mathf.Pow(1-x/255f,1.45f)));
            m.rows=new MenuLine[7];
            for(int i=0;i<m.rows.Length;i++)m.rows[i]=Item(m,i,plane,hover);
            m.keys=MenuText(plane,"Navigation help","",mono,21,0,-420,825,52,Muted);
            if(!pause)
            {
                var stamp=MenuText(overlay,"Credit","NIS GAME JAM   /   2026",mono,18,0,0,333,42,new(.64f,.75f,.78f,.94f));
                Pin(stamp.rectTransform,new(.94f,.111f),new(1,.5f),0,0);
                stamp.alignment=TextAlignmentOptions.Right;
                stamp.characterSpacing=6;
            }
            m.curtain=Stretch(overlay,"Transition").gameObject.AddComponent<Image>();
            m.curtain.color=Color.clear;m.curtain.raycastTarget=false;
            m.Show(0);
            if(pause)m.panel.SetActive(false);
            return m;
        }

        void MenuRoom()
        {
            if(SceneManager.GetActiveScene().isDirty)throw new System.Exception("Save the active scene before rebuilding.");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            Folder("Resources");Folder("Art/Menu");
            mono=Typeface("JetBrainsMono-Regular");semi=Typeface("Exo2-SemiBold");bold=Typeface("Exo2-Bold");
            var pause=Interface(true);
            PrefabUtility.SaveAsPrefabAsset(pause.gameObject,Root+"Resources/PauseMenu.prefab");
            Object.DestroyImmediate(pause.gameObject);
            var main=Interface(false);
            MenuStage(main);
            sceneName="MainMenu";
            End();
        }
    }
}
