Shader "Knot/Belfry" {
 Properties {
  [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
  _Clock ("Arena seconds", Float) = 0
  _Heat ("_Heat", Float) = 0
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
   float _Clock, _Heat;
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

    float2 p=float2(uv.x,1-uv.y)*float2(1586,992);
    float side=sign(p.x-793);
    float2 b=p-float2(793+side*372,80);
    float bell=(1-smoothstep(55,87,abs(b.x)))*smoothstep(-8,28,b.y)*(1-smoothstep(144,176,b.y));
    float theta=side*bell*(.018+.106*_Heat)*sin(t*9);
    float sn=sin(theta), cs=cos(theta);
    float2 q=float2(b.x*cs-b.y*sn,b.y*cs+b.x*sn)-b;
    uv+=q/float2(1586,-992);
    float x=uv.x, y=uv.y;
    fixed4 col=tex2D(_MainTex,uv)*i.color;
    float red=bell*_Heat*smoothstep(.012,.12,col.r-col.b);
    if(y<.29) {
     // Carry the painted highlights downhill, leaving the dark basalt fixed.
     float mask=smoothstep(.48,.97,col.r)*smoothstep(.09,.44,col.g)*(1-smoothstep(.19,.29,y));
     float falls=smoothstep(.04,.105,y);
     float2 upstream=float2(side*lerp(.05,.009,falls),lerp(.009,.064,falls));
     float phase=frac(t*1.14+x*.86);
     float other=frac(phase+.5);
     float3 a=tex2D(_MainTex,uv+upstream*phase).rgb;
     float3 b=tex2D(_MainTex,uv+upstream*other).rgb;
     float3 current=lerp(a,b,abs(2*phase-1));
     float flow=tex2D(_MainTex,float2(frac(x*4),.032+frac(y*9+t*1.3)*.106)).g;
     col.rgb=lerp(col.rgb,col.rgb*float3(.83,.51,.4)+current*float3(.26,.63,.7)+flow*float3(.12,.32,.08),mask);
    }
    col.rgb+=float3(.88,.025,0)*red;
    col.gb*=1-.75*red;
    float rose=1-smoothstep(90,212,length(p-float2(793,175)));
    col.rgb*=1+rose*(.13*sin(t*3)+_Heat*.27);
    return col;
   }
   ENDCG
  }
 }
}
