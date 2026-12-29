using UnityEngine;
using UnityEngine.InputSystem;

public partial class KnotGame
{
    Texture2D codex,cover;
    bool reading;
    int chapter;
    float lastPage,endingStart;
    const string BookKey="knot.pages.v1";
    static readonly string[] chapterNames={
        "El despertar del vínculo","Los primeros recuerdos","La página enferma","Fragmentos del pasado",
        "Recuerdos congelados","Identidades perdidas","El nudo del olvido","El libro se deshace",
        "El primer hilo","La noche del ruido"};
    static readonly string[] tales={
        "El Libro de los Nudos guarda diez mundos. Messifer ha rasgado la costura. Tres amigos comparten ahora un solo hilo para volver a unirlos.",
        "Entre las terrazas, el viento conserva tres voces. Vulpes sigue una hebra de jade hasta la siguiente página perdida.",
        "La tinta de la cantera se ha vuelto verde. En el puente, el Médico de la Peste envenena hasta los hilos del libro.",
        "Dos extremos de una misma costura sostienen las ruinas. En cada rombo duerme una palabra que el tiempo arrancó del libro.",
        "El hielo guardó un recuerdo intacto. El pingüino reconoce las huellas de sus amigos bajo el cristal.",
        "Los espejos muestran vidas distintas. Solo un reflejo recuerda los nombres de los tres amigos.",
        "En el bosque de la Madremonte, los nombres desaparecen. La guardiana arranca hojas del camino y roba los dones de quien se acerca.",
        "Las hojas se separan del lomo. La panda anuda una hebra verde al último fragmento y sostiene el mundo un instante más.",
        "Tres colores nacieron de un mismo hilo. Al tocar los últimos nodos, el santuario revelará el camino a Monserrate.",
        "Bogotá, 1687. Bajo Monserrate despierta la bestia del primer nudo. El libro y la basílica son las dos mitades de una misma prisión."};
    int Restored => PlayerPrefs.GetInt(BookKey,0)&1023;
    public static bool ChapterOpen(int index,int mask) => index>=0 && index<10 &&
        (index==0 || (mask&(1<<(index-1)))!=0 || (mask&(1<<index))!=0);
    void RestorePage(int level)
    {
        if(practice || level<1 || level>10) return;
        int bits=Restored | ((1<<level)-1);
        if(bits==Restored) return;
        PlayerPrefs.SetInt(BookKey,bits);
        PlayerPrefs.Save();
    }
    void OpenBook()
    {
        reading=true;
        chapter=0;
        while(chapter<9 && (Restored&(1<<chapter))!=0) chapter++;
        lastPage=Time.unscaledTime;
    }
    void PickChapter(int n)
    {
        chapter=(n+10)%10;
        if(usingPad) focus=ChapterOpen(chapter,Restored)?10:chapter;
        lastPage=Time.unscaledTime;
        Tone(.81f);
    }
    void ReadInput()
    {
        var k=Keyboard.current;
        if(k?.escapeKey.wasPressedThisFrame==true || Controller.Tap(East)) { reading=false; return; }
        if(k?.leftArrowKey.wasPressedThisFrame==true || Controller.Tap(L1)) PickChapter(chapter-1);
        if(k?.rightArrowKey.wasPressedThisFrame==true || Controller.Tap(R1)) PickChapter(chapter+1);
        if(k?.enterKey.wasPressedThisFrame==true && ChapterOpen(chapter,Restored)) { EnterChapter(); return; }
        Navigate();
    }
    void EnterChapter()
    {
        reading=false;
        page=chapter+1;
        if(!singleMode) { ChoosePair(); return; }
        solo=true;
        Play(new GameState{levelId=page,arches=arches,roster=Rules.Pair(portrait,(portrait+1)%3)});
    }
    static readonly string[] memories={
        "Una hebra de jade sale del papel y señala las terrazas.",
        "Entre las tres voces se oye una tos que viene de la cantera.",
        "La tinta verde se disipa. Debajo aparece un plano de las ruinas.",
        "Las palabras rescatadas trazan unas huellas sobre la nieve.",
        "Bajo el hielo, los tres amigos se reflejan en un mismo espejo.",
        "El espejo devuelve dos nombres. El bosque se ha quedado con el tercero.",
        "Madremonte devuelve el nombre perdido. Al caer el pilar del bosque, la realidad se agrieta.",
        "La costura resiste. Un hilo dorado conduce al santuario.",
        "Las campanas de Monserrate repican desde el interior del libro.",
        "La última página vuelve a su sitio. El cerro guarda silencio."};
    void RecoveredPage(float t)
    {
        if(!codex) codex=Resources.Load<Texture2D>("Book");
        float u=Mathf.SmoothStep(0,1,(t-.62f)/.46f);
        float x=uiWidth*.5f-360,y=uiHeight*.5f-210+35*(1-u);
        var original=GUI.color;
        GUI.color=new Color(1,1,1,u);
        GUI.DrawTexture(new Rect(x,y,720,420),codex);
        int index=s.levelId-1;
        const string ink="45253B";
        TextAt(new Rect(x+72,y+80,244,29),"EL LIBRO DE LOS NUDOS",15,"874C28",true,true);
        var image=new Rect(x+75,y+125,238,132);
        GUI.DrawTexture(image,Horizon(index).texture,ScaleMode.ScaleAndCrop);
        TextAt(new Rect(x+64,y+264,260,48),titles[index],16,ink,true,true);
        TextAt(new Rect(x+380,y+77,262,36),practice?"Página explorada":"Página recuperada",22,ink,true,true);
        TextAt(new Rect(x+383,y+117,256,26),$"CAPÍTULO  {s.levelId:00}  /  10",14,"874C28",true,true);
        TextAt(new Rect(x+393,y+155,236,109),memories[index],16,ink,true);
        for(int j=0;j<10;j++) Jewel(x+412+22*j,y+292,6,j<=index?"944632":"C5A67E");
        if(practice) TextAt(new Rect(x+386,y+306,254,24),"Exploración sin guardado",12,ink,true);
        GUI.color=original;
    }
    void DrawBook()
    {
        if(!codex) codex=Resources.Load<Texture2D>("Book");
        float x=uiWidth/2-480,y=uiHeight/2-280;
        Box(new Rect(0,0,uiWidth,uiHeight),"140D24");
        GUI.DrawTexture(new Rect(x,y,960,560),codex);
        const string ink="412032",brown="824325";
        int mask=Restored;
        bool ready=ChapterOpen(chapter,mask), restored=(mask&(1<<chapter))!=0;
        TextAt(new Rect(x+93,y+60,339,37),"El Libro de los Nudos",27,ink,true,true);
        TextAt(new Rect(x+92,y+99,342,21),Count(mask)+" de 10 páginas restauradas",13,brown,true);
        for(int i=0;i<10;i++) {
            var row=new Rect(x+105,y+132+i*31,322,29);
            if(i==chapter) Box(row,"74354A",.91f,6);
            string col=i==chapter?Cream:ChapterOpen(i,mask)?ink:"896B59";
            Jewel(row.x+13,row.center.y,7,(mask&(1<<i))!=0?"149986":i==chapter?Gold:"C99560");
            TextAt(new Rect(row.x+26,row.y,290,29),(i+1).ToString("00")+"    "+titles[i],15,col,false,true);
            if(Accept(row) || GUI.Button(row,GUIContent.none,GUIStyle.none)) PickChapter(i);
        }
        TextAt(new Rect(x+515,y+68,338,26),"CAPÍTULO   "+(chapter+1).ToString("00"),14,brown,true);
        TextAt(new Rect(x+508,y+93,352,36),chapterNames[chapter],23,ink,true,true);
        var art=new Rect(x+533,y+144,302,139);
        Box(new Rect(art.x-4,art.y-4,310,147),brown);
        GUI.DrawTexture(art,Horizon(chapter).texture,ScaleMode.ScaleAndCrop);
        if(!restored) {
            Box(art,"321531",ready?.36f:.77f);
            for(int j=0;j<8;j++) {
                float h=14+8*Mathf.Sin(j*7+Time.unscaledTime);
                Box(new Rect(art.x+15+j*38,art.y,9,h),"23132D",.8f,5);
            }
        }
        Box(new Rect(art.x,art.yMax-26,art.width,26),"210D25",.83f);
        TextAt(new Rect(art.x,art.yMax-26,art.width,26),restored?"Página restaurada":ready?"Costura rota":"Página sellada",13,Cream,true);
        TextAt(new Rect(x+527,y+293,316,107),tales[chapter],16,ink,true,true);
        if(ready) {
            if(Button(new Rect(x+552,y+412,262,41),singleMode?"Viajar con "+heroes[portrait]:"Elegir dúo",true)) EnterChapter();
        } else TextAt(new Rect(x+528,y+412,312,40),"Completa el capítulo "+chapter,15,brown,true);
        if(Button(new Rect(x+188,y+458,144,31),"Volver")) reading=false;
        TextAt(new Rect(x+531,y+460,310,28),usingPad?"LB / RB   Pasar página":"←   Pasar página   →",13,brown,true);
        float turnPage=Mathf.Clamp01((Time.unscaledTime-lastPage)*3.8f);
        if(turnPage<1) Box(new Rect(x+487,y+70,(1-turnPage)*359,420),"FFE5AE",(1-turnPage)*.91f);
    }
    void Finale()
    {
        if(!cover) cover=Resources.Load<Texture2D>("Cover");
        if(!codex) codex=Resources.Load<Texture2D>("Book");
        float time=Time.unscaledTime-endingStart, cx=uiWidth/2,cy=uiHeight/2;
        float close=Mathf.SmoothStep(0,1,(time-4.6f)/1.25f);
        Box(new Rect(0,0,uiWidth,uiHeight),"10091D",s.chase.stage==LastPursuit.Taken?1:Mathf.Clamp01(time*.65f));
        if(close<1) {
            for(int i=0;i<3;i++) {
                float x=cx+220*(i-1);
                GUI.DrawTexture(new Rect(x-80,cy-214,160,178),duo[i],ScaleMode.ScaleToFit);
                for(int j=0;j<70;j++) {
                    float t=j/69f;
                    if(t>time*.65f) break;
                    float a=t*6.283f;
                    float theta=i*2.0944f+time*.39f;
                    var loop=new Vector2(Mathf.Cos(theta),Mathf.Sin(theta));
                    var across=new Vector2(-loop.y,loop.x);
                    float r=Mathf.Lerp(72,45,Mathf.Clamp01(time-2));
                    float mix=Mathf.SmoothStep(0,1,(time-1.6f)*.75f);
                    var lobe=loop*(.61f+Mathf.Cos(a))+across*(.56f*Mathf.Sin(a));
                    float px=Mathf.Lerp(Mathf.Lerp(x,cx,t),cx+r*lobe.x,mix);
                    float py=Mathf.Lerp(cy-41+110*t,cy+51+r*lobe.y,mix);
                    Jewel(px,py,6,WeaveColor(i));
                }
            }
            if(time>2.6f) TextAt(new Rect(cx-400,cy+142,800,47),"Diez mundos, tres amigos y un hilo que vuelve a unirlos.",22,Gold,true,true);
            if(close>0) {
                var book=new Rect(cx-328*(1-close),cy-190,656*(1-close),380);
                GUI.DrawTexture(book,codex);
                if(close<.5f) GUI.DrawTexture(new Rect(cx-77,cy-94,154,188),cover,ScaleMode.ScaleToFit);
            }
        }
        if(close>.45f) {
            float w=293*Mathf.SmoothStep(0,1,(close-.45f)/.55f);
            GUI.DrawTexture(new Rect(cx-w/2,cy-252,w,390),cover);
            if(close>=1) {
                TextAt(new Rect(cx-130,cy-204,260,26),"VULPES PORTAL",17,Gold,true,true);
                TextAt(new Rect(cx-130,cy-182,260,46),"KNOT",36,Cream,true,true);
                TextAt(new Rect(cx-430,cy+139,860,32),"Vínculo restaurado",24,Gold,true,true);
                TextAt(new Rect(cx-413,cy+173,826,32),"Hay vínculos que ni el tiempo, ni la distancia, ni la muerte pueden deshacer.",17,Cream,true,true);
                if(Button(new Rect(cx-100,cy+218,200,39),"Volver al menú",true)) Lobby();
            }
        }
    }
}
