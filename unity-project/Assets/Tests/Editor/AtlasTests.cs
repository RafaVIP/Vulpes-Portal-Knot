using NUnit.Framework;
using UnityEngine;

public class AtlasTests
{
    [TestCase(960,560)]
    [TestCase(1920,1080)]
    [TestCase(1024,768)]
    [TestCase(2560,1080)]
    public void ArenaBarsClearAttacksAndBothPlayers(float w,float h)
    {
        float scale=Mathf.Min(w/960,h/560);
        w/=scale; h/=scale;
        var doctor=new Foe{doctor=true,attack=KnotGame.PlagueWave};
        float zoom=Mathf.Max(7.15f,11.3f*h/w);
        foreach(float y in new[]{.85f,2.57f,2.84f,2.85f,4.5f}) {
            doctor.pos=Vector2.up*y;
            var bar=KnotGame.ArenaBossPanel(doctor,w,h);
            float centre=h*(.5f+(2.65f-y)/(2*zoom));
            float radius=h*5.55f/(2*zoom);
            Assert.True(bar.yMax<centre-radius || bar.yMin>centre+radius);
        }
        doctor.pos=Vector2.up;
        doctor.attack=KnotGame.PlagueVolley;
        doctor.target=Vector2.up*4;
        doctor.cycle=1;
        var volley=KnotGame.ArenaBossPanel(doctor,w,h);
        doctor.cycle=2;
        Assert.AreEqual(volley,KnotGame.ArenaBossPanel(doctor,w,h));
        Assert.Greater(volley.y,h*.8f);
        var boss=KnotGame.ArenaBossPanel(new Foe{mesifer=true},w,h);
        var hint=KnotGame.ArenaBossHint(w,h);
        Assert.Greater(boss.yMin,h*(.5f+5.1f/(2*Mathf.Max(8.2f,11.3f*h/w))));
        Assert.Greater(hint.yMin,boss.yMax);
        foreach(var r in new[]{boss,hint,volley}) {
            Assert.LessOrEqual(r.yMax,h);
            for(int i=0;i<2;i++) {
                var row=KnotGame.PandaResources(i,w,h,true);
                Assert.False(r.Overlaps(row));
                Assert.False(r.Overlaps(new Rect(row.x,h-66,row.width,27)));
            }
        }
    }

    [TestCase(960,560)]
    [TestCase(1920,1080)]
    [TestCase(1024,768)]
    [TestCase(2560,1080)]
    public void GroveHudClearsDiveAndBothPlayers(float w,float h)
    {
        float scale=Mathf.Min(w/960,h/560);
        w/=scale; h/=scale;
        var panel=KnotGame.GroveFlightBar(w,h);
        var alert=KnotGame.GroveRootNotice(w,h);
        float zoom=Mathf.Max(7.15f,11.3f*h/w);
        // Reserve the dive down through the deck, including the tip of the spear.
        float bottom=h*(.5f+(2.65f+1)/ (2*zoom));
        Assert.Greater(panel.yMin,bottom);
        Assert.Greater(alert.yMin,panel.yMax);
        Assert.Less(alert.yMax,h);
        for(int player=0;player<2;player++) {
            var resources=KnotGame.PandaResources(player,w,h,true);
            var hearts=new Rect(resources.x,h-66,resources.width,27);
            foreach(var r in new[]{panel,alert}) {
                Assert.False(r.Overlaps(hearts));
                Assert.False(r.Overlaps(resources));
            }
        }
    }

    [TestCase(0)]
    [TestCase(8)]
    [TestCase(16)]
    [TestCase(18)]
    public void GuideKeepsNonExplodingAttackersVisible(int id)
    {
        var atlas=new Texture2D(2,2);
        try {
            Assert.IsTrue(atlas.LoadImage(Resources.Load<TextAsset>("Bestiary/F"+id).bytes));
            for(int i=0;i<40;i++){
                int frame=KnotGame.GuideFrame(id,i);
                var pixels=atlas.GetPixels(frame%8*160,(4-frame/8)*160,160,160);
                Assert.IsTrue(System.Array.Exists(pixels,c=>c.a>.5f),"Empty frame "+i);
            }
        }finally{Object.DestroyImmediate(atlas);}
    }

    [TestCase(100)]
    [TestCase(146)]
    [TestCase(176)]
    public void BellRingerKeepsPlateWhenDuoZoomCrowdsRadar(int width)
    {
        var used=new System.Collections.Generic.List<Rect>{
            new Rect(875.56f,0,150,160), new Rect(587.3f,4.87f,56.75f,67.89f),
            new Rect(647.05f,4,118,24), new Rect(438.28f,232,119,24)
        };
        for(int y=-12;y<=60;y++) {
            var plate=KnotGame.EnemyPlate(new Vector2(851.46f,y),width,995.56f,used);
            Assert.AreEqual(width,plate.width);
            Assert.GreaterOrEqual(plate.yMin,3);
            Assert.LessOrEqual(plate.yMax,556);
            Assert.GreaterOrEqual(plate.xMin,4);
            Assert.LessOrEqual(plate.xMax,991.56f);
            foreach(var obstacle in used) Assert.IsFalse(plate.Overlaps(obstacle));
        }
    }

    [TestCase(960,10)]
    [TestCase(960,480)]
    [TestCase(1250,1246)]
    public void EnemyNamesStackClearOfTheSpriteAndScreenEdges(int width,int x)
    {
        var head=new Vector2(x,250);
        var used=new System.Collections.Generic.List<Rect>();
        for(int j=0;j<3;j++) {
            var plate=KnotGame.EnemyPlate(head,140,width,used);
            Assert.AreEqual(140,plate.width);
            Assert.GreaterOrEqual(plate.xMin,4);
            Assert.LessOrEqual(plate.xMax,width-4);
            Assert.Less(plate.yMax,head.y);
            foreach(var other in used) Assert.IsFalse(plate.Overlaps(other));
            used.Add(plate);
        }
    }

    [TestCase(38.57f)]
    [TestCase(19.28f)]
    public void EnemyPlatesClearFireAtBothZooms(float pixelsPerMetre)
    {
        var fire=new Rect(0,0,3.45f*pixelsPerMetre+6,4.2f*pixelsPerMetre+6);
        fire.center=new Vector2(480,270);
        foreach(float x in new[]{fire.xMin,480,fire.xMax}) {
            var used=new System.Collections.Generic.List<Rect>{fire};
            foreach(float width in new[]{100f,146f,176f}) {
                var plate=KnotGame.EnemyPlate(new Vector2(x,fire.center.y+18),width,960,used);
                Assert.AreEqual(width,plate.width);
                Assert.Less(plate.yMax,fire.yMin);
                foreach(var obstacle in used) Assert.IsFalse(plate.Overlaps(obstacle));
                used.Add(plate);
            }
        }
    }

    [Test] public void EnemyNearRadarKeepsNameBesideItsHead()
    {
        var radar=new Rect(840,0,120,160);
        var plate=KnotGame.EnemyPlate(new Vector2(930,95),144,960,
            new System.Collections.Generic.List<Rect>{radar});
        Assert.AreEqual(144,plate.width);
        Assert.IsFalse(plate.Overlaps(radar));
        Assert.LessOrEqual(plate.xMax,840);
    }
    [Test] public void MessiferBanksWithoutRollingWithTheScythe()
    {
        Assert.AreEqual(0,KnotGame.DiveBank(-1,0),.001f);
        Assert.AreEqual(0,KnotGame.DiveBank(1,1),.001f);
        Assert.Less(KnotGame.DiveBank(1,.5f),-10);
        for(int tick=0;tick<=60;tick++) {
            float u=tick/60f;
            float angle=KnotGame.DiveBank(1,u);
            Assert.That(angle,Is.InRange(-15f,.001f));
            Assert.AreEqual(-angle,KnotGame.DiveBank(-1,u),.001f);
        }
    }
    [Test] public void PairKeepsFoxTailOutsidePartnerFace()
    {
        var fox=Resources.Load<Texture2D>("Fox");
        foreach(int slot in new[]{0,1}) foreach(int partner in new[]{1,2})
        foreach(float width in new[]{960f,1280f,1600f}) {
            float centre=width*.716f;
            float height=Mathf.Min(width*.425f,360)*.785f*1.05f;
            var other=Resources.Load<Texture2D>(partner==1?"PandaDuo":"PenguinDuo");
            var a=KnotGame.PairPortrait(0,slot,centre,400,height,(float)fox.width/fox.height,out bool mirror);
            var b=KnotGame.PairPortrait(partner,1-slot,centre,400,height,(float)other.width/other.height,out bool second);
            Assert.AreNotEqual(mirror,second);
            float seam=a.x+a.width*(mirror?1-KnotGame.HeroPose.Seam(.75f):KnotGame.HeroPose.Seam(.75f));
            Assert.IsTrue(slot==0?seam<b.xMin:seam>b.xMax);
            Assert.IsTrue(a.xMin>width*.40f && a.xMax<width);
            Assert.AreEqual(a.yMax,b.yMax,.001f);
        }
    }

    [TestCase(0)][TestCase(1)][TestCase(2)][TestCase(3)][TestCase(4)]
    public void EnemyMotionKeepsContinuousUnfoldedJoints(int type)
    {
        var p=new Vector2(.15f,type==0?.7f:.12f);
        var prev=new KnotGame.FoePose(type,0,0,0,0).Point(p);
        float distance=0;
        for(int i=1;i<=120;i++) {
            float time=i/60f;
            var pose=new KnotGame.FoePose(type,time,Mathf.Max(0,1-time),Mathf.Clamp01(time-1),0);
            var q=pose.Point(p);
            float delta=Vector2.Distance(prev,q);
            Assert.Less(delta,.035f);
            distance+=delta;
            prev=q;
            for(int j=1;j<10;j++) {
                var v=new Vector2(j*.1f,.28f);
                Assert.Greater(pose.Point(v+Vector2.right*.01f).x,pose.Point(v).x);
                Assert.Greater(pose.Point(v+Vector2.up*.01f).y,pose.Point(v).y);
            }
        }
        Assert.Greater(distance,.05f);
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    public void IdleMovesUpperBodyAndPlantsFeet(int hero)
    {
        var start=new KnotGame.HeroPose(hero,0);
        var end=new KnotGame.HeroPose(hero,.61f);
        var head=new Vector2(.6f,.78f);
        float peak=0;
        for(int tick=0;tick<600;tick++) {
            var pose=new KnotGame.HeroPose(hero,tick/30f);
            peak=Mathf.Max(peak,Vector2.Distance(start.Point(head),pose.Point(head)));
        }
        Assert.That(peak,Is.InRange(.006f,.019f));
        foreach(float x in new[]{.38f,.78f}) {
            var foot=new Vector2(x,.05f);
            Assert.AreEqual(foot,end.Point(foot));
        }
        Assert.IsNotNull(Resources.Load<Shader>("HeroPose"));
    }

    [Test]
    public void FoxTailSwingsIndependently()
    {
        var tip=new Vector2(.2f,.72f);
        var a=new KnotGame.HeroPose(0,3.1f);
        var b=new KnotGame.HeroPose(0,1.25f);
        Assert.Greater(Vector2.Distance(a.Point(tip),b.Point(tip)),.02f);
        var travel=new KnotGame.GaitState();
        for(int i=0;i<18;i++) travel.Step(0,new Vector2(6,10),6,true,false,1f/60);
        var up=new KnotGame.HeroPose(0,0,false,true,travel,6);
        for(int i=0;i<24;i++) travel.Step(0,new Vector2(6,-10),6,true,false,1f/60);
        var down=new KnotGame.HeroPose(0,0,false,true,travel,7);
        Assert.Greater(down.Point(tip).y,up.Point(tip).y+.025f);
        travel.Step(0,new Vector2(-6,0),6,false,true,1f/60);
        Assert.Greater(travel.turn,.5f);
        Assert.AreEqual(1f,travel.force);
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    public void StepsFollowSpeedAndFrameTime(int hero)
    {
        float walk=KnotGame.GaitState.Advance(0,2,6,hero,.2f);
        float run=KnotGame.GaitState.Advance(0,6,6,hero,.2f);
        Assert.Greater(run,walk);
        float phase=0;
        for(int i=0;i<24;i++) phase=KnotGame.GaitState.Advance(phase,-6,6,hero,1f/120);
        Assert.AreEqual(run,phase,.001f);
        Assert.AreEqual(run,KnotGame.GaitState.Advance(run,6,6,hero,0));
        var travel=new KnotGame.GaitState { force=1 };
        var head=new Vector2(.7f,.78f);
        var contact=new KnotGame.HeroPose(hero,0,false,true,travel,8);
        var bend=new KnotGame.HeroPose(hero,0,false,true,travel,8,0,KnotGame.GaitState.Recovery/2);
        Assert.Less(bend.Point(head).y,contact.Point(head).y);
    }
    [Test]
    public void FoxTailClearsCheekThroughoutIdle()
    {
        float gap=1;
        for(int tick=0;tick<600;tick++) {
            var pose=new KnotGame.HeroPose(0,tick/30f);
            for(int row=21;row<=27;row++) {
                float y=row/32f,x=KnotGame.HeroPose.Seam(y);
                gap=Mathf.Min(gap,pose.Point(new Vector2(x+.004f,y)).x-
                    pose.Point(new Vector2(x-.004f,y)).x);
            }
        }
        Assert.Greater(gap,.025f);
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    public void SkillsMoveBodyWithoutSlidingFeet(int hero)
    {
        for(int slot=0;slot<4;slot++) {
            var foot=new Vector2(.49f,.05f);
            var torso=new Vector2(.57f,.61f);
            float travel=0;
            for(int i=0;i<=120;i++) {
                var pose=new KnotGame.SkillMotion(hero,slot,0,i/60f);
                Assert.AreEqual(foot,pose.Point(foot));
                travel=Mathf.Max(travel,Vector2.Distance(torso,pose.Point(torso)));
            }
            Assert.That(travel,Is.InRange(.008f,.13f));
        }
    }

    [Test]
    public void FoxCastsKeepPalmAnchorsAndMoveTail()
    {
        var palm=new Vector2(292,313.5f-111)/313.5f;
        Assert.AreEqual(palm,new KnotGame.SkillMotion(0,1,1,.14f).Point(palm));
        palm=new Vector2(164+108,313.5f-292+184)/313.5f;
        Assert.AreEqual(palm,new KnotGame.SkillMotion(0,3,3,.8f).Point(palm));
        for(int slot=0;slot<4;slot++) {
            var tip=new Vector2(.18f,.75f);
            float peak=0;
            for(int i=0;i<60;i++)
                peak=Mathf.Max(peak,Vector2.Distance(tip,new KnotGame.SkillMotion(0,slot,0,i/60f).Point(tip)));
            Assert.Greater(peak,.02f);
        }
    }

    [TestCase(false)]
    [TestCase(true)]
    public void PandaResourcesFitBelowHeartsOnBothSides(bool reserve)
    {
        var a=KnotGame.PandaResources(0,800,450,reserve);
        var b=KnotGame.PandaResources(1,800,450,reserve);
        Assert.AreEqual(a.xMin,800-b.xMax);
        Assert.Greater(a.yMin,450-53+14);
        Assert.Less(a.yMax,450);
        Assert.Less(a.width,184);
        Assert.Less(a.xMax,b.xMin);
    }

    [Test]
    public void NetworkInputUsesLatestAxesAndShortPresses()
    {
        var queue=new System.Collections.Generic.Queue<InputFrame>();
        queue.Enqueue(new InputFrame{tick=1,playerId=2,move=Vector2.left,pressed=16,held=16});
        queue.Enqueue(new InputFrame{tick=2,playerId=2,move=Vector2.right,pressed=1,held=1});
        queue.Enqueue(new InputFrame{tick=3,playerId=2,move=Vector2.up,aim=Vector2.left});
        var merged=KnotGame.MergeInputs(queue);
        Assert.AreEqual(0,queue.Count);
        Assert.AreEqual(17,merged.pressed);
        Assert.AreEqual(0,merged.held);
        Assert.AreEqual(Vector2.up,merged.move);
        Assert.AreEqual(Vector2.left,merged.aim);
        Assert.AreEqual(3,merged.tick);
    }

    [Test]
    public void NetworkSnapshotsFitChannelAcrossMaps()
    {
        for(int level=1;level<=10;level++) {
            var state=new GameState{levelId=level,roster=5};
            state.foes=new Foe[KnotGame.RoomEnemyCount(state)];
            for(int j=0;j<state.foes.Length;j++) state.foes[j]=new Foe();
            string json=JsonUtility.ToJson(state);
            Assert.Less(json.Length,65000);
            var loaded=JsonUtility.FromJson<GameState>(json);
            Assert.AreEqual(5,loaded.roster);
            Assert.AreEqual(2,loaded.chase.team.Length);
            Assert.AreEqual(32,loaded.chase.fall.Length);
            Assert.AreEqual(state.foes.Length,loaded.foes.Length);
        }
    }

    [TestCase(960,600)]
    [TestCase(1909,1079)]
    [TestCase(1920,1080)]
    [TestCase(2560,1440)]
    [TestCase(800,450)]
    public void ScaledHudKeepsBottleHeartsAndNodesCentered(int width,int height)
    {
        float scale=Mathf.Min(width/960f,height/560f);
        var screen=Matrix4x4.Scale(Vector3.one*scale);
        var bottle=new Vector2(98,height/scale-160);
        var rotated=KnotGame.AroundHudPoint(screen,bottle,32);
        void Check(Matrix4x4 parent,Vector2 point,float angle) {
            var m=KnotGame.AroundHudPoint(parent,point,angle);
            Assert.Less(Vector3.Distance(parent.MultiplyPoint3x4(point),m.MultiplyPoint3x4(point)),.001f);
        }
        Check(screen,bottle,32);
        Check(rotated,bottle+Vector2.up*4.6f,45);
        Check(screen,new Vector2(207,height/scale-37),45);
        Check(screen,new Vector2(148,28),45);
        var tip=rotated.MultiplyPoint3x4(bottle+Vector2.up*10);
        Assert.Less(Vector3.Distance(tip,screen.MultiplyPoint3x4(bottle)+Quaternion.Euler(0,0,32)*Vector3.up*10*scale),.001f);
    }

    [Test]
    public void KeyboardMouseArtFitsControlsPanel() {
        var art=Resources.Load<Texture2D>("KeyboardMouse");
        Assert.NotNull(art);
        Assert.GreaterOrEqual(art.width,660);
        Assert.That((float)art.width/art.height,Is.InRange(2.9f,3.1f));
    }

    [TestCase(1f)]
    [TestCase(1.92f)]
    public void DesktopTargetsAreDistinctAndInsidePicture(float scale) {
        var picture=new Rect(54,122,792*scale,264*scale);
        var used=new System.Collections.Generic.List<Rect>();
        foreach(int code in KnotGame.DefaultBindings()) {
            var area=KnotGame.DesktopArea(code,picture);
            Assert.Greater(area.width,15);
            Assert.True(picture.Contains(area.center));
            foreach(var other in used) Assert.False(other.Overlaps(area));
            used.Add(area);
        }
        for(int i=1;i<=5;i++) {
            var area=KnotGame.DesktopArea(-i,picture);
            Assert.True(picture.Contains(area.center));
            for(int j=1;j<i;j++) Assert.False(area.Overlaps(KnotGame.DesktopArea(-j,picture)));
        }
    }

    [Test] public void BestiaryProgression() {
        for(int k=0;k<6;k++) {
            var sheet=Resources.Load<Texture2D>("Enemy"+k);
            Assert.GreaterOrEqual(sheet.width,1024);
            Assert.AreEqual(sheet.width,sheet.height);
            Assert.Zero(sheet.width%2);
        }
        for(int n=1;n<=10;n++) {
            if(n>1) Assert.Greater(KnotGame.EnemyCount(n),KnotGame.EnemyCount(n-1));
            for(int i=0;i<KnotGame.EnemyCount(n);i++) {
                Assert.That(KnotGame.Nest(n,i),Is.InRange(1,KnotGame.Layout(n).Count-1));
                Assert.That(KnotGame.EnemyType(n,i),Is.InRange(0,4));
            }
        }
    }
    [Test]
    public void RequiredNodesAreUniqueAndReachable()
    {
        for(int n=1;n<=10;n++) {
            var layout=KnotGame.Layout(n);
            int mask=0;
            foreach(var platform in layout) {
                if(platform.node<0) continue;
                int bit=1<<platform.node;
                Assert.Zero(mask&bit);
                mask|=bit;
            }
            Assert.AreEqual(Rules.Mask(n),mask);
            Assert.AreEqual(-1,layout[layout.Count-1].node);
            // Optimistic jump envelope. Landing still depends on input and the tether.
            var seen=new bool[layout.Count];
            for(int pass=0;pass<layout.Count;pass++)
                for(int i=-1;i<layout.Count;i++) {
                    if(i>=0 && !seen[i]) continue;
                    var plan=AtlasPlan.Load(n);
                    var a=i<0 ? new KnotGame.Island(0,0,plan.floors[0].w):layout[i];
                    float launch=plan.floors[i+1].kind=="j"?14:10;
                    for(int j=0;j<layout.Count;j++) {
                        var b=layout[j];
                        float x=a.x+plan.ox,y=a.y+plan.oy,top=b.y+plan.oy;
                        bool OnLedges(float from,float to) =>
                            Mathf.Abs(from-x)<a.w*.5f && Mathf.Abs(to-b.x-plan.ox)<b.w*.5f;
                        if(System.Array.Exists(plan.lifts,l=>l.y==y && l.end==top && OnLedges(l.x,l.x)) ||
                           System.Array.Exists(plan.gates,g=>g.kind=="F" && g.y==y && g.y+g.h==top && OnLedges(g.x,g.x+g.dx)))
                            seen[j]=true;
                        float discriminant=launch*launch-48*(b.y-a.y);
                        if(discriminant<0) continue;
                        float distance=6*(launch+Mathf.Sqrt(discriminant))/24;
                        if(Mathf.Abs(a.x-b.x)<distance+.48f*(a.w+b.w)) seen[j]=true;
                    }
                }
            for(int j=0;j<layout.Count;j++)
                Assert.True(seen[j],$"N{n} isla {j}");
        }
    }
    [Test] public void HighLipsLeaveClearAir() {
        int edges=0;
        for(int n=1;n<=10;n++) {
            var plan=AtlasPlan.Load(n);
            foreach(var f in plan.floors) for(int side=-1;side<=1;side+=2) {
                if((side<0?f.leftLip:f.rightLip)<=0)continue;
                float x=f.x+side*(f.w*.5f+.35f);
                foreach(var g in plan.floors)
                    if(g.y<f.y-.5f) Assert.GreaterOrEqual(Mathf.Abs(g.x-x),g.w*.5f,plan.name+" "+x);
                edges++;
            }
        }
        Assert.AreEqual(17,edges);
    }
    [Test] public void CampaignAtlasHasArtAndSafeLandings()
    {
        for(int level=1;level<=10;level++){
            var plan=AtlasPlan.Load(level);
            Assert.IsNotNull(plan);
            Assert.AreEqual(KnotGame.EnemyCount(level),plan.nests.Length);
            float area=0;
            foreach(var tile in plan.tiles){
                area+=tile.w*tile.h;
                var bytes=Resources.Load<TextAsset>(plan.folder+tile.file);
                Assert.IsNotNull(bytes,plan.folder+tile.file);
                Assert.AreEqual(255,bytes.bytes[0]);
            }
            Assert.AreEqual(plan.w*plan.h,area,.01f);
            foreach(var part in plan.parts)
                Assert.IsNotNull(Resources.Load<TextAsset>(plan.folder+part.file));
            foreach(var floor in plan.floors)
                Assert.IsFalse(plan.Lethal(plan.Local(floor.x,floor.y+.5f)),plan.name);
            foreach(var tip in plan.teeth) Assert.IsTrue(plan.Lethal(plan.Local(tip.x,tip.y+.48f)));
        }
    }

    [Test]
    public void DifferentRoutesAndBackgrounds()
    {
        var art=new System.Collections.Generic.HashSet<Texture2D>();
        for(int n=1;n<=10;n++) {
            string key=n switch {1=>"Sanctuary",5=>"Ice",10=>"Eclipse",_=>"Sky"+n};
            var texture=Resources.Load<Texture2D>(key);
            Assert.IsNotNull(texture,key);
            Assert.True(art.Add(texture),key);
            for(int other=1;other<n;other++)
                CollectionAssert.AreNotEqual(KnotGame.Layout(other),KnotGame.Layout(n));
        }
    }

    [Test]
    public void VulpesHasFourSeparateFramesForEachSkill()
    {
        var atlas=Resources.Load<Texture2D>("Cast0");
        Assert.AreEqual(1254,atlas.width);
        Assert.AreEqual(atlas.width,atlas.height);
        var regions=new System.Collections.Generic.List<Rect>();
        for(int row=0;row<4;row++) for(int col=0;col<4;col++) {
            var frame=KnotGame.FoxFrame(atlas,row,col,new Vector2(164,292));
            try {
                Assert.AreEqual(313,frame.rect.width);
                Assert.AreEqual(1,frame.bounds.size.y,.001f);
                Assert.LessOrEqual(frame.rect.xMax,atlas.width);
                Assert.GreaterOrEqual(frame.rect.yMin,0);
                foreach(var region in regions) Assert.False(frame.rect.Overlaps(region));
                regions.Add(frame.rect);
            } finally { Object.DestroyImmediate(frame); }
        }
    }

    [TestCase("FoxMotion")]
    [TestCase("PandaMotion")]
    [TestCase("PenguinMotion")]
    public void NineFrameAtlas(string key)
    {
        var atlas=Resources.Load<Texture2D>(key);
        Assert.IsNotNull(atlas);
        Assert.AreEqual(atlas.width,atlas.height);
        Assert.Zero(atlas.width%3);
    }

    [Test]
    public void SafePointsClearTransientSkills()
    {
        var state=new GameState{levelId=8,freeze=3,echo=2,reflect=1,tonicLeft=3,attached=true};
        state.flash[1]=1;
        state.arts[2].special=true; state.arts[2].left=1; state.iceLife=.9f;
        var safe=new SavePoint(state).snapshot;
        Assert.Zero(safe.arts[2].left+safe.iceLife);
        Assert.AreEqual(1,state.arts[2].left);
        Assert.Zero(safe.flash[1]+safe.echo+safe.reflect+safe.freeze);
        Assert.False(safe.attached || safe.tonicLeft>0);
        Assert.AreEqual(1,state.flash[1]);
    }
}
