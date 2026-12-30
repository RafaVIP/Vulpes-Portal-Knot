using NUnit.Framework;
using UnityEngine;

public class RulesTests
{
    [Test]
    public void EveryBackdropHasTenDistinctDecorations() {
        var rows=new System.Collections.Generic.HashSet<int>();
        for(int n=1;n<=10;n++) rows.Add(KnotGame.DecorRow(n,false));
        rows.Add(KnotGame.DecorRow(3,true));
        rows.Add(KnotGame.DecorRow(10,true));
        Assert.AreEqual(12,rows.Count);
        Assert.AreEqual(120,KnotGame.DecorationCount);
        var names=new System.Collections.Generic.HashSet<string>();
        foreach(int row in rows) for(int k=0;k<10;k++) {
            var sprite=KnotGame.DecorationSprite(row*10+k);
            Assert.IsTrue(names.Add(sprite.name),sprite.name);
            Assert.Greater(sprite.rect.width,38);
            Assert.Greater(sprite.rect.height,48);
            Assert.AreSame(sprite,KnotGame.DecorationSprite(row*10+k));
        }
    }

    [Test]
    public void DecorationDepthAndMaterialsAreAvailable() {
        int prev=int.MinValue;
        foreach(string name in new[]{"BackgroundParallax","MidgroundProps","GameplayGround","Default","ForegroundFX"}) {
            Assert.IsTrue(System.Array.Exists(SortingLayer.layers,l=>l.name==name));
            int value=SortingLayer.GetLayerValueFromName(name);
            Assert.Greater(value,prev);
            prev=value;
        }
        Assert.IsNotNull(Resources.Load<Shader>("Decor/Breeze"));
        Assert.IsNotNull(Resources.Load<Material>("Decor/Stone"));
    }
    [Test]
    public void SecretMapIsSeparateFromCampaignTen() {
        Assert.AreEqual(KnotGame.SecretMap,KnotGame.CycleMap(10,1));
        Assert.AreEqual(KnotGame.SecretMap,KnotGame.CycleMap(1,-1));
        Assert.AreEqual(1,KnotGame.CycleMap(KnotGame.SecretMap,1));
        for(int roster=0;roster<6;roster++) {
            var ten=KnotGame.ExplorationStart(10,roster,false);
            Assert.False(ten.arena);
            Assert.Zero(ten.chase.stage);
            var secret=KnotGame.ExplorationStart(KnotGame.SecretMap,roster,false).Copy();
            Assert.AreEqual(10,secret.levelId);
            Assert.True(secret.arena);
            Assert.AreEqual(LastPursuit.Running,secret.chase.stage);
            for(int i=0;i<2;i++) Assert.AreEqual(Rules.Hero(roster,i),secret.chase.team[i].hero);
        }
    }

    [Test]
    public void NaveShotsHaveWarningAndCanBeJumped() {
        var c=new LastPursuit();
        c.StartRun(0,2);
        var p=c.team[0];
        p.x=LastPursuit.Casters[0]-225;
        c.Advance(.1f);
        Assert.Greater(c.volley[0],0);
        Assert.False(c.Hazard(p));
        c.Advance(LastPursuit.AimTime+.45f);
        p.x=LastPursuit.Orb(0,c.volley[0]).x;
        Assert.True(c.Hazard(p));
        p.y=90;
        Assert.False(c.Hazard(p));
        c.StartRun(0,2);
        Assert.Zero(c.volley[0]);
    }
    [Test]
    public void NaveSpinesSeparateLandingFromSideHits() {
        var c=new LastPursuit();
        c.StartRun(1,0);
        var p=c.team[0];
        p.x=LastPursuit.DeckX(0,0,0);
        Assert.True(c.Hazard(p));
        p.y=LastPursuit.DeckY(0,0,0);
        Assert.False(c.Hazard(p));
        p.x+=87;p.y-=19;
        Assert.True(c.Hazard(p));
        p.y+=80;
        Assert.False(c.Hazard(p));
        Assert.AreNotEqual(LastPursuit.DeckX(0,0,0),LastPursuit.DeckX(0,0,.4f));
    }

    [Test]
    public void WingTransitionsPreserveAllHeroes() {
        for(int h=0;h<3;h++) foreach(int gate in LastPursuit.Thresholds) {
            var c=new LastPursuit();c.StartRun(h,1);
            c.team[0].x=gate-2;
            Assert.True(c.Step(0,new InputFrame{move=Vector2.right},1f/60));
            Assert.AreEqual(h,c.team[0].hero);
            Assert.Greater(c.team[0].x,gate+100);
        }
    }
    [Test]
    public void HunterTargetsCloserRunnerAndFireDemandsSlide() {
        var c=new LastPursuit{players=2}; c.StartRun(0,1);
        c.team[0].x=LastPursuit.Foes[0]-190;
        c.team[1].x=LastPursuit.Foes[0]+80;
        for(int n=0;n<30;n++) c.Advance(1f/60);
        Assert.Greater(c.hunt[0],0);
        for(int h=0;h<3;h++){
            c.StartRun(h,1);
            c.team[0].x=LastPursuit.Gates[4]-19;
            Assert.AreEqual(h==2,c.Step(0,new InputFrame{move=Vector2.right,pressed=2},1f/60));
        }
    }
    [Test]
    public void PursuitGatesRequireTheMatchingHero() {
        var c=new LastPursuit();
        var input=new InputFrame{pressed=2,move=Vector2.right};
        c.StartRun(1,2);
        var p=c.team[0];
        p.x=LastPursuit.Gates[0]-55;
        c.Step(0,input,.02f);
        Assert.Zero(p.warp);
        p.hero=0;c.Step(0,input,.02f);
        Assert.Greater(p.x,LastPursuit.Gates[0]+LastPursuit.Rift);
        p.warp=0;p.x=LastPursuit.Gates[1]-18;
        c.Step(0,input,.02f);
        Assert.AreEqual(LastPursuit.Gates[1]-18,p.x);
        p.hero=2;c.Step(0,input,.02f);
        Assert.Greater(p.dash,0);
        p.dash=0;p.x=LastPursuit.Gates[2]-28;
        input.pressed=1;c.Step(0,input,.02f);
        Assert.Zero(c.broken);
        p.hero=1;c.Step(0,input,.02f);
        Assert.AreEqual(4,c.broken);
    }

    [Test]
    public void PursuitFireIgnoresDashAndBridgesCollapse() {
        var c=new LastPursuit(); c.StartRun(2,0);
        c.team[0].dash=.25f;c.fire=-15;
        Assert.False(c.Step(0,default,.02f));
        c.StartRun(0,1);c.Advance(.02f);
        c.team[0].x=LastPursuit.Pits[0]+115; c.team[0].y=LastPursuit.DeckY(0,0,c.clock);
        Assert.True(c.Step(0,default,.02f));
        c.Advance(.9f);
        Assert.False(c.Bridge(0));
        c.StartRun(1,2);
        Assert.True(c.Bridge(0));
    }

    [TestCase(0,0)]
    [TestCase(24,-12)]
    [TestCase(-16,64)]
    [TestCase(80,0)]
    public void RunnerLabelsStaySeparate(float dx,float dy) {
        var a=new Vector2(510,310);
        var b=a+new Vector2(dx,dy);
        var one=KnotGame.RunnerLabel(a,b,0);
        var two=KnotGame.RunnerLabel(a,b,1);
        Assert.False(one.Overlaps(two));
        Assert.Less(one.yMax,a.y-40);
        Assert.Less(two.yMax,b.y-40);
    }

    [TestCase(0,0,0,81)]
    [TestCase(1,4,12,81)]
    [TestCase(2,-12,0,92)]
    [TestCase(1,0,0,132)]
    public void MatchingRunnersKeepSeparateSprites(int hero,float dx,float dy,float width) {
        var c=new LastPursuit(); c.StartRun(hero,hero);
        var p=c.team[0];var q=c.team[1];
        if(width==92) p.dash=q.dash=.25f;
        if(width==132) p.slash=q.slash=.18f;
        Vector2 a=new(500,370),b=new(500+dx,370+dy);
        float scale=KnotGame.SpaceRunners(ref a,ref b,p,q,dx>=0);
        Assert.GreaterOrEqual(Mathf.Abs(a.x-b.x),width*scale);
        Assert.AreEqual(dx>=0,a.x<b.x);
        Assert.AreEqual(370,a.y);
        Assert.AreEqual(370+dy,b.y);
        Assert.False(KnotGame.RunnerLabel(a,b,0).Overlaps(KnotGame.RunnerLabel(a,b,1)));
        Assert.Zero(p.x);
        Assert.AreEqual(-50,q.x);
    }

    [TestCase(0,1)]
    [TestCase(0,2)]
    [TestCase(1,0)]
    [TestCase(1,2)]
    [TestCase(2,0)]
    [TestCase(2,1)]
    public void StaggeredHeroChangesKeepBothRunnersVisible(int from,int to) {
        var c=new LastPursuit(); c.StartRun(from,from);
        var p=c.team[0];var q=c.team[1];
        foreach(var runner in new[]{p,q}) {
            runner.hero=to;
            runner.change=.22f;
            Vector2 a=new(500,310),b=a;
            float scale=KnotGame.SpaceRunners(ref a,ref b,p,q,false);
            Assert.GreaterOrEqual(a.x-b.x,81*scale);
            Assert.False(KnotGame.RunnerLabel(a,b,0).Overlaps(KnotGame.RunnerLabel(a,b,1)));
        }
    }

    [TestCase(0,1,180,0)]
    [TestCase(2,2,180,0)]
    [TestCase(1,1,0,120)]
    public void IndependentRunnersKeepTheirPosition(int h,int k,float dx,float dy) {
        var c=new LastPursuit();c.StartRun(h,k);
        Vector2 a=new(500,310),b=new(500+dx,310+dy);
        Assert.AreEqual(1,KnotGame.SpaceRunners(ref a,ref b,c.team[0],c.team[1],true));
        Assert.AreEqual(new Vector2(500,310),a);
        Assert.AreEqual(new Vector2(500+dx,310+dy),b);
    }

    [Test]
    public void ProgressWaitsForBothLandings() {
        var c=new LastPursuit(); c.StartRun(1,0);
        c.team[0].x=LastPursuit.Altar;
        Assert.Less(c.Progress(1),1);
        c.team[0].done=true;
        c.team[1].x=LastPursuit.Altar/2;
        Assert.AreEqual(1,c.Progress(1));
        Assert.AreEqual(.5f,c.Progress(2));
        c.team[1].x=LastPursuit.Altar+1;
        Assert.Less(c.Progress(2),1);
        c.team[1].done=true;
        Assert.AreEqual(1,c.Progress(2));
    }

    static InputFrame RunToBook(LastPursuit c,int i) {
        // Let the second runner close part of the starting gap before the first ram.
        if(c.players==2 && i==0 && c.clock<.105f) return default;
        var p=c.team[i];
        var f=new InputFrame{move=Vector2.right};
        for(int j=0;j<LastPursuit.Gates.Length;j++){
            float d=LastPursuit.Gates[j]-p.x;
            if(d<0 || d>210 || (c.broken&(1<<j))!=0) continue;
            int h=LastPursuit.Keys[j];
            if(h!=p.hero) f.pressed=32;
            else if(d<((h==0)?110:(h==1)?80:35)) f.pressed=h==1?1:2;
        }
        for(int j=0;j<LastPursuit.Pits.Length;j++) {
            float d=LastPursuit.Pits[j]-p.x;
            if(d>0 && d<65) f.pressed|=16;
            if(p.ground && p.y>0 && d<0 && d> -800) {
                for(int k=0;k<LastPursuit.Heights[j].Length;k++)
                    if(p.x>=LastPursuit.Landing(j,k)+8 && p.x<=LastPursuit.Landing(j,k)+75) f.pressed|=16;
            }
        }
        foreach(int x in LastPursuit.Casters)
            if(x-p.x>205 && x-p.x<235) f.pressed|=16;
        for(int j=0;j<LastPursuit.Rams.Length;j++) {
            float d=LastPursuit.Rams[j]-p.x;
            if(d>54 && d<62 && (LastPursuit.RamTip(j,c.clock+.05f)<65 || LastPursuit.RamTip(j,c.clock+.22f)<65 ||
                LastPursuit.RamTip(j,c.clock+.42f)<60)) f.move=Vector2.zero;
        }
        foreach(int x in LastPursuit.Spikes) if(x-p.x>0 && x-p.x<100) f.pressed|=16;
        foreach(int x in LastPursuit.Saws) if(x-p.x>0 && x-p.x<100) f.pressed|=16;
        for(int j=0;j<LastPursuit.Foes.Length;j++)
            if(c.Monster(j)-p.x>0 && c.Monster(j)-p.x<124) f.pressed|=16;
        for(int j=0;j<LastPursuit.Bolts.Length;j++){
            float d=LastPursuit.Bolts[j]-p.x;
            float phase=LastPursuit.Drop(j,c.clock);
            if(d>48 && d<60 && phase>1.05f && phase<1.94f) f.move=Vector2.zero;
        }
        return f;
    }

    [TestCase(0,1)]
    [TestCase(1,1)]
    [TestCase(2,1)]
    [TestCase(1,2)]
    public void ReachBookUsingRealMovement(int hero,int players) {
        var c=new LastPursuit{players=players};c.StartRun(hero,0);
        for(int n=0;n<6000 && c.Progress(players)<1;n++){
            const float dt=1f/60;
            c.Advance(dt);
            for(int i=0;i<players;i++){
                var p=c.team[i];
                var f=RunToBook(c,i);
                Assert.True(c.Step(i,f,dt),$"P{i+1} at {p.x}, {p.y} frame {n}");
            }
            float a=c.team[0].x,b=players==1?a:c.team[1].x;
            c.fire=Mathf.Max(c.fire,Mathf.Min(Mathf.Max(a,b)-457,Mathf.Min(a,b)-180));
        }
        Assert.AreEqual(1,c.Progress(players));
    }
    [Test]
    public void OnlyOneReadySkillPerPlayer()
    {
        var state=new GameState();
        Assert.AreEqual(0,KnotGame.NextSkill(state,0,1,15,false,false,4));
        state.tonicCharges=1;
        state.cooldown[0]=1;
        Assert.AreEqual(-1,KnotGame.NextSkill(state,0,1,15,false,false,1));
        Assert.AreEqual(1,KnotGame.NextSkill(state,0,1,15,false,false,4));
        state.rubLeft=.3f;
        Assert.AreEqual(-1,KnotGame.NextSkill(state,0,1,15,false,false,4));
        Assert.AreEqual(0,KnotGame.NextSkill(state,1,2,15,false,false,4));
        Assert.AreEqual(-1,KnotGame.NextSkill(state,1,2,15,false,true,4));
        state.arts[2].left=.1f;
        Assert.AreEqual(-1,KnotGame.NextSkill(state,1,2,15,false,false,4));
        state.time=.4f; state.rubLeft=0;
        state.rageLeft=2;
        Assert.AreEqual(1,KnotGame.NextSkill(state,0,1,15,false,false,4));
    }

    [Test]
    public void DoctorCrossesPlatformsAndKeepsStrikeOrigin()
    {
        var f=new Foe{pos=Vector2.up*.85f};
        var target=Vector2.up*7;
        KnotGame.PursueDoctor(f,target,2);
        Assert.Greater(f.pos.y,7);
        var origin=f.pos;
        f.cycle=2; // Strike
        KnotGame.PursueDoctor(f,Vector2.zero,2);
        Assert.AreEqual(origin,f.pos);
        f.cycle=3; // Recover
        KnotGame.PursueDoctor(f,Vector2.zero,2);
        Assert.AreEqual(.85f,f.pos.y,.001f);
        Assert.AreEqual(KnotGame.PlagueVolley,KnotGame.DoctorAttack(KnotGame.PlagueVolley,7));
    }

    [Test]
    public void RecoveryRestartsOnlyOnDamageAndNeverRevives()
    {
        var state=new GameState();
        var f=new Foe{hp=5};
        f.Regenerate(30);
        Assert.False(f.aggressive);
        state.DamageFoe(f,3,0);
        f.Regenerate(5.9f);
        Assert.AreEqual(2,f.hp);
        f.Regenerate(6);
        Assert.AreEqual(3,f.hp);
        Assert.AreEqual(1.25f,KnotGame.AttackClock(f,1));
        f.cycle=2;
        Assert.AreEqual(1,KnotGame.AttackClock(f,1));
        state.time=7;
        state.DamageFoe(f,0,0);
        f.Regenerate(7.99f);
        Assert.AreEqual(3,f.hp);
        f.Regenerate(8);
        Assert.AreEqual(4,f.hp);
        state.time=9;
        state.DamageFoe(f,1,0);
        Assert.False(f.aggressive);
        f.Regenerate(14);
        Assert.AreEqual(3,f.hp);
        f.Regenerate(15);
        f.Regenerate(17);
        f.Regenerate(19);
        Assert.AreEqual(5,f.hp);
        state.time=20;
        state.DamageFoe(f,5,0);
        f.Regenerate(40);
        Assert.AreEqual(0,f.hp);
    }

    [Test]
    public void DoctorAcceleratesBelowHalfWithoutSpeedingUpHits()
    {
        Assert.AreEqual(18,KnotGame.EnemyHealth(3,5));
        var f=new Foe{doctor=true,hp=9};
        Assert.AreEqual(1,KnotGame.AttackClock(f,1));
        f.hp=8;
        Assert.AreEqual(1.3f,KnotGame.AttackClock(f,1));
        f.aggressive=true;
        Assert.AreEqual(1.5f,KnotGame.AttackClock(f,1));
        f.cycle=2;
        Assert.AreEqual(1,KnotGame.AttackClock(f,1));
    }

    [TestCase(1.65f)]
    [TestCase(9f)]
    [TestCase(-9f)]
    public void DoctorEscapesPressureAfterStrikeInsideBridge(float x)
    {
        var state=new GameState();
        var start=new Vector2(x,.85f);
        var target=start-Vector2.right*Mathf.Sign(x)*1.65f;
        var f=new Foe{doctor=true,hp=18,pos=start,cycle=2};
        state.DamageFoe(f,2,1);
        state.DamageFoe(f,2,1);
        KnotGame.PursueDoctor(f,target,.02f);
        Assert.AreEqual(start,f.pos);
        f.cycle=3;
        for(int i=0;i<16;i++) KnotGame.PursueDoctor(f,target,.02f);
        Assert.Greater(Vector2.Distance(f.pos,target),3);
        Assert.LessOrEqual(Mathf.Abs(f.pos.x),10);
        Assert.Zero(f.doctorPressure);
        Assert.Greater(f.dodgeCooldown,0);
    }

    [Test]
    public void CathedralPursuitReachesBothTowersAndDescends()
    {
        var low=KnotGame.AltarLanding(7);
        var high=KnotGame.AltarLanding(1);
        Assert.AreEqual(low.x,high.x);
        Assert.Less(high.y-low.y,KnotGame.PortalRange);
        Assert.True(KnotGame.PandaLaunch(low-Vector2.up*.44f));
        Assert.False(KnotGame.PandaLaunch(high-Vector2.up*.44f));
        Assert.Greater(13.6f*13.6f/48,high.y-low.y);
        Assert.Greater(KnotGame.DashLift(1)*KnotGame.DashLift(1)/48,1.52f);
        Assert.Less(KnotGame.DashLift(-1),0);
        Assert.Greater(KnotGame.AltarLanding(4).x,0);
        Assert.Less(KnotGame.AltarLanding(2).y,high.y);
        Assert.AreEqual(KnotGame.AltarLanding(0),KnotGame.AltarLanding(8));
        Assert.Greater(KnotGame.PerchLimit(2),KnotGame.PerchLimit(1));
    }

    [Test]
    public void CathedralBoltsCrossEachPlayersOriginalPosition()
    {
        var f=new Foe{start=Vector2.up,emberA=new Vector2(-4,2),emberB=new Vector2(5,4)};
        var copy=new GameState{foes=new[]{f}}.Copy().foes[0];
        Assert.Less(Vector2.Distance(f.emberA,KnotGame.ChaseBolt(copy,0,1/1.32f)),.001f);
        Assert.Less(Vector2.Distance(f.emberB,KnotGame.ChaseBolt(copy,1,1/1.32f)),.001f);
    }

    [Test]
    public void ElevatedAttacksOnlyHitTheirVisibleHeight()
    {
        var f=new Foe{start=new Vector2(0,4),pos=new Vector2(0,4)};
        Assert.True(KnotGame.RitualHit(f,new Vector2(9,3.53f),.5f));
        Assert.False(KnotGame.RitualHit(f,new Vector2(9,.5f),.5f));
        f.attack=2;
        Assert.True(KnotGame.RitualHit(f,new Vector2(1,3.5f),.5f));
        Assert.False(KnotGame.RitualHit(f,Vector2.zero,.5f));
    }

    [TestCase(1,.3f)]
    [TestCase(-1,.4f)]
    [TestCase(.4f,1)]
    [TestCase(.3f,-1)]
    public void PortalShotPreservesFreeAim(float x,float y) {
        Assert.AreEqual(new Vector2(x,y).normalized,KnotGame.PortalAxis(new Vector2(x,y)));
    }
    [Test] public void PortalHandsMatchPoseAndFacing() {
        Assert.Greater(KnotGame.LinkPalm(1,1).x,.5f);
        Assert.AreEqual(-KnotGame.LinkPalm(1,1).x,KnotGame.LinkPalm(1,-1).x);
        Assert.Greater(KnotGame.LinkPalm(2,1).y,1);
        Assert.Less(KnotGame.LinkPalm(3,1).y,-.4f);
    }
    [Test]
    public void NodesOnlyRequireContact() {
        Assert.True(KnotGame.TouchesNode(Vector2.zero,Vector2.up));
        Assert.False(KnotGame.TouchesNode(Vector2.zero,2*Vector2.up));
    }
    [Test] public void PlacementAndBeamHaveIndependentRanges() {
        Assert.AreEqual(6f,KnotGame.PortalRange);
        var half=new Vector2(10,5);
        Assert.AreEqual(14,KnotGame.BeamReach(new Vector2(-4,0),Vector2.right,half));
        Assert.AreEqual(6,KnotGame.BeamReach(new Vector2(-4,0),Vector2.left,half));
        Assert.AreEqual(5*Mathf.Sqrt(2),KnotGame.BeamReach(Vector2.zero,Vector2.one.normalized,half),.001f);
    }
    [Test] public void GateWaitsForThePunchBeforeOpening() {
        var state=new GameState{levelId=3};
        Assert.AreEqual(KnotGame.ExitStage.Dark,KnotGame.GateStage(state));
        state.nodes=Rules.Mask(3);
        Assert.AreEqual(KnotGame.ExitStage.Ready,KnotGame.GateStage(state));
        state.transition=2;
        state.elapsed=.6f;
        Assert.AreEqual(KnotGame.ExitStage.Crossing,KnotGame.GateStage(state));
        state.elapsed=1;
        Assert.AreEqual(KnotGame.ExitStage.Boss,KnotGame.GateStage(state));
    }
    [Test]
    public void SealedElixirsDoNotChangeTheCampaign()
    {
        var s=new GameState{levelId=7};
        for(int i=0;i<3;i++) Assert.AreEqual(GameState.MaxHearts(i),s.Hearts(i));
        Assert.AreEqual(1,s.AttackRate);
        s.elixirs=GameState.Elixir.Vitality|GameState.Elixir.Motion|GameState.Elixir.Rhythm;
        var saved=SavePoint.Read(JsonUtility.ToJson(new SavePoint(Rules.ArenaStart(s))));
        Assert.NotNull(saved);
        s=saved.snapshot;
        for(int i=0;i<3;i++) {
            Assert.AreEqual(GameState.MaxHearts(i)+1,s.Hearts(i));
            Assert.AreEqual(1.1f*HeroStats.For(i).speedFactor,s.SpeedFactor(i),.0001f);
        }
        Assert.AreEqual(1.1f,s.AttackRate);
    }
    [TestCase(16)]
    [TestCase(26)]
    public void GroveGuardiansSealEveryHitUntilBothFall(int life)
    {
        var s=Rules.ArenaStart(new GameState{levelId=7});
        var boss=new Foe{memory=true,hp=life,sealLife=life/2};
        s.foes=new[]{boss,new Foe(),new Foe()};
        s.DamageFoe(boss,life/2-1,0);
        Assert.False(boss.Warded);
        s.DamageFoe(boss,1,0);
        var seen=new System.Collections.Generic.HashSet<int>();
        for(int wave=0;wave<3;wave++) {
            Assert.AreEqual(life/2,boss.hp);
            Assert.AreNotEqual(s.foes[1].seedKind,s.foes[2].seedKind);
            for(int j=1;j<=2;j++){
                seen.Add(s.foes[j].seedKind);
                Assert.True(boss.Warded);
                Assert.False(s.DamageFoe(boss,100,0));
                Assert.True(s.DamageFoe(s.foes[j],100,0));
            }
            Assert.False(boss.Warded);
            if(wave<2)s.CallGuardians();
        }
        CollectionAssert.AreEquivalent(new[]{12,14,15},seen);
        s.DamageFoe(boss,1,2);
        boss.Regenerate(100);
        Assert.AreEqual(life/2,boss.hp);
        Assert.True(s.DamageFoe(boss,100,0));
        Assert.True(Rules.ExitOpen(s));
    }
    [Test]
    public void PagesOpenInOrderAndMemoryGuardsSeven() {
        Assert.True(KnotGame.ChapterOpen(0,0));
        Assert.False(KnotGame.ChapterOpen(1,0));
        Assert.True(KnotGame.ChapterOpen(1,1));
        var s=Rules.ArenaStart(new GameState{levelId=7});
        s.foes=new[]{new Foe{memory=true,hp=1},new Foe(),new Foe()};
        Assert.False(Rules.ExitOpen(s));
        s.DamageFoe(s.foes[0],1,0);
        Assert.True(Rules.ExitOpen(s));
    }
    [Test]
    public void ReaperHitsForTwoAndCanBeJumped() {
        var f=new Foe{attack=2};
        Assert.AreEqual(2,KnotGame.RitualDamage(f));
        Assert.True(KnotGame.RitualHit(f,Vector2.right*1.7f,.5f));
        Assert.False(KnotGame.RitualHit(f,Vector2.up*2.5f,.5f));
    }
    [Test]
    public void MesiferCrossesAboveTheArenaAndLandsInMeleeRange() {
        var a=new Vector2(-5,.95f);
        var b=new Vector2(6,.95f);
        Assert.AreEqual(a,KnotGame.FlightPath(a,b,0));
        Assert.Greater(KnotGame.FlightPath(a,b,.5f).y,3);
        Assert.Less(Vector2.Distance(b,KnotGame.FlightPath(a,b,1)),.001f);
    }
    [Test]
    public void CathedralRequiresMesiferAndPreservesParty() {
        Assert.True(Rules.HasArena(10));
        var state=Rules.ArenaStart(new GameState{levelId=10,roster=3});
        Assert.AreEqual(3,state.roster);
        var foe=new Foe{mesifer=true,hp=KnotGame.MesiferLife(1),sealLife=8};
        state.foes=new[]{foe,new Foe(),new Foe()};
        Assert.False(Rules.ExitOpen(state));
        state.DamageFoe(foe,foe.hp,1);
        Assert.AreEqual(8,foe.hp);
        for(int wave=1;wave<=2;wave++) {
            Assert.AreEqual(wave,foe.wave);
            Assert.True(state.Copy().foes[0].Warded);
            Assert.False(state.DamageFoe(foe,99,1));
            Assert.False(Rules.ExitOpen(state));
            state.DamageFoe(state.foes[1],99,1);
            state.AdvanceWave();
            Assert.AreEqual(wave,foe.wave);
            state.DamageFoe(state.foes[2],99,1);
            state.AdvanceWave();
        }
        Assert.AreEqual(3,foe.wave);
        Assert.False(foe.Warded);
        Assert.True(state.DamageFoe(foe,8,1));
        Assert.True(Rules.ExitOpen(state.Copy()));
        foe.mesifer=false; foe.doctor=true;
        Assert.False(Rules.ExitOpen(state));
    }
    [Test]
    public void MesiferWavesCanBeJumpedAndVentsDodged() {
        var f=new Foe();
        Assert.True(KnotGame.RitualHit(f,new Vector2(9,.5f),.5f));
        Assert.False(KnotGame.RitualHit(f,new Vector2(9,2),.5f));
        f.attack=KnotGame.Invocation(1,false);
        Assert.True(KnotGame.RitualHit(f,new Vector2(0,2),.5f));
        Assert.False(KnotGame.RitualHit(f,new Vector2(2,.5f),.5f));
        Assert.AreEqual(3,KnotGame.Invocation(2,true));
        Assert.AreEqual(2,KnotGame.Invocation(2,false));
    }
    [Test]
    public void BridgeAlternatesSpikesAndDropsOre() {
        Assert.Less(KnotGame.BridgeSpikes(0,0),.3f);
        Assert.Greater(KnotGame.BridgeSpikes(4,0),.75f);
        Assert.Less(KnotGame.BridgeSpikes(4,1),.3f);
        var start=KnotGame.OrePosition(3.55f,out float age);
        Assert.AreEqual(0,age,.001f);
        var end=KnotGame.OrePosition(4.4f,out _);
        Assert.Greater(start.y,5);
        Assert.Less(end.y,.4f);
        Assert.Greater(end.x-KnotGame.OrePosition(11.15f,out _).x,5);
    }
    [Test]
    public void HudAtlasKeepsFourRowsOfHighResolutionIcons() {
        var atlas=Resources.Load<Texture2D>("HudIcons");
        Assert.IsNotNull(atlas);
        Assert.AreEqual(atlas.width,atlas.height);
        Assert.Zero(atlas.width%4);
        Assert.GreaterOrEqual(atlas.width/4,256);
        Assert.Greater(atlas.mipmapCount,1);
        Assert.AreEqual(FilterMode.Trilinear,atlas.filterMode);
    }
    [Test]
    public void DoctorBarTracksNearbyPlayersDamageAndDefeat() {
        var doctor=new Foe{doctor=true,hp=18,pos=Vector2.right*10};
        var state=new GameState{levelId=3,foes=new[]{new Foe{hp=2},doctor},
            position=new[]{Vector2.zero,Vector2.right*2}};
        Assert.Zero(KnotGame.DoctorHealth(state,1));
        Assert.AreEqual(1f,KnotGame.DoctorHealth(state,2));
        state.position[0]=doctor.pos;
        state.DamageFoe(doctor,9,0);
        Assert.AreEqual(.5f,KnotGame.DoctorHealth(state,1));
        state.DamageFoe(doctor,9,0);
        Assert.Zero(KnotGame.DoctorHealth(state,2));
    }
    [Test]
    public void DoctorGuardsOnlyThirdGate() {
        var f=new Foe{doctor=true,hp=18};
        var route=new GameState{levelId=3,nodes=Rules.Mask(3),roster=2,shield=true};
        Assert.True(Rules.ExitOpen(route));
        Assert.True(Rules.HasArena(7));
        var state=Rules.ArenaStart(route);
        Assert.AreEqual(1,KnotGame.RoomEnemyCount(state));
        Assert.IsFalse(Rules.ExitOpen(state));
        var saved=SavePoint.Read(JsonUtility.ToJson(new SavePoint(state))).snapshot;
        Assert.IsTrue(saved.arena && saved.shield);
        Assert.AreEqual(2,saved.roster);
        state.foes=new[]{f};
        Assert.False(Rules.ExitOpen(state.Copy()));
        state.DamageFoe(f,18,1);
        Assert.True(Rules.ExitOpen(state));
        route.nodes=0;
        Assert.False(Rules.ExitOpen(route));
    }
    [Test]
    public void PlagueAttacksMatchRangeAndDirection() {
        var f=new Foe{pos=Vector2.zero,target=Vector2.right*4};
        f.attack=KnotGame.DoctorAttack(0,4);
        Assert.AreEqual(KnotGame.PlagueVolley,f.attack);
        var shots=new Vector2[3];
        for(int i=0;i<3;i++) {
            shots[i]=KnotGame.PlagueShot(f,i,.5f);
            Assert.True(KnotGame.DoctorHit(f,shots[i],.5f));
        }
        CollectionAssert.AllItemsAreUnique(shots);
        Assert.False(KnotGame.DoctorHit(f,Vector2.left*5,.5f));
        f.attack=KnotGame.DoctorAttack(f.attack,4);
        Assert.AreEqual(KnotGame.PlagueWave,f.attack);
        Assert.False(KnotGame.DoctorHit(f,Vector2.left*2.7f,.2f));
        Assert.True(KnotGame.DoctorHit(f,Vector2.left*2.7f,.5f));
        Assert.False(KnotGame.DoctorHit(f,Vector2.left*2.7f,.9f));
        f.attack=KnotGame.DoctorAttack(f.attack,1);
        Assert.AreEqual(KnotGame.PlagueSlash,f.attack);
        Assert.True(KnotGame.DoctorHit(f,Vector2.right,.5f));
        Assert.False(KnotGame.DoctorHit(f,Vector2.left,.5f));
        Assert.False(KnotGame.DoctorHit(f,Vector2.right*3,.5f));
    }
    [Test]
    public void TonicHealsHalfPerKillAndBoostsOnlyPanda() {
        var s=new GameState();
        Assert.AreEqual(-1,KnotGame.NextSkill(s,0,1,2,false,false,4));
        s.TakeHit(1,2);
        s.DamageFoe(new Foe{hp=1},1,1);
        Assert.AreEqual(1,s.tonicCharges);
        s.UseTonic();
        Assert.AreEqual(3.5f,s.Hearts(1));
        Assert.Zero(s.tonicCharges);
        Assert.Greater(s.JumpBonus(1),1);
        Assert.AreEqual(1,s.JumpBonus(0));
        s.TickRage(3);
        Assert.AreEqual(1,s.JumpBonus(1));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void XboxRemapsEverySlotWithoutChangingOtherPlayers(bool jumpA) {
        var other=KnotGame.DefaultXbox(jumpA);
        for(int action=0;action<9;action++) for(int bit=1;bit<=256;bit*=2) {
            var layout=KnotGame.DefaultXbox(jumpA);
            KnotGame.AssignBinding(layout,action,bit);
            Assert.AreEqual(bit,layout[action]);
            CollectionAssert.AllItemsAreUnique(layout);
            Assert.AreEqual(action<7?1<<action:0,KnotGame.XboxActions(bit,layout,true));
            Assert.AreEqual(action<6?1<<action:0,KnotGame.XboxActions(bit,layout,false));
            Assert.Zero(KnotGame.XboxActions(512,layout,true));
        }
        CollectionAssert.AreEqual(KnotGame.DefaultXbox(jumpA),other);
    }

    [Test]
    public void DesktopBindingsSwapMouseAndKeyboardWithoutDuplicates() {
        var map=KnotGame.DefaultBindings();
        int original=map[0];
        Assert.AreEqual(23,KnotGame.AssignBinding(map,0,-1));
        Assert.AreEqual(original,map[23]);
        Assert.AreEqual(-1,map[0]);
        Assert.AreEqual(0,KnotGame.AssignBinding(map,11,-1));
        Assert.AreEqual(-1,map[11]);
        Assert.AreEqual(-1,KnotGame.AssignBinding(map,4,-2));
        CollectionAssert.AllItemsAreUnique(map);
        Assert.AreEqual(original,KnotGame.DefaultBindings()[0]);
    }

    [Test]
    public void JadeSurvivesRageAndIsPrivateToPanda() {
        var s=new GameState();
        for(int i=0;i<3;i++) s.DamageFoe(new Foe{hp=1},1,1);
        s.StartRage(); s.TickRage(GameState.NoseRub);
        Assert.AreEqual(1,s.jadeGuards);
        Assert.AreEqual(1,s.jadeHalves);
        Assert.True(s.TakeHit(0));
        Assert.False(s.TakeHit(1));
        Assert.AreEqual(1,s.rubyGuards);
        s.TickRage(5);
        Assert.Zero(s.rubyGuards);
        Assert.AreEqual(1,Rules.ArenaStart(s).jadeGuards);
        Assert.False(s.TakeHit(1));
        Assert.True(s.TakeHit(1));
    }
    [Test] public void ExtendedRageDefersCooldown() {
        var s=new GameState();
        s.StartRage(); s.TickRage(GameState.NoseRub);
        var foe=new Foe{hp=3};
        s.DamageFoe(foe,s.AttackDamage(1,2),1);
        Assert.AreEqual(.5f,foe.hp);
        s.DamageFoe(foe,1,1);
        s.TickRage(6);
        Assert.Zero(s.rageDelay);
        s.TickRage(1);
        Assert.AreEqual(10,s.rageDelay);
        Assert.AreEqual(-1,KnotGame.NextSkill(s,0,1,8,false,false,4));
        s.TickRage(10);
        Assert.AreEqual(3,KnotGame.NextSkill(s,0,1,8,false,false,4));
    }
    [TestCase(1)]
    [TestCase(2)]
    public void HalfLifeTriggersExactlyOneCollapse(int players) {
        var s=new GameState();
        var f=new Foe{mesifer=true,hp=KnotGame.MesiferLife(players)};
        s.DamageFoe(f,f.hp/2-.5f,1);
        Assert.False(KnotGame.StartCollapse(f,players,1));
        s.DamageFoe(f,.5f,1);
        Assert.True(KnotGame.StartCollapse(f,players,2));
        Assert.False(KnotGame.DeckGone(f,2));
        Assert.True(KnotGame.DeckGone(f,4));
        Assert.False(KnotGame.StartCollapse(f,players,4));
        f.Regenerate(20);
        Assert.AreEqual(KnotGame.MesiferLife(players)/2,f.hp);
        f.hp=0;
        Assert.False(KnotGame.DeckGone(f,5));
    }
    [Test] public void CollapseRestoresOnDefeatAndWingsAreNotTargets() {
        var f=new Foe{hp=15,mesifer=true,collapseAt=8};
        Assert.False(KnotGame.DeckGone(f,7));
        Assert.True(KnotGame.DeckGone(f,8));
        Assert.Less(KnotGame.HurtPoint(f,Vector2.right*3).x,1);
        Assert.AreEqual(2,KnotGame.HurtPoint(f,Vector2.up*2).y);
        f.hp=0;
        Assert.False(KnotGame.DeckGone(f,9));
    }
    [Test] public void FloralPullKeepsHeightAndSnowLastsTwoSeconds() {
        foreach(float x in new[]{-4f,4f}) {
            var p=KnotGame.FloralPull(new Vector2(x,1),Vector2.zero,.1f);
            Assert.AreEqual(1,p.y);
            Assert.Less(Mathf.Abs(p.x),4);
        }
        Assert.AreEqual(2,KnotGame.SnowDuration);
    }
    [Test]
    public void BerserkerProtectsOnlyPandaForFiveSeconds() {
        var state=new GameState{shield=true};
        state.StartRage();
        for(int i=0;i<30;i++) {
            Assert.IsFalse(state.Enraged(1));
            state.TickRage(.02f);
        }
        Assert.AreEqual(1.5f,state.SpeedFactor(1));
        Assert.AreEqual(2.5f,state.AttackDamage(1,2));
        Assert.IsFalse(state.Enraged(0));
        Assert.IsFalse(state.Enraged(2));
        Assert.AreEqual(0,new SavePoint(state).snapshot.rageLeft);
        for(int i=0;i<250;i++) {
            Assert.IsTrue(state.Enraged(1));
            if(i<2) Assert.IsFalse(state.TakeHit(1,2));
            state.TickRage(.02f);
        }
        Assert.IsTrue(state.shield);
        Assert.IsFalse(state.Enraged(1));
        Assert.AreEqual(1f,state.SpeedFactor(1));
        Assert.AreEqual(2,state.AttackDamage(1,2));
        state.shield=false;
        Assert.IsTrue(state.TakeHit(1));
    }

    [Test]
    public void PandaKillsStackWithoutRepeatingWindup() {
        var state=new GameState();
        state.StartRage();
        state.TickRage(GameState.NoseRub);
        for(int n=0;n<3;n++) {
            var foe=new Foe{hp=4};
            Assert.IsTrue(state.DamageFoe(foe,4,1));
            Assert.IsFalse(state.DamageFoe(foe,4,1));
            Assert.IsFalse(state.WindingUp);
            Assert.IsTrue(state.Enraged(1));
        }
        Assert.AreEqual(11f,state.rageLeft);
        Assert.Greater(state.bonusNotice,0);
        var copy=state.Copy();
        copy.TickRage(10.5f);
        Assert.AreEqual(.5f,copy.rageLeft);
        Assert.AreEqual(0,copy.bonusNotice);
        copy.TickRage(.5f);
        Assert.IsFalse(copy.Enraged(1));
    }

    [Test]
    public void OnlyPandaFinishingHitsDuringRageAddTime() {
        var state=new GameState();
        state.StartRage();
        state.DamageFoe(new Foe{hp=1},1,1);
        Assert.Zero(state.rageLeft);
        state.TickRage(GameState.NoseRub+1);
        var foe=new Foe{hp=2};
        state.DamageFoe(foe,1,1);
        state.DamageFoe(foe,1,0);
        state.DamageFoe(new Foe{hp=1},1,2);
        Assert.AreEqual(4f,state.rageLeft,.0001f);
        Assert.Zero(state.bonusNotice);
        state.TickRage(4);
        state.DamageFoe(new Foe{hp=1},1,1);
        Assert.Zero(state.rageLeft);
    }

    [Test]
    public void SoloBossNeedsBothHeroesButNoAltarVotes() {
        var state=new GameState{levelId=10,phase=1};
        Rules.BossHit(state,true,0,0);
        Assert.AreEqual(1,state.phase);
        Rules.BossHit(state,true,1,1);
        Assert.AreEqual(2,state.phase);
        Rules.BossHit(state,true,0,0);
        Assert.AreEqual(4,state.phase);
        Rules.BossHit(state,true,2,1);
        Rules.BossHit(state,true,0,1);
        Assert.AreEqual(4,state.phase);
        Rules.BossHit(state,true,1,1);
        Assert.AreEqual(6,state.phase);
        Rules.BossHit(state,true,0,2);
        Assert.Greater(state.mirror,0);
    }

    [Test]
    public void PairBossRetainsBothAltarVotes() {
        var state=new GameState{levelId=10,phase=2};
        Rules.BossHit(state,false,0,0);
        Assert.AreEqual(3,state.phase);
        state.phase=4;
        Rules.BossHit(state,false,1,1);
        Rules.BossHit(state,false,2,1);
        Assert.AreEqual(5,state.phase);
    }

    [TestCase(true,16,1,4,2,32,8)]
    [TestCase(false,1,2,8,4,32,16)]
    public void XboxBindings(bool jumpA,int a,int b,int x,int y,int lb,int rb) {
        var actions=new[]{a,b,x,y,lb,rb};
        for(int i=0;i<actions.Length;i++)
            Assert.AreEqual(actions[i],KnotGame.XboxActions(1<<i,jumpA,false));
        Assert.AreEqual(0,KnotGame.XboxActions(0xffc0,jumpA,false));
        Assert.AreEqual(64|a|x,KnotGame.XboxActions(128|1|4,jumpA,true));
    }

    [TestCase(0,3)]
    [TestCase(1,5)]
    [TestCase(2,3)]
    public void IndividualHearts(int hero,int total) {
        var state=new GameState{shield=true};
        Assert.IsFalse(state.TakeHit(hero));
        Assert.IsFalse(state.shield);
        for(int n=total;n>0;n--) {
            Assert.AreEqual(n,state.Hearts(hero));
            Assert.IsTrue(state.TakeHit(hero));
        }
        Assert.AreEqual(0,state.Hearts(hero));
        Assert.IsFalse(state.TakeHit(hero));
        int other=(hero+1)%3;
        Assert.AreEqual(GameState.MaxHearts(other),state.Hearts(other));
        Assert.AreEqual(100,state.integrity);
    }
    [Test] public void HeartSaveRoundTrip() {
        var state=new GameState();
        state.TakeHit(1);
        var save=new SavePoint(state);
        state.TakeHit(1);
        Assert.AreEqual(4,SavePoint.Read(JsonUtility.ToJson(save)).snapshot.Hearts(1));
        save.snapshot.wounds=new int[1];
        Assert.IsNull(SavePoint.Read(JsonUtility.ToJson(save)));
    }

    [Test] public void ExitRequiresEveryNodeOnEveryRoute() {
        for(int level=1;level<=10;level++) {
            var state=new GameState{levelId=level};
            int all=Rules.Mask(level);
            for(int mask=0;mask<=all;mask++) {
                state.nodes=mask;
                Assert.AreEqual(mask==all,Rules.ExitOpen(state),$"Level {level}, nodes {mask}");
            }
        }
    }
    [Test] public void SprintExitRemainsIndependentOfMainRoute() {
        var state=new GameState{levelId=4,bonus=35};
        Assert.IsTrue(Rules.ExitOpen(state));
        state.bonus=0;
        Assert.IsFalse(Rules.ExitOpen(state));
    }

    [Test] public void PortalCooldownStartsOnlyOnSecondPlacement() {
        var state=new GameState();
        Assert.IsTrue(state.PlacePortal(2,1));
        Assert.Zero(state.portalDelay);
        Assert.IsFalse(state.PlacePortal(0,0));
        Assert.AreEqual(1,state.nextLink);
        Assert.IsTrue(state.PlacePortal(5,-2));
        Assert.AreEqual(2f,state.portalDelay);
        Assert.IsFalse(state.PlacePortal(6,1));
        CollectionAssert.AreEqual(new[]{2,5},state.floorId);
        state.portalDelay=Rules.TickPortal(state.portalDelay,2);
        Assert.IsTrue(state.PlacePortal(6,1));
        CollectionAssert.AreEqual(new[]{6,0},state.floorId);
        Assert.Zero(state.portalDelay);
    }

    [Test] public void CrossingProtectsThreadWithoutRestartingCooldown() {
        var state=new GameState();
        state.PlacePortal(2,1);
        state.PlacePortal(5,-2);
        state.portalDelay=state.portalProtection=Rules.TickPortal(state.portalDelay,.75f);
        state.ConsumePortalPair();
        CollectionAssert.AreEqual(new[]{0,0},state.floorId);
        CollectionAssert.AreEqual(new[]{0f,0f},state.offset);
        Assert.AreEqual(0,state.nextLink);
        Assert.AreEqual(1.25f,state.portalDelay);
        Assert.AreEqual(2f,state.portalProtection);
        Assert.AreEqual(0,Rules.TickPortal(state.portalDelay,Rules.PortalCooldown));
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    public void HeartOnlyHealsCollectorOnce(int hero) {
        var state=new GameState();
        Assert.IsFalse(state.CollectHeart(2,hero));
        Assert.AreEqual(0,state.shards);
        state.TakeHit(hero);
        state.TakeHit(hero);
        state.TakeHit((hero+1)%3);
        Assert.IsTrue(state.CollectHeart(2,hero));
        Assert.AreEqual(1,state.wounds[hero]);
        Assert.IsFalse(state.shield);
        Assert.IsFalse(state.CollectHeart(2,(hero+1)%3));
        Assert.AreEqual(1,state.wounds[(hero+1)%3]);
        Assert.IsFalse(state.Copy().CollectHeart(2,hero));
    }

    [TestCase(-.32f)]
    [TestCase(.32f)]
    [TestCase(0f)]
    public void MonsterContactSeparatesWithoutCrossing(float x) {
        var delta=new Vector2(x,.3f);
        float push=KnotGame.ContactPush(delta);
        Assert.AreEqual(Mathf.Sign(x),Mathf.Sign(push));
        Assert.AreEqual(.9f,(delta+Vector2.right*push).magnitude,.0001f);
        Assert.AreEqual(0,KnotGame.ContactPush(Vector2.up));
    }

    [TestCase(0,3,7.2f,1,10.5f,2.05f)]
    [TestCase(1,5,6f,2,10f,2.45f)]
    [TestCase(2,3,3.15f,1,11f,12.22f)]
    public void HeroProfile(int hero,int hearts,float speed,int damage,float jump,float reach) {
        var stats=HeroStats.For(hero);
        Assert.AreEqual(hearts,GameState.MaxHearts(hero));
        Assert.AreEqual(speed,6*stats.speedFactor,.001f);
        Assert.AreEqual(damage,stats.damage);
        Assert.AreEqual(jump,10*stats.jumpFactor,.001f);
        Assert.AreEqual(reach,stats.reach,.001f);
    }

    [Test] public void OnlyPenguinDashHasHalfSecondOverride() {
        Assert.AreEqual(.5f,HeroStats.SkillCooldown(2,1,1.2f));
        Assert.AreEqual(3f,HeroStats.SkillCooldown(1,1,1.2f));
        Assert.AreEqual(4f,HeroStats.SkillCooldown(2,2,2f));
        Assert.AreEqual(GameState.RageCooldown,HeroStats.SkillCooldown(1,3,4f));
    }

    [Test] public void OneSecondOfFlightAfterSecondJump() {
        var state=new GameState{wingOwner=1,wingLeft=HeroStats.WingJump+HeroStats.GlideSeconds};
        for(int i=0;i<10;i++) { Assert.IsFalse(state.Gliding(1)); state.TickWings(.02f); }
        for(int i=0;i<50;i++) {
            Assert.IsFalse(state.Gliding(0));
            Assert.IsTrue(state.Gliding(1));
            state.TickWings(.02f);
        }
        Assert.IsFalse(state.Gliding(1));
    }

    [Test] public void CoastRequiresMatchingInput() {
        float left=HeroStats.CoastSeconds;
        float first=HeroStats.Coast(ref left,1,.02f);
        Assert.Greater(first,HeroStats.Coast(ref left,1,.02f));
        Assert.AreEqual(0,HeroStats.Coast(ref left,-1,.02f));
        Assert.AreEqual(0,left);
        left=-HeroStats.CoastSeconds;
        Assert.Less(HeroStats.Coast(ref left,-1,.02f),0);
        Assert.AreEqual(0,HeroStats.Coast(ref left,0,.02f));
        Assert.AreEqual(0,left);
    }

    [Test] public void PenguinWalkAndDash() {
        float walk=HeroStats.For(2).speedFactor;
        Assert.AreEqual(1.05f/2,walk,.0001f);
        Assert.Greater(HeroStats.DashSpeed,2*6*HeroStats.For(0).speedFactor);
        Assert.AreEqual(15,HeroStats.DashVelocity(1,-1));
        Assert.AreEqual(-15,HeroStats.DashVelocity(0,-1));
        Assert.AreEqual(3,HeroStats.DashSpeed*HeroStats.DashSeconds,.001f);
    }

    [Test] public void SoloMovementUsesWasdInBothSavedLayouts() {
        var map=KnotGame.DefaultBindings();
        Assert.AreEqual(1,KnotGame.SoloMovementGroup(map));
        for(int k=6;k<10;k++) KnotGame.AssignBinding(map,k,map[k+11]);
        Assert.AreEqual(0,KnotGame.SoloMovementGroup(map));
    }
    [Test] public void FallThresholdsAndShieldDirection() {
        Assert.Zero(KnotGame.FallCost(19.9f,0));
        Assert.AreEqual(1,KnotGame.FallCost(20,2));
        Assert.AreEqual(2,KnotGame.FallCost(29.9f,1));
        Assert.AreEqual(4,KnotGame.FallCost(30,1));
        var knight=new Foe{attack=-1};
        Assert.True(KnotGame.ShieldBlocks(22,knight,Vector2.left));
        Assert.False(KnotGame.ShieldBlocks(22,knight,Vector2.right));
        Assert.False(KnotGame.ShieldBlocks(22,knight,Vector2.up*2));
    }
    [Test] public void EnemyProgressionAndHeartBudget() {
        int[] hearts={0,0,0,0,1,1,2,2,2,3};
        for(int n=1;n<=10;n++) {
            Assert.AreEqual(hearts[n-1],KnotGame.HeartCount(KnotGame.EnemyCount(n)));
            Assert.AreEqual(n>=6?2:1,KnotGame.EnemyDamage(n));
            if(n>1) Assert.Greater(KnotGame.EnemySpeed(n),KnotGame.EnemySpeed(n-1));
            for(int type=0;type<5;type++) {
                int hp=KnotGame.EnemyHealth(n,type);
                Assert.AreEqual(1+(n-1)/3+(type==1 || type==3?1:0),hp);
                Assert.LessOrEqual(Mathf.CeilToInt(hp/(float)HeroStats.For(1).damage),3);
            }
        }
        Assert.AreEqual(1,KnotGame.HeartCount(10));
        Assert.AreEqual(1,KnotGame.HeartCount(19));
        Assert.AreEqual(2,KnotGame.HeartCount(20));
    }

    [Test] public void HeavyHitRespectsShieldAndZeroHealth() {
        var state=new GameState{shield=true};
        Assert.IsFalse(state.TakeHit(0,2));
        state.TakeHit(0,2);
        Assert.AreEqual(1,state.Hearts(0));
        state.TakeHit(0,2);
        Assert.AreEqual(0,state.Hearts(0));
    }

    [Test] public void PlayerAssignments() {
        for(int a=0;a<3;a++) for(int b=0;b<3;b++) {
            if(a==b) continue;
            int r=Rules.Pair(a,b);
            Assert.AreEqual(a,Rules.Hero(r,0));
            Assert.AreEqual(b,Rules.Hero(r,1));
            var point=new SavePoint(new GameState{roster=r});
            Assert.AreEqual(r,SavePoint.Read(JsonUtility.ToJson(point)).snapshot.roster);
        }
    }
    [Test] public void PortalProtectionLastsTwoSeconds()
    {
        float time=Rules.PortalCooldown;
        for(int frame=0;frame<120;frame++) {
            Assert.False(Rules.OverLimit(18,12,time));
            time=Rules.TickPortal(time,1f/60);
        }
        Assert.Zero(time);
        Assert.True(Rules.OverLimit(18,12,time));
        Assert.False(Rules.OverLimit(12,12,time));
    }
    [Test] public void Thresholds()
    {
        var t=ScriptableObject.CreateInstance<Tuning>();
        try {
            Assert.AreEqual(0,Rules.Tension(7,t));
            Assert.AreEqual(1,Rules.Tension(8,t));
            Assert.AreEqual(2,Rules.Tension(12,t));
            Assert.AreEqual(3,Rules.Tension(12.01f,t));
        } finally { Object.DestroyImmediate(t); }
    }
    [Test] public void Progression()
    {
        int[] slots={1,1,2,2,2,3,3,4,4,4};
        int[] masks={3,3,3,7,3,7,7,7,15,3};
        for(int n=1;n<=10;n++) {
            Assert.AreEqual(slots[n-1],Rules.Slots(n));
            Assert.AreEqual(masks[n-1],Rules.Mask(n));
        }
    }
    [Test] public void Votes()
    {
        var s=new GameState{levelId=2};
        Rules.Vote(s,0); Rules.Vote(s,0); Assert.AreEqual(0,s.roster);
        Rules.Vote(s,1); Assert.AreEqual(2,Rules.Hero(s.roster,0));
        Assert.AreEqual(1,Rules.Hero(s.roster,1));
    }
    [Test] public void Restore()
    {
        var s=new GameState{levelId=4,nodes=5,checkpoint=true,arches=true};
        s.cooldown[0]=2;
        var save=new SavePoint(s);
        s.position[0]=Vector2.zero;
        var loaded=SavePoint.Read(JsonUtility.ToJson(save));
        Assert.AreEqual(5,loaded.snapshot.nodes);
        Assert.AreEqual(-1,loaded.snapshot.position[0].x);
        Assert.AreEqual(0,loaded.snapshot.cooldown[0]);
        save.schemaVersion=2;
        Assert.IsNull(SavePoint.Read(JsonUtility.ToJson(save)));
        Assert.IsNull(SavePoint.Read("{}"));
    }
}
