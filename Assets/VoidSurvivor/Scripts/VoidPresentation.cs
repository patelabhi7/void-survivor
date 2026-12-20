using UnityEngine;
namespace VoidSurvivor
{
    public sealed partial class VoidGame
    {
        float uiScale=1,uiX,uiY;
        GUIStyle titleStyle,subStyle,bodyStyle,smallStyle,buttonStyle,centerStyle,numberStyle;
        Texture2D white;
        static readonly Color PanelColor=new Color(.025f,.065f,.10f,.96f);
        static readonly Color MutedText=new Color(.61f,.73f,.81f);
        Texture2D Tex(string name)=>Resources.Load<Texture2D>("VoidArt/"+name);
        Sprite Art(string name)
        {
            Texture2D t=Tex(name);if(t==null){Debug.LogError("Missing imported art: "+name);t=Texture2D.whiteTexture;}
            return Sprite.Create(t,new Rect(0,0,t.width,t.height),new Vector2(.5f,.5f),100);
        }
        Sprite Shape(int kind)
        {
            const int n=64;
            var t=new Texture2D(n,n,TextureFormat.RGBA32,false);
            var pixels=new Color32[n*n];
            for(int y=0;y<n;y++)for(int x=0;x<n;x++)
            {
                float a=(x+0.5f-n/2f)/(n/2f),b=(y+0.5f-n/2f)/(n/2f),r=Mathf.Sqrt(a*a+b*b);
                bool visible=kind==0?Mathf.Abs(a)+Mathf.Abs(b)<.93f:kind==1?r<.93f:r<.97f&&r>.86f;
                pixels[y*n+x]=new Color32(255,255,255,visible?(byte)255:(byte)0);
            }
            t.SetPixels32(pixels);t.Apply(false,true);return Sprite.Create(t,new Rect(0,0,n,n),new Vector2(.5f,.5f),100);
        }
        void Size(SpriteRenderer r,float w,float h){Vector3 s=r.sprite.bounds.size;r.transform.localScale=new Vector3(w/s.x,h/s.y,1);}
        void CreateWorld()
        {
            var cameraObj=new GameObject("Game Camera");cameraObj.transform.SetParent(transform,false);cameraObj.tag="MainCamera";
            cam=cameraObj.AddComponent<Camera>();cam.orthographic=true;cam.orthographicSize=5.625f;cam.backgroundColor=new Color(.015f,.025f,.04f);cam.clearFlags=CameraClearFlags.SolidColor;cameraObj.AddComponent<AudioListener>();
            heroes=new[]{Art("ranger"),Art("shadow")};maps=new[]{Art("arena-lab"),Art("arena-waste")};
            enemySprites=new[]{Art("enemy-drone"),Art("enemy-runner"),Art("enemy-guard"),Art("enemy-boss")};
            logo=Tex("logo");gemSprite=Shape(0);dotSprite=Shape(1);ringSprite=Shape(2);
            ground=MakeRenderer("Arena terrain",maps[map],-10,transform);
            player=MakeRenderer("Player operative",heroes[character],6,transform);
            white=Texture2D.whiteTexture;UpdateViewport();
        }
        void UpdateViewport()
        {
            float w=Mathf.Max(1,Screen.width),h=Mathf.Max(1,Screen.height);
            uiScale=Mathf.Min(w/1280f,h/720f);uiX=(w-1280*uiScale)/2;uiY=(h-720*uiScale)/2;
            cam.rect=new Rect(uiX/w,uiY/h,1280*uiScale/w,720*uiScale/h);
        }
        void UpdateCamera(float dt)
        {
            Vector2 target=new Vector2(Mathf.Clamp(pos.x,-2,2),Mathf.Clamp(pos.y,-1.125f,1.125f));
            cameraPos=Vector2.Lerp(cameraPos,target,1-Mathf.Exp(-dt*6));
            Vector2 j=quality>0&&mode==Mode.Play?new Vector2(Mathf.Sin(time*97),Mathf.Cos(time*83))*shake*.13f:Vector2.zero;
            cam.transform.position=new Vector3(cameraPos.x+j.x,cameraPos.y+j.y,-10);
        }
        AudioClip Tone(string name,float frequency,float end,float seconds,float gain)
        {
            const int rate=22050;int count=Mathf.CeilToInt(seconds*rate);float[] data=new float[count];float phase=0;
            for(int i=0;i<count;i++){float t=i/(float)count;phase+=Mathf.Lerp(frequency,end,t)*2*Mathf.PI/rate;data[i]=Mathf.Sin(phase)*Mathf.Min(1,t*45)*Mathf.Pow(1-t,2)*gain;}
            var clip=AudioClip.Create(name,count,1,rate,false);clip.SetData(data,0);return clip;
        }
        void CreateAudio()
        {
            sfx=gameObject.AddComponent<AudioSource>();music=gameObject.AddComponent<AudioSource>();sfx.playOnAwake=false;music.playOnAwake=false;
            shotSound=Tone("Plasma",680,125,.12f,.6f);hitSound=Tone("Impact",160,45,.19f,.75f);gemSound=Tone("XP",650,1250,.08f,.55f);levelSound=Tone("Upgrade",420,1000,.5f,.7f);bossSound=Tone("Boss alert",95,40,.7f,.8f);
            const int rate=22050,count=rate*8;var data=new float[count];float[] bass={55,55,65.406f,49,55,55,73.416f,49};
            for(int i=0;i<count;i++){float t=i/(float)rate;float f=bass[Mathf.Min(7,(int)t)];float beat=t%0.5f;float pad=Mathf.Sin(2*Mathf.PI*f*t)*.23f+Mathf.Sin(2*Mathf.PI*f*2*t)*.05f;float kick=Mathf.Sin(2*Mathf.PI*(54*beat+7*(1-Mathf.Exp(-beat*18))))*Mathf.Exp(-beat*15)*.16f;float envelope=Mathf.Min(1,Mathf.Min(t*12,(8-t)*12));data[i]=(pad*(.55f+.45f*Mathf.Sin(2*Mathf.PI*2*t))+kick)*envelope;}
            musicClip=AudioClip.Create("Original procedural ambient loop",count,1,rate,false);musicClip.SetData(data,0);
            music.clip=musicClip;music.loop=true;ApplyAudio();
        }
        void ApplyAudio(){sfx.volume=muted?0:volume;music.volume=muted?0:musicVolume;}
        void Play(AudioClip clip,float gain){if(!muted)sfx.PlayOneShot(clip,gain);}
        GUIStyle Style(int size,Color c,TextAnchor anchor=TextAnchor.MiddleLeft,FontStyle weight=FontStyle.Normal)
        {
            var s=new GUIStyle(GUI.skin.label){fontSize=size,alignment=anchor,fontStyle=weight,wordWrap=false};s.normal.textColor=c;return s;
        }
        void Styles()
        {
            if(titleStyle!=null)return;
            titleStyle=Style(42,Color.white,TextAnchor.MiddleLeft,FontStyle.Bold);subStyle=Style(19,cyan,TextAnchor.MiddleLeft,FontStyle.Bold);
            bodyStyle=Style(22,Color.white);smallStyle=Style(16,MutedText);centerStyle=Style(24,Color.white,TextAnchor.MiddleCenter,FontStyle.Bold);numberStyle=Style(20,Color.white,TextAnchor.MiddleCenter,FontStyle.Bold);
            buttonStyle=new GUIStyle(GUI.skin.button){fontSize=20,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};buttonStyle.normal.background=white;buttonStyle.hover.background=white;buttonStyle.active.background=white;buttonStyle.focused.background=white;buttonStyle.normal.textColor=Color.white;buttonStyle.hover.textColor=Color.white;buttonStyle.active.textColor=Color.white;buttonStyle.focused.textColor=Color.white;
        }
        void Fill(float x,float y,float w,float h,Color color){Color old=GUI.color;GUI.color=color;GUI.DrawTexture(new Rect(x,y,w,h),white);GUI.color=old;}
        void Panel(float x,float y,float w,float h){Fill(x,y,w,h,PanelColor);Fill(x,y,w,2,cyan);Fill(x,y+h-2,w,2,new Color(.1f,.3f,.35f));}
        void Label(float x,float y,float w,float h,string value,GUIStyle style){GUI.Label(new Rect(x,y,w,h),value,style);}
        bool Button(float x,float y,float w,float h,string value,bool primary=false,bool enabled=true)
        {
            Color old=GUI.backgroundColor;bool prior=GUI.enabled;GUI.enabled=enabled&&prior;
            Rect rect=new Rect(x,y,w,h);
            bool hover=rect.Contains(Event.current.mousePosition);
            GUI.backgroundColor=primary?(hover?new Color(.04f,.65f,.62f):new Color(.035f,.42f,.43f)):(hover?new Color(.13f,.3f,.36f):new Color(.075f,.15f,.21f));
            bool click=GUI.Button(rect,value,buttonStyle);GUI.backgroundColor=old;GUI.enabled=prior;
            if(primary)Fill(x,y,4,h,cyan);
            return click;
        }
        void Bar(float x,float y,float w,float h,float ratio,Color c){Fill(x,y,w,h,new Color(.035f,.07f,.10f,.94f));Fill(x,y,w*Mathf.Clamp01(ratio),h,c);}
        void OnGUI()
        {
            if(cam==null)return;Styles();var old=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(new Vector3(uiX,uiY,0),Quaternion.identity,new Vector3(uiScale,uiScale,1));
            if(mode==Mode.Menu||mode==Mode.Shop||mode==Mode.Records||mode==Mode.Settings&&settingsReturn==Mode.Menu)MenuBackdrop();
            if(mode==Mode.Play||mode==Mode.Pause||mode==Mode.Upgrade||mode==Mode.Results||mode==Mode.Settings&&settingsReturn==Mode.Pause)HUD();
            switch(mode){case Mode.Menu:MenuUI();break;case Mode.Play:CombatUI();break;case Mode.Pause:PauseUI();break;case Mode.Upgrade:UpgradeUI();break;case Mode.Results:ResultsUI();break;case Mode.Shop:ShopUI();break;case Mode.Records:RecordsUI();break;case Mode.Settings:SettingsUI();break;}
            GUI.matrix=old;
        }
        void MenuBackdrop()
        {
            Fill(0,0,1280,720,new Color(.015f,.035f,.065f,.74f));Fill(0,0,1280,65,new Color(.015f,.04f,.07f,.92f));Fill(0,64,1280,2,cyan);
            Label(42,12,350,40,"ABHIZ GAMEZ  /  VOID DIVISION",subStyle);Label(1000,12,250,40,"OFFLINE OPERATIVE",smallStyle);
        }
        void MenuUI()
        {
            if(logo!=null)GUI.DrawTexture(new Rect(42,95,590,183),logo,ScaleMode.ScaleToFit);
            Label(52,273,600,40,"SURVIVE THE VOID. EXTRACT ALIVE.",subStyle);
            Label(52,314,590,38,"20-minute survival operation",bodyStyle);
            Label(52,350,590,32,"Move with WASD / arrows or touch joystick.",smallStyle);
            if(Button(52,407,520,66,"DEPLOY INTO THE VOID",true)){Save();StartRun();return;}
            if(Button(52,489,250,52,"ARMORY"))mode=Mode.Shop;
            if(Button(322,489,250,52,"FIELD RECORD"))mode=Mode.Records;
            if(Button(52,555,250,50,"SETTINGS")){settingsReturn=Mode.Menu;mode=Mode.Settings;}
            if(Button(322,555,250,50,muted?"SOUND OFF":"SOUND ON")){muted=!muted;ApplyAudio();Save();}
            Label(52,639,550,37,"GOLD  "+gold+"      /      BEST SCORE  "+best,subStyle);
            Panel(650,94,580,562);
            Label(677,111,510,36,"SELECT OPERATIVE",subStyle);
            Fill(680,161,520,183,new Color(.04f,.10f,.16f));
            GUI.DrawTexture(new Rect(693,167,176,171),heroes[character].texture,ScaleMode.ScaleToFit);
            Label(875,178,310,38,character==0?"VOID RANGER":"SHADOW ASSASSIN",bodyStyle);
            Label(875,225,310,30,character==0?"Plasma blaster / balanced":"Energy blade / high speed",smallStyle);
            Label(875,258,310,28,character==0?"100 BASE HP":"80 BASE HP",subStyle);
            if(Button(680,354,250,45,"RANGER",character==0)){character=0;Save();}
            if(Button(950,354,250,45,"SHADOW",character==1)){character=1;Save();}
            Label(677,419,510,32,"SELECT BATTLEFIELD",subStyle);
            for(int i=0;i<2;i++)
            {
                int x=680+i*270;
                GUI.DrawTexture(new Rect(x,459,250,114),maps[i].texture,ScaleMode.ScaleAndCrop);
                if(Button(x,578,250,48,i==0?"ABANDONED LAB":"VOID WASTELAND",map==i)){map=i;ground.sprite=maps[map];Size(ground,HalfX*2,HalfY*2);Save();}
            }
        }
        void HUD()
        {
            Fill(0,0,1280,84,new Color(.015f,.035f,.06f,.91f));
            Label(24,6,380,38,hudText,subStyle);Bar(26,48,285,13,hp/maxHP,pink);Label(320,35,165,35,Mathf.CeilToInt(hp)+" / "+Mathf.CeilToInt(maxHP)+" HP",smallStyle);
            Label(490,5,300,45,clockText,centerStyle);Bar(490,53,300,11,xp/(float)nextXP,cyan);
            Label(810,8,210,32,"BOSSES  "+bosses+"/4",subStyle);
            if(showFps)Label(1000,42,100,30,fpsText,smallStyle);
            if(mode==Mode.Play&&Button(1120,17,138,49,"PAUSE"))Pause();
            foreach(var e in enemies)if(e.on&&e.type==3)
            {Label(440,91,400,34,BossNames[Mathf.Clamp(e.number-1,0,3)],centerStyle);Bar(440,125,400,11,e.hp/e.max,pink);break;}
        }
        void CombatUI()
        {
            if(banner>0){Fill(342,271,596,84,new Color(.16f,.035f,.08f,.9f));Label(342,271,596,84,"WARNING  /  BOSS INBOUND",centerStyle);}
            Fill(18,653,440,48,new Color(.02f,.06f,.1f,.84f));
            for(int i=0;i<4;i++)if(levels[i]>0)Label(24+i*108,655,106,43,(Evolved(i)?"EVO":"W"+(i+1))+"  "+levels[i],smallStyle);
            if(touchId!=-1)
            {
                float x=(touchOrigin.x-uiX)/uiScale,y=(Screen.height-touchOrigin.y-uiY)/uiScale;
                Color old=GUI.color;GUI.color=new Color(.26f,.95f,.87f,.55f);
                GUI.DrawTexture(new Rect(x-53,y-53,106,106),ringSprite.texture);
                GUI.DrawTexture(new Rect(x+touchStick.x*34-19,y-touchStick.y*34-19,38,38),dotSprite.texture);GUI.color=old;
            }
            if(quality>0&&Event.current.type==EventType.Repaint)
            {
                foreach(var f in effects)if(f.on&&f.number>0)
                {
                    Vector3 screen=cam.WorldToScreenPoint(f.p);float x=(screen.x-uiX)/uiScale,y=(Screen.height-screen.y-uiY)/uiScale;
                    Label(x-35,y-22-(1-f.life/f.total)*35,70,25,f.number.ToString(),numberStyle);
                }
            }
        }
        void Overlay(){Fill(0,0,1280,720,new Color(.015f,.025f,.045f,.78f));}
        void PauseUI()
        {
            Overlay();Panel(410,192,460,344);Label(445,211,390,65,"OPERATION PAUSED",bodyStyle);
            if(Button(445,291,390,60,"RESUME",true))Resume();
            if(Button(445,370,390,53,"SETTINGS")){settingsReturn=Mode.Pause;mode=Mode.Settings;}
            if(Button(445,442,390,53,"END RUN"))Finish();
        }
        void UpgradeUI()
        {
            Overlay();Label(0,119,1280,62,"LEVEL "+level+"  /  CHOOSE AN UPGRADE",centerStyle);
            for(int i=0;i<optionCount;i++)
            {
                int card=options[i];float x=(1280-optionCount*345)/2f+i*345;Panel(x,221,325,318);
                Label(x+20,244,285,39,card<4?"WEAPON":"PASSIVE",subStyle);
                Label(x+20,292,285,43,CardNames[card],bodyStyle);
                Label(x+20,341,285,38,"LEVEL "+(levels[card]+1)+" / 5",smallStyle);
                Label(x+20,385,285,34,CardDescriptions[card],smallStyle);
                if(card<4)Label(x+20,423,285,33,"Evolves: "+Evolutions[card],smallStyle);
                if(Button(x+20,473,285,48,"SELECT",true)){Choose(card);return;}
            }
        }
        void ResultsUI()
        {
            Overlay();Panel(335,156,610,431);
            Label(365,174,550,59,hp<=0?"SIGNAL LOST":time>=RunLimit?"EXTRACTION SUCCESS":"RUN COMPLETE",titleStyle);
            Label(365,250,550,45,"SCORE      "+score,subStyle);
            Label(365,301,550,38,"ELIMINATIONS   "+kills+"      /      TIME   "+clockText,bodyStyle);
            Label(365,346,550,38,"BOSSES   "+bosses+"/4      /      GOLD EARNED   +"+reward,bodyStyle);
            Label(365,396,550,35,"Progress saved on this device.",smallStyle);
            if(Button(365,470,550,65,"RETURN TO BASE",true))ShowMenu();
        }
        void ShopUI()
        {
            Panel(320,109,640,561);Label(353,130,570,63,"PERMANENT ARMORY",titleStyle);Label(353,195,570,38,"AVAILABLE GOLD  "+gold,subStyle);
            string[] names={"Damage amplifier","Health reserve","Movement boost"};
            for(int i=0;i<3;i++)
            {
                int y=250+i*105,cost=25*(meta[i]+1);
                Label(353,y,310,32,names[i],bodyStyle);Label(353,y+36,310,30,"LEVEL "+meta[i]+"/5",smallStyle);
                if(Button(681,y+8,238,52,meta[i]>=5?"MAX LEVEL":"BUY / "+cost+" GOLD",false,meta[i]<5&&gold>=cost))Buy(i);
                Fill(353,y+87,566,1,new Color(.15f,.25f,.3f));
            }
            if(Button(353,584,566,54,"BACK TO BASE",true))ShowMenu();
        }
        void RecordsUI()
        {
            Panel(300,111,680,547);Label(330,132,620,62,"OPERATIVE FIELD RECORD",titleStyle);
            Label(330,207,620,38,"LOCAL PROFILE  /  NOT A GLOBAL LEADERBOARD",subStyle);
            string[] labels={"Deployments","Eliminations","Bosses defeated","Best score","Longest survival","Successful extractions"};
            string[] values={runs.ToString(),totalKills.ToString(),totalBosses.ToString(),best.ToString(),(longest/60).ToString("00")+":"+(longest%60).ToString("00"),wins.ToString()};
            for(int i=0;i<6;i++){int x=330+(i%2)*320,y=267+(i/2)*92;Fill(x,y,300,77,new Color(.055f,.115f,.16f));Label(x+15,y+3,270,26,labels[i],smallStyle);Label(x+15,y+30,270,39,values[i],bodyStyle);}
            if(Button(330,569,620,52,"BACK TO BASE",true))ShowMenu();
        }
        void SettingsUI()
        {
            Overlay();Panel(370,130,540,470);Label(405,151,470,65,"SYSTEM SETTINGS",titleStyle);
            Label(405,237,470,30,"SFX VOLUME  "+Mathf.RoundToInt(volume*100)+"%",bodyStyle);volume=GUI.HorizontalSlider(new Rect(405,278,465,25),volume,0,1);
            Label(405,320,470,30,"MUSIC VOLUME  "+Mathf.RoundToInt(musicVolume*100)+"%",bodyStyle);musicVolume=GUI.HorizontalSlider(new Rect(405,360,465,25),musicVolume,0,1);
            if(Button(405,406,220,46,muted?"SOUND OFF":"SOUND ON"))muted=!muted;
            if(Button(645,406,225,46,quality==1?"FX HIGH":"FX LOW"))quality=1-quality;
            if(Button(405,462,220,46,showFps?"FPS ON":"FPS OFF"))showFps=!showFps;
            ApplyAudio();
            if(Button(405,527,465,52,"SAVE & BACK",true)){Save();mode=settingsReturn;}
        }
    }
}
