using UnityEngine;
namespace VoidSurvivor
{
    public sealed partial class VoidGame
    {
        sealed class Enemy { public SpriteRenderer r; public bool on; public Vector2 p; public float hp,max,flash,attack,phase; public int type,serial,number; }
        sealed class Projectile { public SpriteRenderer r; public bool on,hostile; public Vector2 p,v; public float life,damage; public int pierce,hitA,hitB,serialA,serialB; }
        sealed class Gem { public SpriteRenderer r; public bool on; public Vector2 p; public int value; }
        sealed class Effect { public SpriteRenderer r; public bool on,hazard; public Vector2 p; public float life,total,radius,damage; public int number; public Color color; }
        readonly Enemy[] enemies=new Enemy[240];
        readonly Projectile[] shots=new Projectile[180];
        readonly Gem[] gems=new Gem[360];
        readonly Effect[] effects=new Effect[100];
        SpriteRenderer MakeRenderer(string name,Sprite sprite,int order,Transform parent)
        {
            var obj=new GameObject(name);obj.transform.SetParent(parent,false);
            var r=obj.AddComponent<SpriteRenderer>();r.sprite=sprite;r.sortingOrder=order;return r;
        }
        void CreatePools()
        {
            var root=new GameObject("Preallocated combat object pools").transform;root.SetParent(transform,false);
            for(int i=0;i<enemies.Length;i++)enemies[i]=new Enemy{r=MakeRenderer("Enemy "+i,enemySprites[0],3,root)};
            for(int i=0;i<shots.Length;i++)shots[i]=new Projectile{r=MakeRenderer("Projectile "+i,dotSprite,7,root)};
            for(int i=0;i<gems.Length;i++)gems[i]=new Gem{r=MakeRenderer("XP "+i,gemSprite,2,root)};
            for(int i=0;i<effects.Length;i++)effects[i]=new Effect{r=MakeRenderer("Effect "+i,ringSprite,5,root)};
            ClearPools();
        }
        void ClearPools()
        {
            foreach(var e in enemies){e.on=false;e.r.enabled=false;}
            foreach(var s in shots){s.on=false;s.r.enabled=false;}
            foreach(var g in gems){g.on=false;g.r.enabled=false;}
            foreach(var f in effects){f.on=false;f.r.enabled=false;}
        }
        bool SpawnEnemy(bool boss)
        {
            Enemy e=null;
            for(int i=boss?enemies.Length-4:0;i<(boss?enemies.Length:enemies.Length-4);i++)if(!enemies[i].on){e=enemies[i];break;}
            if(e==null)return false;
            int type=boss?3:random.Next(time<35?1:time<75?2:3);
            int edge=random.Next(4);
            e.p=edge<2?new Vector2(edge==0?-HalfX+.2f:HalfX-.2f,Rand(-HalfY,HalfY)):new Vector2(Rand(-HalfX,HalfX),edge==2?-HalfY+.2f:HalfY-.2f);
            // Avoid instantly spawning on the player near a corner.
            if((e.p-pos).sqrMagnitude<9)e.p=-e.p;
            e.on=true;e.serial++;e.type=type;e.hp=e.max=EnemyHP[type]*(1+time/300f);e.flash=0;e.attack=2;e.phase=1;
            e.r.sprite=enemySprites[type];e.r.color=Color.white;e.r.transform.position=e.p;e.r.flipX=false;Size(e.r,EnemySize[type],EnemySize[type]);e.r.enabled=true;
            if(boss){e.number=++bossNumber;banner=3;shake=.5f;Play(bossSound,1);}
            return true;
        }
        void UpdateEnemies(float dt)
        {
            foreach(var e in enemies)
            {
                if(!e.on)continue;
                Vector2 delta=pos-e.p;float d=delta.magnitude;
                float speed=EnemySpeed[e.type]*(1+time/1800);
                if(d>.001f)e.p=At(e.p+delta/d*Mathf.Min(d,speed*dt));
                if(Mathf.Abs(delta.x)>.03f)e.r.flipX=delta.x<0;
                e.flash=Mathf.Max(0,e.flash-dt);
                e.r.color=e.flash>0?new Color(1,.45f,.6f):Color.white;
                e.r.transform.position=e.p+Vector2.up*Mathf.Sin(time*(e.type==1?16:9)+e.serial)*.035f;
                if(d<EnemySize[e.type]*.38f+.3f)Hurt(EnemyDamage[e.type]);
                if(e.type==3)
                {
                    e.phase=e.hp/e.max<.35f?3:e.hp/e.max<.7f?2:1;
                    e.attack-=dt;
                    if(e.attack<=0)
                    {
                        e.attack=3.8f-e.phase*.55f;
                        FX(pos,1.35f+e.phase*.2f,1.1f,pink,0,true,14+e.phase*4);
                        if(e.number>=2||e.phase>=2)
                        {
                            int n=e.number>=3?10:5;
                            float a=Mathf.Atan2(delta.y,delta.x);
                            for(int j=0;j<n;j++){float angle=e.number>=3?a+j*Mathf.PI*2/n:a+(j-(n-1)*.5f)*.22f;Fire(e.p,new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*3.5f,12,true,1,false);}
                        }
                    }
                }
            }
        }
        int Nearest()
        {
            int bestIndex=-1;float bestDist=float.PositiveInfinity;
            for(int i=0;i<enemies.Length;i++)if(enemies[i].on){float d=(enemies[i].p-pos).sqrMagnitude;if(d<bestDist){bestDist=d;bestIndex=i;}}
            return bestIndex;
        }
        void Attack(float dt)
        {
            for(int w=0;w<4;w++)
            {
                int n=levels[w];if(n==0)continue;
                cooldown[w]-=dt;if(cooldown[w]>0)continue;
                int nearest=Nearest();if(nearest<0)continue;
                bool evolved=Evolved(w);
                float power=(1+.1f*levels[4]+.08f*meta[0])*(1+.25f*(n-1))*(evolved?1.8f:1);
                float interval=w==0?.42f:w==1?.72f:w==2?1.55f:1.15f;
                cooldown[w]=interval*(1-.08f*levels[5]);
                switch(w)
                {
                    case 0:
                        Vector2 direction=(enemies[nearest].p-pos).normalized;
                        if(direction.sqrMagnitude<.01f)direction=Vector2.right;
                        Fire(pos,direction*14f,19*power,false,evolved?3:1,evolved);
                        if(Mathf.Abs(direction.x)>.02f)player.flipX=direction.x<0;
                        FX(pos+direction*.45f,.25f,.12f,cyan,0);Play(shotSound,.35f);break;
                    case 1:
                    case 2:
                        float radius=(w==1?1.55f:2.5f)+n*.18f;
                        if(evolved)radius*=1.25f;
                        for(int i=0;i<enemies.Length;i++)if(enemies[i].on&&(enemies[i].p-pos).sqrMagnitude<=radius*radius)Damage(enemies[i],(w==1?24:35)*power,w);
                        FX(pos,radius,.4f,w==1?cyan:new Color(.67f,.45f,1),0);Play(shotSound,.45f);break;
                    case 3:
                        int remaining=n+(evolved?4:1);
                        for(int i=0;i<enemies.Length&&remaining>0;i++)if(enemies[i].on&&(enemies[i].p-pos).sqrMagnitude<36)
                        {FX(enemies[i].p,.6f,.22f,new Color(.72f,.75f,1),0);Damage(enemies[i],28*power,w);remaining--;}
                        Play(shotSound,.6f);break;
                }
            }
        }
        void Fire(Vector2 p,Vector2 velocity,float damage,bool hostile,int pierce,bool evolved)
        {
            foreach(var b in shots)
            {
                if(b.on)continue;
                b.on=true;b.p=p;b.v=velocity;b.damage=damage;b.hostile=hostile;b.pierce=pierce;b.life=hostile?5:2;b.hitA=b.hitB=-1;
                b.r.color=hostile?pink:evolved?new Color(.8f,.45f,1):cyan;
                b.r.transform.position=p;b.r.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(velocity.y,velocity.x)*Mathf.Rad2Deg);
                Size(b.r,hostile?.25f:.38f,hostile?.25f:.10f);b.r.enabled=true;return;
            }
        }
        void Stop(Projectile b){b.on=false;b.r.enabled=false;}
        void UpdateShots(float dt)
        {
            foreach(var b in shots)
            {
                if(!b.on)continue;b.p+=b.v*dt;b.life-=dt;b.r.transform.position=b.p;
                if(b.life<=0||Mathf.Abs(b.p.x)>HalfX+1||Mathf.Abs(b.p.y)>HalfY+1){Stop(b);continue;}
                if(b.hostile){if((b.p-pos).sqrMagnitude<.32f*.32f){Hurt(b.damage);Stop(b);}continue;}
                for(int i=0;i<enemies.Length;i++)
                {
                    Enemy e=enemies[i];if(!e.on||(i==b.hitA&&e.serial==b.serialA)||(i==b.hitB&&e.serial==b.serialB))continue;
                    float radius=EnemySize[e.type]*.44f+.1f;
                    if((b.p-e.p).sqrMagnitude>radius*radius)continue;
                    Damage(e,b.damage,0);
                    if(--b.pierce<=0){Stop(b);break;}
                    if(b.hitA<0){b.hitA=i;b.serialA=e.serial;}else{b.hitB=i;b.serialB=e.serial;}
                }
            }
        }
        void Damage(Enemy e,float damage,int weapon)
        {
            if(!e.on)return;lifetimeDamage[weapon]+=Mathf.Min(damage,e.hp);e.hp-=damage;e.flash=.12f;
            if(quality>0)FX(e.p,.32f,.35f,Color.white,Mathf.RoundToInt(damage));
            if(e.hp>0)return;
            e.on=false;e.r.enabled=false;kills++;
            bool boss=e.type==3;
            if(boss){bosses++;hp=Mathf.Min(maxHP,hp+25);shake=.6f;Play(bossSound,.8f);}
            FX(e.p,boss?1.8f:.5f,.3f,boss?pink:cyan,0);
            DropGem(e.p,boss?30:1);
        }
        void DropGem(Vector2 p,int value)
        {
            foreach(var g in gems)if(!g.on){g.on=true;g.p=p;g.value=value;g.r.transform.position=p;g.r.enabled=true;g.r.color=new Color(.32f,1,.62f);Size(g.r,value>1?.35f:.16f,value>1?.35f:.16f);return;}
            // Preserve XP when the bounded pool is full by merging into an existing gem.
            int i=random.Next(gems.Length);gems[i].value+=value;
        }
        void UpdateGems(float dt)
        {
            float radius=1.6f+levels[8]*.5f;
            foreach(var g in gems)
            {
                if(!g.on)continue;Vector2 d=pos-g.p;float distance=d.magnitude;
                if(distance<radius&&distance>.001f)g.p+=d/distance*Mathf.Min(distance,7.5f*dt);
                g.r.transform.position=g.p;
                if((g.p-pos).sqrMagnitude<.30f*.30f){g.on=false;g.r.enabled=false;xp+=g.value;Play(gemSound,.17f);}
            }
        }
        void FX(Vector2 p,float radius,float duration,Color c,int number,bool hazard=false,float damage=0)
        {
            if(!hazard&&quality==0&&number!=0)return;
            Effect slot=null;
            // Reserve the first 16 slots for boss warnings.
            for(int i=hazard?0:16;i<(hazard?16:effects.Length);i++)if(!effects[i].on){slot=effects[i];break;}
            if(slot==null)return;
            slot.on=true;slot.p=p;slot.radius=radius;slot.life=slot.total=duration;slot.color=c;slot.number=number;slot.hazard=hazard;slot.damage=damage;
            slot.r.transform.position=p;slot.r.color=c;slot.r.enabled=number==0;Size(slot.r,radius*2,radius*2);
        }
        void UpdateEffects(float dt)
        {
            foreach(var f in effects)
            {
                if(!f.on)continue;f.life-=dt;
                if(f.life<=0)
                {
                    f.on=false;f.r.enabled=false;
                    if(f.hazard){if((f.p-pos).sqrMagnitude<f.radius*f.radius)Hurt(f.damage);FX(f.p,f.radius,.3f,pink,0);}
                    continue;
                }
                float ratio=f.life/f.total;Color c=f.color;c.a=f.hazard?.45f+.5f*Mathf.Abs(Mathf.Sin(time*12)):ratio;
                f.r.color=c;
                float size=f.radius*2*(f.hazard?1:1.25f-.65f*ratio);Size(f.r,size,size);
            }
        }
    }
}
