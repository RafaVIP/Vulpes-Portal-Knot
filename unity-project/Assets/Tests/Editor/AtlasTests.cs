using NUnit.Framework;
using UnityEngine;

public class AtlasTests
{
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
        foreach(bool running in new[]{false,true}) {
            var tip=new Vector2(.2f,.72f);
            var a=new KnotGame.HeroPose(0,running?0:3.1f,false,running);
            var b=new KnotGame.HeroPose(0,running?.51f:1.25f,false,running);
            Assert.Greater(Vector2.Distance(a.Point(tip),b.Point(tip)),.02f);
        }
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
                    var a=i<0 ? new KnotGame.Island(0,0,5.8f):layout[i];
                    for(int j=0;j<layout.Count;j++) {
                        var b=layout[j];
                        float discriminant=100-48*(b.y-a.y);
                        if(discriminant<0) continue;
                        float distance=6*(10+Mathf.Sqrt(discriminant))/24;
                        if(Mathf.Abs(a.x-b.x)<distance+.48f*(a.w+b.w)) seen[j]=true;
                    }
                }
            for(int j=0;j<layout.Count;j++)
                Assert.True(seen[j],$"N{n} isla {j}");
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
