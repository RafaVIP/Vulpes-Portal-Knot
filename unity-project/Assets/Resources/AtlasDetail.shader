Shader "Knot/AtlasDetail" {
 Properties {
  [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
  _Mode ("Layer",Float)=0
  _Clock ("Seconds",Float)=0
 }
 SubShader {
  Tags {"Queue"="Transparent" "RenderType"="Transparent"}
  Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   float4 _MainTex_TexelSize;
   float _Clock,_Mode;
   struct V { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; fixed4 color:COLOR; };
   V vert(appdata_full v) {
    V o; o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;o.color=v.color;return o;
   }
   float grain(float2 p) {
    float3 h=frac(p.xyx*float3(.1031,.103,.0973));
    h+=dot(h,h.yzx+33.33);
    return frac((h.x+h.y)*h.z);
   }
   fixed4 frag(V i):SV_Target {
    float2 uv=i.uv;
    if(_Mode<.5) {
     float2 dx=float2(_MainTex_TexelSize.x,0), dy=float2(0,_MainTex_TexelSize.y);
     float4 c=tex2D(_MainTex,uv);
     float3 avg=(tex2D(_MainTex,uv-dx).rgb+tex2D(_MainTex,uv+dx).rgb+
                 tex2D(_MainTex,uv-dy).rgb+tex2D(_MainTex,uv+dy).rgb)*.25;
     float2 p=uv*_MainTex_TexelSize.zw;
     float amount=saturate(1.45-length(fwidth(p))*.66);
     float grit=grain(floor(p*2))-.5;
     c.rgb+=amount*(clamp((c.rgb-avg)*.84,-.065,.065)+grit*.046*c.rgb);
     return c*i.color;
    }
    float2 p=2*uv-1;
    float t=_Clock;
    if(_Mode<1.5) {
     // Spiral filaments with a dark throat and a counter-rotating ring.
     float r=length(p);
     float a=atan2(p.y,p.x+.00001);
     float curl=3*a+11*r+2.8*t+.7*sin(4*a-3*t+6*r);
     float flow=.5+.5*sin(curl);
     float thread=pow(flow,7)*(.65+.35*sin(9*a+17*r-4*t));
     float rim=1-smoothstep(.008,.046,abs(r-.86-.018*sin(6*a-3*t)));
     float beads=pow(.5+.5*cos(7*a-2*t),10)*(1-smoothstep(.01,.055,abs(r-.95)));
     float3 col=lerp(float3(.052,.019,.14),i.color.rgb,saturate(.24+flow*.45+thread)*smoothstep(.1,.83,r));
     col+=float3(.83,.87,1)*(thread*r+rim+beads);
     return float4(col,(1-smoothstep(.964,1,r))*i.color.a);
    }
    // Local flow: drifting dawn, turbulent forge, inward curling eclipse.
    bool forge=_Mode>2.5 && _Mode<3.5;
    bool eclipse=_Mode>3.5;
    t=t*(forge?1.38:eclipse?.79:1)+6.283*i.color.r;
    float y=uv.y;
    float drift=.18*sin(10*y-6*t)+.11*sin(16*y-9*t);
    float x=p.x+y*(drift+(forge?.09*sin(23*y-13*t):eclipse?.22*sin(7*y-4*t):0));
    float heat=0;
    for(int j=-1;j<=1;j++) {
     float h=.78-.23*abs(j)+.10*sin(t*7+j*2)+.06*sin(11*t+j);
     if(eclipse) h+=.16*abs(j)-.08;
     float axis=j*.36*(eclipse?1-.64*y:1)+.105*sin(t*5+j-9*y);
     float d=abs(x-axis)+.42*y/h;
     heat=max(heat,saturate((.46-d)*3.1)*smoothstep(0,.13,y));
    }
    float3 edge=forge?float3(.96,.065,.012):eclipse?float3(.17,.01,.36):float3(.31,.02,.57);
    float3 body=forge?float3(1,.68,.06):eclipse?float3(.89,.09,.72):float3(.92,.27,1);
    float3 fire=lerp(edge,body,smoothstep(.06,.64,heat));
    fire=lerp(fire,forge?float3(1,1,.79):float3(1,.91,1),smoothstep(.58,.96,heat));
    if(eclipse) fire=lerp(fire,float3(.19,.015,.33),smoothstep(.68,.99,heat)*.87);
    return float4(fire,smoothstep(0,.26,heat)*(1-smoothstep(.92,1,y)));
   }
   ENDCG
  }
 }
}
