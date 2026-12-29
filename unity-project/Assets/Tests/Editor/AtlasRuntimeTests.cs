using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class AtlasRuntimeTests
{
    const System.Reflection.BindingFlags Instance=System.Reflection.BindingFlags.NonPublic |
        System.Reflection.BindingFlags.Instance;

    static void RideFrost(KnotGame game,GameState state,AtlasPlan plan,Rigidbody2D p,Rigidbody2D partner)
    {
        var mode=Physics2D.simulationMode;
        Physics2D.simulationMode=SimulationMode2D.Script;
        var foes=state.foes;
        state.foes=state.Copy().foes;
        foreach(var f in state.foes) f.hp=0;
        try {
            void Step(int frames) {
                for(int j=0;j<frames;j++) {
                    Physics2D.SyncTransforms();
                    game.SendMessage("FixedUpdate");
                    Physics2D.Simulate(Time.fixedDeltaTime);
                }
            }
            void Board(float x,float y) {
                p.position=plan.Local(x-.38f,y+.52f);
                partner.position=plan.Local(x+.38f,y+.52f);
                p.linearVelocity=partner.linearVelocity=Vector2.zero;
            }
            Board(44,36); Step(390);
            Assert.AreEqual(15.52f,p.position.y+plan.oy,.22f,"Descenso");
            Assert.AreEqual(1,state.nodes);
            Assert.AreEqual(0,state.wounds[0]);
            Board(106,9); Step(490);
            Assert.AreEqual(3,state.nodes);
            Assert.AreEqual(36.52f,partner.position.y+plan.oy,.22f,"Subida");
            Assert.AreEqual(0,state.wounds[1]);
            var input=(Vector2[])typeof(KnotGame).GetField("move",Instance).GetValue(game);
            input[0]=input[1]=Vector2.right; Step(48);
            input[0]=input[1]=Vector2.zero;
            Assert.Greater(p.position.x+plan.ox,108);
            Assert.AreEqual(36.52f,p.position.y+plan.oy,.15f,"Salir de la cabina sin saltar");
        } finally {
            state.foes=foes;
            Physics2D.simulationMode=mode;
        }
    }
    static void CheckPursuit(KnotGame game,GameState original,AtlasPlan plan,Rigidbody2D p,Rigidbody2D partner)
    {
        var state=original.Copy();
        var field=typeof(KnotGame).GetField("s",Instance);
        var fight=typeof(KnotGame).GetMethod("Fight",Instance);
        field.SetValue(game,state);
        try {
            var foe=state.foes[0];
            for(int i=1;i<state.foes.Length;i++)state.foes[i].hp=0;
            foe.timer=.14f;
            void Approach(float x,float y,int frames) {
                p.position=partner.position=state.position[0]=state.position[1]=plan.Local(x,y);
                for(int k=0;k<frames;k++)fight.Invoke(game,new object[]{.02f});
            }
            Approach(52,8.53f,1);
            Approach(43,9.53f,90);
            Assert.AreEqual(33,foe.perch,"Cambio de plataforma del bombardero");
            var shot=new GameState.Missile{source=3,kind=27,point=plan.Local(49,8.39f),speed=Vector2.right*7};
            state.missiles.Add(shot);
            var step=typeof(KnotGame).GetMethod("MoveShots",Instance);
            for(int k=0;k<51;k++)step.Invoke(game,new object[]{.02f});
            Assert.IsTrue(state.missiles.Contains(shot),"El barril debe superar 6,9 m");
            for(int k=0;k<10;k++)step.Invoke(game,new object[]{.02f});
            Assert.IsFalse(state.missiles.Contains(shot),"Fin del suelo");
        } finally {field.SetValue(game,original);}
    }
    static void CrossLocks(KnotGame game,GameState state,AtlasPlan plan,Rigidbody2D p,Rigidbody2D partner)
    {
        var shoot=typeof(KnotGame).GetMethod("Shoot",Instance);
        var cross=typeof(KnotGame).GetMethod("ChapterGates",Instance);
        var dash=(float[])typeof(KnotGame).GetField("iceBurst",Instance).GetValue(game);
        for(int i=0;i<plan.gates.Length;i++){
            var g=plan.gates[i];
            var landing=plan.Local(g.x,g.y+.52f);
            string label=plan.name+" "+g.kind+" "+landing;
            if(g.kind=="F"){
                state.roster=Rules.Pair(0,1);
                state.castSide=1;
                state.portalDelay=0;
                p.position=partner.position=landing;
                shoot.Invoke(game,new object[]{0,Vector2.down});
                var path=new Vector2(g.dx,g.h).normalized;
                state.castSide=g.dx<0?-1:1;
                shoot.Invoke(game,new object[]{0,path});
                game.SendMessage("Traverse");
                Assert.AreEqual(landing.y+g.h,p.position.y,.15f,label);
                if(g.dx!=0) Assert.AreEqual(landing.x+g.dx,p.position.x,1.3f,label);
                Assert.AreEqual(p.position.y,partner.position.y,.15f,label);
                continue;
            }
            state.roster=Rules.Pair(g.kind=="D"?2:1,0);
            p.position=landing+Vector2.left;
            cross.Invoke(game,new object[]{0,Vector2.right});
            Assert.Less(p.position.x,landing.x-1,label);
            if(g.kind=="D"){
                dash[0]=HeroStats.DashSpeed;
                cross.Invoke(game,new object[]{0,Vector2.right*dash[0]});
                Assert.Greater(p.position.x,landing.x+1,label);
                dash[0]=0;
            } else {
                var sword=state.arts[1];
                sword.owner=0; sword.dir=Vector2.right; sword.left=.23f;
                cross.Invoke(game,new object[]{0,Vector2.right});
                Assert.AreNotEqual(0,state.openWalls&(1<<i),label);
                var animate=typeof(KnotGame).GetMethod("MechanismArt",Instance);
                animate.Invoke(game,new object[]{state.weatherTime});
                Assert.IsNotNull(GameObject.Find("Esquirla de jade"),label);
                animate.Invoke(game,new object[]{state.weatherTime+1f});
                var debris=(ICollection)typeof(KnotGame).GetField("rubble",Instance).GetValue(game);
                Assert.Zero(debris.Count,label);
                sword.left=0;
            }
        }
    }

    // Opt-in GPU review. Render through the live gameplay camera at a 16:9 fullscreen resolution.
    static void Review(KnotGame game,AtlasPlan plan,int chapter)
    {
        string dir=System.Environment.GetEnvironmentVariable("KNOT_REVIEW");
        if(string.IsNullOrEmpty(dir)) return;
        System.IO.Directory.CreateDirectory(dir);
        var cam=game.GetComponent<Camera>();
        var origin=cam.transform.position;
        float zoom=cam.orthographicSize;
        var target=RenderTexture.GetTemporary(1920,1080,24);
        var image=new Texture2D(1920,1080,TextureFormat.RGB24,false);
        var previous=RenderTexture.active;
        var update=typeof(KnotGame).GetMethod("UpdateAtlasArt",Instance);
        try{
            cam.targetTexture=target;
            cam.orthographicSize=7;
            int index=0,fireIndex=0;
            void Shot(float x,float y,float fireTime=-1){
                var centre=plan.Local(Mathf.Clamp(x,12.44f,plan.w-12.44f),Mathf.Clamp(y+1.8f,7,plan.h-7));
                cam.transform.position=new Vector3(centre.x,centre.y,-10);
                update.Invoke(game,new object[]{1.3f});
                if(fireTime>=0) typeof(KnotGame).GetMethod("AnimateFire",Instance).Invoke(game,new object[]{fireTime});
                cam.Render();
                RenderTexture.active=target;
                image.ReadPixels(new Rect(0,0,1920,1080),0,0);
                image.Apply();
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir,fireTime>=0?$"Fire{chapter:00}-{fireIndex++:00}.jpg":$"N{chapter:00}-{index++:00}.jpg"),image.EncodeToJPG(96));
            }
            foreach(var light in plan.lights){
                if(light.color is not ("BC66FF" or "FF9027" or "f57aff" or "ff6fc3")) continue;
                for(int step=0;step<3;step++){
                    Shot(light.x,light.y,step*.23f);
                }
            }
            Shot(plan.ox,plan.oy);
            foreach(var f in plan.floors) if(f.node>=0) Shot(f.x,f.y);
            var end=plan.floors[plan.floors.Length-1];
            Shot(end.x,end.y);
            var seen=new System.Collections.Generic.HashSet<float>();
            foreach(var g in plan.gates) if(g.kind=="F" && seen.Add(g.x)) Shot(g.x,g.y);
            if(chapter==6) Shot(159,13);
            if(chapter==7) Shot(26,22);
            if(chapter==9) Shot(22,54);
        } finally {
            cam.targetTexture=null;
            cam.transform.position=origin;
            cam.orthographicSize=zoom;
            RenderTexture.active=previous;
            RenderTexture.ReleaseTemporary(target);
            Object.Destroy(image);
            update.Invoke(game,new object[]{0f});
        }
    }

    static void ReviewAttack(KnotGame game,Vector2 centre,int chapter,int id)
    {
        string dir=System.Environment.GetEnvironmentVariable("KNOT_REVIEW");
        if(string.IsNullOrEmpty(dir))return;
        var camera=game.GetComponent<Camera>();
        var origin=camera.transform.position;
        var zoom=camera.orthographicSize;
        var prev=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(1280,720,24);
        var image=new Texture2D(1280,720,TextureFormat.RGB24,false);
        var update=typeof(KnotGame).GetMethod("UpdateAtlasArt",Instance);
        try{
            camera.targetTexture=rt;
            camera.orthographicSize=4;
            camera.transform.position=new Vector3(centre.x,centre.y+.7f,-10);
            update.Invoke(game,new object[]{1.3f});
            camera.Render();
            RenderTexture.active=rt;
            image.ReadPixels(new Rect(0,0,1280,720),0,0);
            image.Apply();
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir,$"Bestiario-N{chapter:00}-{id+1:00}.jpg"),image.EncodeToJPG(96));
        }finally{
            camera.targetTexture=null;
            camera.transform.position=origin;
            camera.orthographicSize=zoom;
            RenderTexture.active=prev;
            RenderTexture.ReleaseTemporary(rt);
            Object.Destroy(image);
            update.Invoke(game,new object[]{0f});
        }
    }

    // Isolate one authored nest at a time, using the real host simulation and renderers.
    static void ExerciseBestiary(KnotGame game,GameState original,AtlasPlan plan,Rigidbody2D p,Rigidbody2D partner)
    {
        Assert.NotNull(plan.creatures,plan.name);
        Assert.AreEqual(plan.nests.Length,plan.creatures.Length);
        var stateField=typeof(KnotGame).GetField("s",Instance);
        var fight=typeof(KnotGame).GetMethod("Fight",Instance);
        var draw=typeof(KnotGame).GetMethod("DrawMonsters",Instance);
        var before=p.position;
        var other=partner.position;
        var seen=new System.Collections.Generic.HashSet<int>();
        for(int j=0;j<plan.creatures.Length;j++){
            int id=plan.creatures[j];
            var floor=plan.floors[plan.nests[j]];
            Assert.Less(floor.node,0,plan.name);
            float nestX=floor.x+plan.NestOffset(j);
            Assert.LessOrEqual(Mathf.Abs(plan.NestOffset(j))+.5f,floor.w*.5f);
            foreach(var spike in plan.spikes)if(Mathf.Abs(spike.y-floor.y)<1.5f)
                Assert.Greater(Mathf.Abs(spike.x-nestX),1.6f,plan.name);
            foreach(var gate in plan.gates)if(gate.kind=="F" && Mathf.Abs(gate.x-nestX)<1.45f){
                Assert.Greater(Mathf.Abs(gate.y-floor.y),.9f,plan.name);
                Assert.Greater(Mathf.Abs(gate.y+gate.h-floor.y),.9f,plan.name);
            }
            if(!seen.Add(id))continue;
            if(original.levelId>=6) CheckPatrol(j);
            for(int side=-1;side<=1;side+=2)ExerciseAttack(j,side);
        }
        stateField.SetValue(game,original);
        p.position=before; partner.position=other;
        p.linearVelocity=partner.linearVelocity=Vector2.zero;
        draw.Invoke(game,null);

        void CheckPatrol(int j)
        {
            // On a different storey the creature should patrol without firing through it.
            var state=original.Copy();
            stateField.SetValue(game,state);
            for(int k=0;k<state.foes.Length;k++) if(k!=j)state.foes[k].hp=0;
            var foe=state.foes[j];
            var start=foe.pos;
            p.position=partner.position=state.position[0]=state.position[1]=start+Vector2.up*6;
            var floor=plan.floors[plan.nests[j]];
            var center=plan.Local(floor.x,floor.y);
            float motion=0;
            for(int k=0;k<75;k++){
                state.time+=.04f; state.foeTime+=.04f;
                fight.Invoke(game,new object[]{.04f});
                Assert.Zero(foe.cycle,plan.name);
                Assert.LessOrEqual(Mathf.Abs(foe.pos.x-center.x),floor.w*.5f-.49f,plan.name);
                motion=Mathf.Max(motion,Vector2.Distance(start,foe.pos));
            }
            if(plan.creatures[j] is 20 or 22 or 24 or 25 or 26 or 27 or 32 or 33 or 40 or 42 or 44 or 45 or 47)
                Assert.Greater(motion,.2f,plan.name+" #"+plan.creatures[j]);
        }

        void ExerciseAttack(int j,int side)
        {
            int id=plan.creatures[j];
            var floor=plan.floors[plan.nests[j]];
            float nestX=floor.x+plan.NestOffset(j);
            bool capture=side==(plan.NestOffset(j)<0?1:-1);
            var state=original.Copy();
            stateField.SetValue(game,state);
            for(int k=0;k<state.foes.Length;k++)if(k!=j)state.foes[k].hp=0;
            var f=state.foes[j];
            f.timer=0;
            p.position=partner.position=state.position[0]=state.position[1]=plan.Local(nestX+side*1.2f,floor.y+.53f);
            p.linearVelocity=partner.linearVelocity=Vector2.zero;
            int phases=0,activeFrames=0;
            Foe ally=null;
            if(id==21){
                ally=state.foes[j==0?1:j-1];
                ally.pos=f.pos+Vector2.right*3;
                ally.hp=1;ally.stunnedUntil=state.time+10;
            }
            var frames=new System.Collections.Generic.HashSet<Sprite>();
            string label=plan.name+" #"+(id+1);
            var pack=(System.Array)typeof(KnotGame).GetField("pack",Instance).GetValue(game);
            var actor=pack.GetValue(j);
            var body=(SpriteRenderer)actor.GetType().GetField("body").GetValue(actor);
            if(id==36){
                typeof(KnotGame).GetMethod("Wound",Instance).Invoke(game,new object[]{f,99f,0});
                Assert.Zero(f.hp);
                Assert.AreEqual(2,f.cycle,label);
                for(int k=0;k<32;k++){
                    fight.Invoke(game,new object[]{.045f});
                    draw.Invoke(game,null);
                    if(capture && k==8)ReviewAttack(game,f.pos,original.levelId,id);
                    Assert.IsFalse(body.enabled,label);
                }
                Assert.AreEqual(3,f.cycle,label);
                Assert.AreNotEqual(0,f.hitMask,label);
                return;
            }
            for(int k=0;k<95;k++){
                state.time+=.045f;state.foeTime+=.045f;
                fight.Invoke(game,new object[]{.045f});
                draw.Invoke(game,null);
                Assert.IsTrue(body.enabled && body.sprite,label);
                if(capture && f.cycle==2 && ++activeFrames==8)ReviewAttack(game,f.pos,original.levelId,id);
                frames.Add(body.sprite);
                phases|=1<<f.cycle;
                if(f.cycle==3)break;
            }
            Assert.AreEqual(side,f.attack,label);
            Assert.AreEqual(14,phases&14,label);
            if(id==7){ Assert.AreNotEqual(0,f.hitMask,label); Assert.Zero(state.injury,label); }
            if(id==21)Assert.Greater(ally.hasteUntil,state.foeTime,label);
            Assert.Greater(frames.Count,15,label);
        }
    }

    [Test]
    public void LateCreaturesAttackSoonerWithoutSkippingWarningsOrInterrupts()
    {
        var foe=new Foe();
        for(int phase=0;phase<=3;phase++){
            foe.cycle=phase;
            Assert.AreEqual(1,KnotGame.CreatureStep(5,foe,1,.6f,false));
            for(int n=6;n<=10;n++){
                float step=KnotGame.CreatureStep(n,foe,1,.6f,false);
                Assert.Greater(step,1);
                if(phase==1) {
                    foe.aggressive=true;
                    Assert.GreaterOrEqual(.6f/KnotGame.CreatureStep(n,foe,1,.6f,true),.3999f);
                    foe.aggressive=false;
                }
            }
        }
        foe.cycle=4;
        Assert.AreEqual(1,KnotGame.CreatureStep(10,foe,1,.6f,true));
        foe.cycle=2; foe.reflected=true;
        Assert.AreEqual(1,KnotGame.CreatureStep(10,foe,1,.6f,true));
    }

    [Test]
    public void ChaptersCoverAllCreatures()
    {
        var entries=new System.Collections.Generic.HashSet<int>();
        for(int n=1;n<=10;n++){
            var plan=AtlasPlan.Load(n);
            Assert.LessOrEqual(plan.nests.Length,32,"One bit per enemy in CombatArt.hit");
            Assert.AreEqual(plan.nests.Length,plan.creatures.Length);
            Assert.AreEqual(plan.nests.Length,new System.Collections.Generic.HashSet<int>(plan.nests).Count);
            foreach(int id in plan.creatures){
                Assert.That(id,Is.InRange(0,47));
                entries.Add(id);
            }
        }
        Assert.AreEqual(48,entries.Count);
    }

    static IEnumerator VisitFieldGuide(KnotGame game)
    {
        var type=typeof(KnotGame);
        var roster=new System.Collections.Generic.HashSet<int>();
        var id=type.GetProperty("GuideId",Instance);
        var groups=(string[][])type.GetField("techniques",System.Reflection.BindingFlags.Static |
            System.Reflection.BindingFlags.NonPublic).GetValue(null);
        game.SendMessage("OpenGuide");
        for(int section=1;section<=11;section++){
            var entries=(System.Collections.Generic.List<int>)type.GetField("guideIds",Instance).GetValue(game);
            if(section<11)CollectionAssert.AreEquivalent(new System.Collections.Generic.HashSet<int>(AtlasPlan.Load(section).creatures),entries);
            for(int row=0;row<entries.Count;row++){
                game.SendMessage("SelectGuide",row);
                int index=(int)id.GetValue(game);
                roster.Add(index);
                Assert.IsNotEmpty((string)type.GetMethod("GuideLife",Instance).Invoke(game,new object[]{index}));
                for(int j=0;j<(index<48?1:groups[index-48].Length);j++){
                    if(j>0)game.SendMessage("ChangeTechnique",1);
                    type.GetMethod("GuideTiming",Instance).Invoke(game,new object[]{index,0f});
                    float wind=(float)type.GetField("guideWind",Instance).GetValue(game);
                    float strike=(float)type.GetField("guideStrike",Instance).GetValue(game);
                    Assert.Greater(strike,0);
                    type.GetField("guideStart",Instance).SetValue(game,Time.unscaledTime-wind-strike*.55f);
                    yield return null;
                }
            }
            game.SendMessage("GuideLevel",1);
        }
        Assert.AreEqual(55,roster.Count);
        game.SendMessage("CloseGuide");
    }

    static void ExerciseGrove(KnotGame game)
    {
        var type=typeof(KnotGame);
        var s=(GameState)type.GetField("s",Instance).GetValue(game);
        var boss=s.foes[0];
        var cam=game.GetComponent<Camera>();
        string dir=System.Environment.GetEnvironmentVariable("KNOT_REVIEW");
        void Shot(string name) {
            game.SendMessage("LateUpdate");
            if(string.IsNullOrEmpty(dir))return;
            var previous=RenderTexture.active;
            var rt=RenderTexture.GetTemporary(1280,720,24);
            var image=new Texture2D(1280,720,TextureFormat.RGB24,false);
            try {
                cam.targetTexture=rt;
                cam.Render();
                RenderTexture.active=rt;
                image.ReadPixels(new Rect(0,0,1280,720),0,0);
                image.Apply();
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir,"Grove"+name+".jpg"),image.EncodeToJPG(92));
            } finally {
                cam.targetTexture=null; RenderTexture.active=previous;
                RenderTexture.ReleaseTemporary(rt); Object.Destroy(image);
            }
        }
        void Step(float dt) {
            s.time+=dt;s.weatherTime+=dt;s.foeTime+=dt;
            game.SendMessage("Fight",dt);
        }
        Assert.AreEqual(3,s.foes.Length);
        boss.timer=0;
        Step(.02f);Step(1);Step(.6f);
        Assert.AreEqual(0,boss.attack);
        Assert.AreEqual(2,boss.cycle);
        Shot("Leaves");
        boss.cycle=0;boss.timer=0;boss.invocation=2;
        Step(.02f);Step(1);Step(.3f);
        Assert.AreEqual(2,boss.attack);
        Shot("Lance");
        Assert.True(GameObject.Find("Lanza de espino").GetComponent<SpriteRenderer>().enabled);
        s.DamageFoe(boss,100,0);
        Assert.True(boss.Warded);
        foreach(var plant in s.foes) if(plant.seedKind!=0)
            foreach(var player in s.position) Assert.Greater(Vector2.Distance(player,plant.pos),1);
        Shot("Ward");
        for(int i=1;i<=2;i++)s.DamageFoe(s.foes[i],100,0);
        s.position[0]=s.position[1]=new Vector2(-3,.6f);
        s.time+=10;
        System.Array.Clear(s.wounds,0,3);
        Step(1.2f);Step(1);
        Assert.AreEqual(3,boss.attack);
        Assert.Greater(boss.pos.y,5);
        Step(.4f);
        Shot("Dive");
        Step(.35f);
        Assert.AreEqual(2,s.wounds[Rules.Hero(s.roster,0)]);
        Assert.AreEqual(.85f,boss.pos.y,.001f);
        s.CallGuardians();
        for(int j=0;j<80;j++)Step(.02f);
        Shot("Seeds");
        Assert.True(s.foes[2].seedKind==15);
        Assert.IsNotEmpty(s.missiles);
        for(int i=1;i<=2;i++)s.DamageFoe(s.foes[i],100,0);
        s.DamageFoe(boss,100,0);
        Assert.IsEmpty(s.missiles);
        s.weatherTime+=1.6f;Shot("Fracture");
        var sky=GameObject.Find("Fractura").GetComponent<SpriteRenderer>();
        Assert.AreEqual(.5f,sky.color.a,.01f);
        s.weatherTime+=1.7f;Shot("After");
        Assert.AreEqual(1,sky.color.a);
    }

    [UnityTest]
    public IEnumerator VisitChapters()
    {
        yield return new EnterPlayMode();
        AudioListener.pause=true;
        yield return SceneManager.LoadSceneAsync("00_Boot");
        yield return null;
        yield return null;
        var game=Object.FindAnyObjectByType<KnotGame>();
        Assert.IsNotNull(game);
        yield return VisitFieldGuide(game);
        for(int n=1;n<=10;n++){
            var plan=AtlasPlan.Load(n);
            Assert.IsNotNull(plan);
            game.SendMessage("Play",new GameState{levelId=n});
            yield return null;
            yield return null;
            yield return new WaitForFixedUpdate();
            Assert.IsTrue(SceneManager.GetSceneByName("N"+n.ToString("00")).isLoaded);
            var p=GameObject.Find("P1").GetComponent<Rigidbody2D>();
            Assert.IsTrue(p.simulated);
            if(n==2 || n==10) {
                var pickup=GameObject.Find("Escudo").GetComponent<SpriteRenderer>();
                var icons=(Sprite[])typeof(KnotGame).GetField("hudIcons",Instance).GetValue(game);
                Assert.IsNotNull(pickup.sprite);
                Assert.AreSame(icons[14],pickup.sprite,"El escudo debe coincidir con el HUD en N"+n);
            }
            Assert.IsNotNull(Physics2D.Raycast(Vector2.up,Vector2.down,1.1f,1<<8).collider);
            Assert.IsTrue(GameObject.Find("Salida").activeInHierarchy);
            Assert.IsTrue(GameObject.Find("Nodo").activeInHierarchy);
            Assert.AreEqual(plan.floors.Length+plan.lifts.Length,
                System.Array.FindAll(Object.FindObjectsByType<PlatformEffector2D>(),e=>e.name=="Superficie").Length);
            var state=(GameState)typeof(KnotGame).GetField("s",Instance).GetValue(game);
            Review(game,plan,n);
            var partner=GameObject.Find("P2").GetComponent<Rigidbody2D>();
            if(n==6) CheckPursuit(game,state,plan,p,partner);
            for(int j=0;j<plan.creatures.Length;j++)
                if(plan.creatures[j]==21) Assert.Greater(state.foes[j].hp,0,"Tambor sin aliados "+j);
            if(n==5) RideFrost(game,state,plan,p,partner);
            foreach(var floor in plan.floors){
                if(floor.node<0) continue;
                var landing=plan.Local(floor.x,floor.y+.55f);
                p.position=partner.position=landing;
                p.linearVelocity=partner.linearVelocity=Vector2.zero;
                game.SendMessage("FixedUpdate");
                Assert.Zero(state.transition,plan.name+" al llegar a "+landing+" pos "+state.position[0]);
                Assert.AreNotEqual(0,state.nodes&(1<<floor.node),plan.name);
                if(floor.node==0 && (n==2 || n==10)) {
                    var pickup=GameObject.Find("Escudo").GetComponent<SpriteRenderer>();
                    Assert.IsTrue(pickup.enabled);
                    p.position=pickup.transform.position;
                    game.SendMessage("FixedUpdate");
                    game.SendMessage("DrawEncounter");
                    Assert.IsTrue(state.shield && state.collected,plan.name);
                    Assert.IsFalse(pickup.enabled);
                }
            }
            Assert.AreEqual(Rules.Mask(n),state.nodes);
            Assert.IsTrue(Rules.ExitOpen(state));
            var mouths=new System.Collections.Generic.HashSet<Vector2>();
            foreach(var g in plan.gates) if(g.kind=="F"){
                mouths.Add(plan.Local(g.x,g.y));
                mouths.Add(plan.Local(g.x+g.dx,g.y+g.h));
            }
            var finish=plan.floors[plan.floors.Length-1];
            mouths.Remove(plan.Local(finish.x,finish.y));
            var sprites=Object.FindObjectsByType<SpriteRenderer>();
            Assert.AreEqual(mouths.Count,System.Array.FindAll(sprites,r=>r.name=="Umbral de relevo").Length);
            Assert.AreEqual(plan.teeth.Length,System.Array.FindAll(sprites,r=>r.name=="Colmillo" && r.sprite).Length);
            Assert.AreEqual(3*plan.spikes.Length,System.Array.FindAll(sprites,r=>r.name=="Púa" && r.sprite).Length);
            Assert.IsNotNull(typeof(KnotGame).GetField("survey",Instance).GetValue(game));
            var protectedAreas=(System.Collections.Generic.List<Rect>)typeof(KnotGame)
                .GetField("brazierBounds",Instance).GetValue(game);
            var phases=new System.Collections.Generic.HashSet<byte>();
            foreach(var sr in sprites) if(sr.sharedMaterial && sr.sharedMaterial.shader.name=="Knot/AtlasDetail" && sr.sharedMaterial.GetFloat("_Mode")>=2){
                var quad=sr.bounds;
                Assert.IsTrue(protectedAreas.Exists(area=>area.Contains(quad.min) && area.Contains(quad.max)),sr.name);
                Assert.AreEqual(n==1?2f:n==3?3f:4f,sr.sharedMaterial.GetFloat("_Mode"));
                Assert.AreEqual(4,sr.transform.childCount);
                Assert.IsTrue(phases.Add(((Color32)sr.color).r),"Fuegos sincronizados N"+n);
            }
            Assert.AreEqual(n switch {1=>4,3=>7,10=>10,_=>0},phases.Count);
            Assert.AreEqual(phases.Count,protectedAreas.Count,"Stale brazier bounds in "+plan.name);
            if(n==1) Assert.AreEqual(4,System.Array.FindAll(sprites,r=>r.name=="Llama del alba").Length);
            if(n==10) Assert.AreEqual(2,System.Array.FindAll(sprites,r=>r.name=="Brasero del órgano" && r.sprite).Length);
            if(n==10) Assert.AreEqual(10,System.Array.FindAll(sprites,r=>r.name=="Fuego del eclipse").Length);
            if(n==3) Assert.AreEqual(plan.lights.Length,System.Array.FindAll(sprites,r=>r.name=="Llama de fragua").Length);
            CrossLocks(game,state,plan,p,partner);
            ExerciseBestiary(game,state,plan,p,partner);
            var tip=plan.teeth[0];
            p.position=plan.Local(tip.x,tip.y+.48f);
            game.SendMessage("FixedUpdate");
            Assert.AreEqual(-1,state.transition,"Púas de "+plan.name);
            Assert.IsFalse(p.simulated);
        }
        game.SendMessage("Play",Rules.ArenaStart(new GameState{levelId=7}));
        yield return null;
        yield return null;
        ExerciseGrove(game);
        game.SendMessage("Lobby");
        Object.Destroy(game.gameObject);
        yield return new ExitPlayMode();
    }
}
