using System;
using UnityEngine;

namespace VoidSurvivor
{
    // Main controller. Simulation is stepped independently of rendering.
    public sealed partial class VoidGame : MonoBehaviour
    {
        enum Mode { Menu, Play, Pause, Upgrade, Results, Shop, Records, Settings }
        Mode mode = Mode.Menu, settingsReturn = Mode.Menu;
        const float Step = 1f / 60f, HalfX = 12f, HalfY = 6.75f;
        const int RunLimit = 1200;
        static readonly string[] CardNames = { "Plasma Blaster", "Energy Blade", "Pulse Orb", "Lightning Core", "Power Core", "Rapid Fire", "Swift Boots", "Vital Crystal", "Magnetic Field", "Armor Shield" };
        static readonly string[] CardDescriptions = { "Auto-fire at nearest enemy", "Close-range energy sweep", "Wide area pulse damage", "Strike multiple enemies", "+10% weapon damage", "Shorter attack cooldown", "+8% movement speed", "+20 health and healing", "Wider XP collection radius", "Reduce incoming damage" };
        static readonly string[] Evolutions = { "Nova Cannon", "Phantom Edge", "Singularity", "Storm Breaker" };
        static readonly int[] Partners = { 4, 6, 8, 5 };
        static readonly string[] BossNames = { "VOID OVERLORD", "RIFT HUNTER", "TITAN PRIME", "OMEGA OVERLORD" };
        static readonly float[] EnemyHP = { 22, 14, 65, 700 }, EnemySpeed = { 1.05f, 2.05f, .65f, .85f }, EnemySize = { .72f, .65f, 1.02f, 1.9f }, EnemyDamage = { 8, 6, 15, 30 };
        readonly int[] levels = new int[10], meta = new int[3], options = new int[3], candidates = new int[10];
        readonly float[] cooldown = new float[4], lifetimeDamage = new float[4];
        int character, map, kills, bosses, bossNumber, level, xp, nextXP, gold, best, runs, totalKills, totalBosses, longest, wins, reward, score, optionCount, quality;
        float time, spawnClock, nextBoss, hp, maxHP, invincible, shake, accumulator, banner, fps, hudClock;
        bool muted, showFps, ended;
        float volume = .65f, musicVolume = .3f;
        Vector2 pos, move, cameraPos, touchOrigin, touchStick;
        int touchId = -1;
        Camera cam;
        SpriteRenderer player, ground;
        Texture2D logo;
        Sprite[] heroes, enemySprites, maps;
        Sprite gemSprite, dotSprite, ringSprite, shadowSprite;
        AudioSource sfx, music;
        AudioClip shotSound, hitSound, gemSound, levelSound, bossSound, musicClip;
        string clockText = "00:00", hudText = "", fpsText = "";
        Color cyan = new Color(.25f, .94f, .88f), pink = new Color(1f, .29f, .46f);
        System.Random random = new System.Random();
        float Rand(float a, float b) => a + (float)random.NextDouble() * (b-a);
        Vector2 At(Vector2 v) => new Vector2(Mathf.Clamp(v.x,-HalfX+.3f,HalfX-.3f), Mathf.Clamp(v.y,-HalfY+.3f,HalfY-.3f));
        void Awake()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            LoadSave();
            CreateWorld();
            CreateAudio();
            CreatePools();
            ShowMenu();
        }
        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime,.1f);
            if (dt > 0) fps = Mathf.Lerp(fps,1f/dt,.08f);
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (mode == Mode.Play) Pause();
                else if (mode == Mode.Pause) Resume();
                else if (mode == Mode.Settings) mode = settingsReturn;
                else if (mode == Mode.Shop || mode == Mode.Records) ShowMenu();
            }
            if (mode == Mode.Play)
            {
                ReadMovement();
                accumulator += dt;
                int steps = 0;
                while (accumulator >= Step && mode == Mode.Play && steps++ < 6) { accumulator -= Step; Tick(Step); }
            }
            else accumulator = 0;
            if (mode == Mode.Play || mode == Mode.Pause || mode == Mode.Upgrade || mode == Mode.Results)
                UpdateCamera(dt);
            UpdateViewport();
            hudClock -= dt;
            if (hudClock <= 0) { hudClock = .15f; CacheHUD(); }
        }
        void OnApplicationFocus(bool focus) { if (!focus && mode == Mode.Play) Pause(); }
        void OnApplicationPause(bool paused) { if (paused && mode == Mode.Play) Pause(); if (paused) Save(); }
        void OnApplicationQuit() { Save(); }
        void ReadMovement()
        {
            float x = (Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
            float y = (Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow)?1:0)-(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow)?1:0);
            bool found = false;
            for (int i=0;i<Input.touchCount;i++)
            {
                Touch t=Input.GetTouch(i);
                if (touchId==-1 && t.phase==TouchPhase.Began && t.position.y<Screen.height*.65f && t.position.x<Screen.width*.65f) {touchId=t.fingerId;touchOrigin=t.position;}
                if(t.fingerId!=touchId) continue;
                if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled){ ResetTouch(); continue; }
                found=true;
                touchStick=Vector2.ClampMagnitude((t.position-touchOrigin)/Mathf.Max(30,Screen.height*.075f),1);
            }
            if(!found) ResetTouch();
            move=Vector2.ClampMagnitude(new Vector2(x,y)+touchStick,1);
        }
        void ResetTouch(){touchId=-1;touchStick=Vector2.zero;move=Vector2.zero;}
        void Pause(){if(mode!=Mode.Play)return;mode=Mode.Pause;ResetTouch();music.Pause();}
        void Resume(){mode=Mode.Play;ResetTouch();accumulator=0;if(!muted)music.UnPause();}
        void ShowMenu()
        {
            mode=Mode.Menu; ResetTouch(); ClearPools();
            player.gameObject.SetActive(false); ground.sprite=maps[map]; Size(ground,HalfX*2,HalfY*2);
            cameraPos=Vector2.zero;cam.transform.position=new Vector3(0,0,-10);
            if(!muted&&!music.isPlaying)music.Play();
        }
        void StartRun()
        {
            ClearPools(); Array.Clear(levels,0,levels.Length); Array.Clear(cooldown,0,cooldown.Length); Array.Clear(lifetimeDamage,0,lifetimeDamage.Length);
            levels[character==0?0:1]=1;
            pos=Vector2.zero; cameraPos=pos; hp=maxHP=(character==0?100:80)+meta[1]*20;
            level=1;xp=0;nextXP=8; kills=bosses=bossNumber=reward=score=0; time=0;spawnClock=.25f;nextBoss=300;invincible=shake=banner=accumulator=0;ended=false;
            ground.sprite=maps[map];Size(ground,HalfX*2,HalfY*2);
            player.sprite=heroes[character];Size(player,.9f,.9f);player.color=Color.white;player.flipX=false;player.transform.position=pos;player.gameObject.SetActive(true);
            ResetTouch();mode=Mode.Play;CacheHUD();Play(levelSound,.8f);if(!muted&&!music.isPlaying)music.Play();
        }
        void Tick(float dt)
        {
            time=Mathf.Min(RunLimit,time+dt);
            invincible=Mathf.Max(0,invincible-dt); shake=Mathf.Max(0,shake-dt*3);banner=Mathf.Max(0,banner-dt);
            pos=At(pos+move*((character==0?4.4f:5.4f)*(1+.08f*levels[6]+.05f*meta[2]))*dt);
            player.transform.position=pos+Vector2.up*(move.sqrMagnitude>.01f?Mathf.Sin(time*17)*.045f:0);
            if(Mathf.Abs(move.x)>.02f)player.flipX=move.x<0;
            player.color=invincible>0&&Mathf.Sin(time*40)>0?new Color(1,.45f,.5f,.65f):Color.white;
            spawnClock-=dt;
            if(spawnClock<=0){SpawnEnemy(false);spawnClock=Mathf.Max(.10f,.66f-time/2200);}
            if(time>=nextBoss&&bossNumber<4&&SpawnEnemy(true))nextBoss=bossNumber==3?1140:nextBoss+300;
            UpdateEnemies(dt); Attack(dt); UpdateShots(dt); UpdateGems(dt); UpdateEffects(dt);
            if(hp<=0||time>=RunLimit){Finish();return;}
            if(xp>=nextXP)
            {
                xp-=nextXP;nextXP=Mathf.CeilToInt(nextXP*1.19f+2);level++;
                PickCards();
            }
        }
        void CacheHUD()
        {
            int t=Mathf.FloorToInt(time);
            clockText=(t/60).ToString("00")+":"+(t%60).ToString("00");
            hudText="LV "+level+"    /    "+kills+" ELIMINATIONS";
            fpsText=Mathf.RoundToInt(fps)+" FPS";
        }
        void PickCards()
        {
            int n=0;for(int i=0;i<levels.Length;i++)if(levels[i]<5)candidates[n++]=i;
            optionCount=Mathf.Min(3,n);
            if(optionCount==0)return;
            for(int i=0;i<optionCount;i++){int j=random.Next(i,n);int temp=candidates[j];candidates[j]=candidates[i];candidates[i]=temp;options[i]=candidates[i];}
            mode=Mode.Upgrade;ResetTouch();Play(levelSound,1);
        }
        void Choose(int card)
        {
            if(mode!=Mode.Upgrade||levels[card]>=5)return;
            levels[card]++;
            if(card==7){ maxHP+=20;hp=Mathf.Min(maxHP,hp+20); }
            Resume();
        }
        bool Evolved(int w)=>levels[w]>=5&&levels[Partners[w]]>=3;
        void Hurt(float amount)
        {
            if(invincible>0||ended)return;
            hp=Mathf.Max(0,hp-amount*(1-.065f*levels[9]));invincible=.5f;shake=.35f;Play(hitSound,.8f);
        }
        void Finish()
        {
            if(ended)return;ended=true; mode=Mode.Results;ResetTouch();music.Pause();
            int seconds=Mathf.FloorToInt(time);reward=kills/3+seconds/10;score=kills*10+seconds;
            gold=Mathf.Clamp(gold+reward,0,1000000);runs++;totalKills+=kills;totalBosses+=bosses;best=Mathf.Max(best,score);longest=Mathf.Max(longest,seconds);if(time>=RunLimit&&hp>0)wins++;
            Save();CacheHUD();Play(levelSound,1);
        }
        const string SavePrefix="VoidUnityFinal.";
        void LoadSave()
        {
            gold=Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix+"gold"),0,1000000);
            best=Mathf.Max(0,PlayerPrefs.GetInt(SavePrefix+"best"));runs=Mathf.Max(0,PlayerPrefs.GetInt(SavePrefix+"runs"));totalKills=Mathf.Max(0,PlayerPrefs.GetInt(SavePrefix+"kills"));totalBosses=Mathf.Max(0,PlayerPrefs.GetInt(SavePrefix+"bosses"));longest=Mathf.Max(0,PlayerPrefs.GetInt(SavePrefix+"longest"));wins=Mathf.Max(0,PlayerPrefs.GetInt(SavePrefix+"wins"));
            for(int i=0;i<3;i++)meta[i]=Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix+"meta"+i),0,5);
            character=Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix+"character"),0,1);map=Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix+"map"),0,1);
            muted=PlayerPrefs.GetInt(SavePrefix+"muted")==1;quality=Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix+"quality",1),0,1);showFps=PlayerPrefs.GetInt(SavePrefix+"fps")==1;
            volume=Mathf.Clamp01(PlayerPrefs.GetFloat(SavePrefix+"sfx",.65f));musicVolume=Mathf.Clamp01(PlayerPrefs.GetFloat(SavePrefix+"music",.3f));
        }
        void Save()
        {
            PlayerPrefs.SetInt(SavePrefix+"gold",gold);PlayerPrefs.SetInt(SavePrefix+"best",best);PlayerPrefs.SetInt(SavePrefix+"runs",runs);PlayerPrefs.SetInt(SavePrefix+"kills",totalKills);PlayerPrefs.SetInt(SavePrefix+"bosses",totalBosses);PlayerPrefs.SetInt(SavePrefix+"longest",longest);PlayerPrefs.SetInt(SavePrefix+"wins",wins);
            for(int i=0;i<3;i++)PlayerPrefs.SetInt(SavePrefix+"meta"+i,meta[i]);
            PlayerPrefs.SetInt(SavePrefix+"character",character);PlayerPrefs.SetInt(SavePrefix+"map",map);PlayerPrefs.SetInt(SavePrefix+"muted",muted?1:0);PlayerPrefs.SetInt(SavePrefix+"quality",quality);PlayerPrefs.SetInt(SavePrefix+"fps",showFps?1:0);PlayerPrefs.SetFloat(SavePrefix+"sfx",volume);PlayerPrefs.SetFloat(SavePrefix+"music",musicVolume);PlayerPrefs.Save();
        }
        void Buy(int i){int cost=25*(meta[i]+1);if(meta[i]>=5||gold<cost)return;gold-=cost;meta[i]++;Save();Play(levelSound,.6f);}
    }
}
