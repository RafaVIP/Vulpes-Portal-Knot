Shader "Knot/Foundry" {
 Properties {
  [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
  _Clock ("Arena seconds", Float) = 0
  _Distant ("Cranes", Float) = 0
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
   float _Clock, _Distant;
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
    float shine=0;
    if(_Distant>.5) {
     // Coordinates in the 640 x 360 design. Keep both pulley axles fixed.
     float2 p=float2(uv.x,1-uv.y)*float2(640,360);
     float a=smoothstep(27,70,p.y)*(1-smoothstep(122,160,p.y))*(1-smoothstep(34,58,abs(p.x-472)));
     float b=smoothstep(44,85,p.y)*(1-smoothstep(128,150,p.y))*(1-smoothstep(14,27,abs(p.x-352)));
     uv.x-=(a*4*sin(t*1.42)+b*2*sin(t*1.8))/640;
     uv.y-=(a*7*sin(t*.98)+b*6*sin(t*1.32+1))/360;
    } else {
     float x=uv.x,y=uv.y;
     float edge=min(x,1-x);
     float cloth=(1-smoothstep(.046,.071,edge))*smoothstep(.45,.51,y)*(1-smoothstep(.46,.705,y));
     float wind=sin(y*37+t*4+x*7)+.38*sin(y*63+t*6.4);
     uv.x+=.004*cloth*wind;
     uv.y+=.005*cloth*sin(x*65+t*4);
     shine=.15*wind*cloth;
     float wave=sin(x*78-t*3)+.45*sin(x*157+t*4.2);
     float pool=1-smoothstep(.018,.046,y);
     uv.y+=pool*.005*wave*smoothstep(0,.02,y);
     uv.x+=pool*.0015*sin(y*260+t*3);
     shine+=pool*(.23*wave+.17*sin(y*440+x*72-t*5));
     float pipe=min(abs(edge-.163),abs(edge-.366));
     shine+=(1-smoothstep(.005,.012,pipe))*smoothstep(.01,.04,y)*(1-smoothstep(.115,.147,y))*.32*sin(y*138+t*17+x*80);
    }
    fixed4 col=tex2D(_MainTex,uv)*i.color;
    col.rgb*=1+shine;
    return col;
   }
   ENDCG
  }
 }
}
