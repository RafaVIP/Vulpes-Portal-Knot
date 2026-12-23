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
    float wave=sin(t*4+x*79)+.53*sin(t*8+x*180+y*34);
    float lava=1-smoothstep(.06,.32,y);
    uv.y+=lava*.009*wave;
    uv.x+=lava*.003*sin(y*105+t*4);
    fixed4 col=tex2D(_MainTex,uv)*i.color;
    float red=bell*_Heat*smoothstep(.012,.12,col.r-col.b);
    col.rgb*=1+lava*(.23*wave+.19*sin(y*117-t*9));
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
