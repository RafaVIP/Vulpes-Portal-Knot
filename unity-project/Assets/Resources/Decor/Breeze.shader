Shader "Knot/Decor/Breeze" {
 Properties {
  [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
  _Cell ("Cell",Vector)=(0,0,1,1)
  _Style ("Style",Float)=0
  _Seed ("Phase",Float)=0
  _Clock ("Clock",Float)=0
 }
 SubShader {
  Tags {"Queue"="Transparent" "RenderType"="Transparent"}
  Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct V {float4 pos:SV_POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR;};
   sampler2D _MainTex;
   float4 _Cell;
   float _Style,_Clock,_Seed;
   V vert(appdata_full v) {
    V o; o.pos=UnityObjectToClipPos(v.vertex); o.uv=v.texcoord.xy; o.color=v.color;return o;
   }
   fixed4 frag(V i):SV_Target {
    float2 p=(i.uv-_Cell.xy)/_Cell.zw;
    float t=_Clock+_Seed;
    float wind=sin(3*t+8*p.y-3*p.x)+.32*sin(6*t+13*p.y);
    float glow=0;
    if(_Style<.5) p.x+=.022*wind*(1-p.y);
    else if(_Style<1.5) p.x+=.016*wind*smoothstep(.32,.68,p.y);
    else if(_Style<2.5) {
     p.x+=.044*sin(8*t+15*p.y)*smoothstep(.42,.96,p.y);
     glow=.48*smoothstep(.42,.75,p.y)*(.72+.28*sin(t*12));
    } else if(_Style<3.5) p.x+=.05*sin(t*1.9)*smoothstep(.48,.76,p.x)*(1-p.y);
    else if(_Style<4.5) glow=.4*(1+sin(t*1.5+5*p.y))*smoothstep(.2,.7,p.y);
    else if(_Style<5.5) glow=.92*(1-smoothstep(.01,.1,abs(p.x-.32*p.y+1-2.6*frac(.35*t))));
    else p.x+=.012*wind*smoothstep(.2,.4,p.x)*(1-p.y);
    if(any(p<0)||any(p>1)) discard;
    fixed4 c=tex2Dbias(_MainTex,float4(_Cell.xy+p*_Cell.zw,0,-.35));
    if(_Style==4) glow*=saturate(8*(c.g-c.r));
    c.rgb+=glow*(.25+c.rgb);
    return c*i.color;
   }
   ENDCG
  }
 }
}
