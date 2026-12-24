Shader "Knot/BossSilk" {
 Properties {
  [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
  _Clock ("Arena seconds", Float) = 0
  _Hair ("Hair", Float) = 0
  _Demon ("_Demon", Float) = 0
  _Bend ("Bend", Float) = 0
  _Power ("_Power", Float) = 0
 }
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   float _Clock, _Demon,_Power,_Bend,_Hair;
   struct V { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR; };
   V vert(appdata_full v) {
    V o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.uv=v.texcoord.xy;
    o.color=v.color;
    return o;
   }
   fixed4 frag(V i):SV_Target {
    float2 uv=i.uv;
    float t=_Clock;

    float x=uv.x,y=uv.y;
    float wind=sin(5*t+y*18-x*12)+.4*sin(8*t+y*30+x*9);
    float hem=(1-smoothstep(.04,.43,y))*smoothstep(0,.06,y);
    if(_Hair>.5) {
     float v=smoothstep(.52,.94,x);
     uv.y+=v*(.016+.014*_Power)*wind;
     uv.x+=v*.01*sin(5*t-y*15);
     if(uv.y>.502 || uv.y<0 || uv.x>1) discard;
     return tex2Dbias(_MainTex,float4(uv,0,-.32))*i.color;
    }
    if(_Demon>.5) {
     float fold=(1-smoothstep(.04,.43,y));
     uv.x+=fold*(.009+.009*_Power)*wind;
     uv.y+=.035*_Bend*smoothstep(.05,.35,y)+.007*fold*wind;
     if(uv.y>.52 || uv.x>.49) discard;
     return tex2Dbias(_MainTex,float4(uv,0,-.32))*i.color;
    }
    float hair=smoothstep(.31,.49,x)*smoothstep(.23,.39,y)*(1-smoothstep(.61,.72,y));
    float feather=smoothstep(.29,.49,x)*smoothstep(.73,.9,y)*(1-smoothstep(.94,1,y));
    float wing=smoothstep(.08,.25,abs(x-.31))*smoothstep(.32,.58,y)*(1-smoothstep(.78,.87,y));
    float edge=1-smoothstep(.45,.53,x);
    float amp=1+.48*_Power;
    uv.x+=wind*amp*(hem*.009+hair*.006)*edge;
    uv.y+=amp*(.011*wind*hair+.009*feather*sin(4*t+x*14)+.006*hem*wind);
    uv.y+=_Demon*wing*(.024*sin(3*t+x*3)+.015*_Power);
    // Fold the lower robe at the knees while the head and shoulders move together.
    uv.x+=.021*_Bend*sin(12*y)*smoothstep(.04,.18,y)*(1-smoothstep(.22,.43,y));
    uv.y+=.057*_Bend*smoothstep(.06,.43,y);
    if(uv.y>1) discard;
    fixed4 col=tex2Dbias(_MainTex,float4(uv,0,-.32))*i.color;
    col.a*=1-step(lerp(.535,.692,_Demon),uv.x);

    return col;
   }
   ENDCG
  }
 }
}
